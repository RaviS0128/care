<%@ WebHandler Language="VB" Class="BusIngest" %>

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Web

' Receives GPS points from the driver's phone (or a tracker) and stores them.
' POST fields:  action = start | ping | end,  token,
'               dir (start only: MORNING / EVENING / OTHER),
'               lat, lng, speed (km/h), heading, acc (metres), ts (unix time in milliseconds)
Public Class BusIngest
    Implements IHttpHandler

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return True
        End Get
    End Property

    Private Shared Function Num(ByVal s As String) As Object
        Dim d As Double
        If Double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, d) AndAlso Not Double.IsNaN(d) AndAlso Not Double.IsInfinity(d) Then
            Return d
        End If
        Return Nothing
    End Function

    Private Shared Sub Fail(ByVal ctx As HttpContext, ByVal code As Integer, ByVal msg As String)
        Dim res As New Dictionary(Of String, Object)
        res("code") = code
        res("msg") = msg
        BusUtil.WriteJson(ctx, res, code)
    End Sub

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        If context.Request.HttpMethod <> "POST" Then
            Fail(context, 405, "Use POST")
            Return
        End If
        ' Phone location and tokens must travel over HTTPS (local testing is allowed)
        If Not context.Request.IsSecureConnection AndAlso Not context.Request.IsLocal Then
            Fail(context, 403, "HTTPS is required")
            Return
        End If

        Dim token As String = Convert.ToString(context.Request.Form("token")).Trim()
        If token.Length < 20 OrElse token.Length > 100 Then
            Fail(context, 401, "Unauthorized")
            Return
        End If
        Dim action As String = Convert.ToString(context.Request.Form("action")).Trim().ToLowerInvariant()
        Dim hash As Byte() = BusUtil.HashToken(token)

        Try
            Dim dt As DataTable = Nothing
            Select Case action
                Case "start"
                    Dim dir As String = Convert.ToString(context.Request.Form("dir")).Trim().ToUpperInvariant()
                    dt = BusUtil.RunProc("dbo.usp_Bus_StartTrip", BusUtil.PHash(hash), BusUtil.P("@Direction", dir))
                Case "end"
                    dt = BusUtil.RunProc("dbo.usp_Bus_EndTrip", BusUtil.PHash(hash))
                Case "ping"
                    Dim lat As Object = Num(context.Request.Form("lat"))
                    Dim lng As Object = Num(context.Request.Form("lng"))
                    If lat Is Nothing OrElse lng Is Nothing Then
                        Fail(context, 400, "lat and lng are required")
                        Return
                    End If
                    Dim recorded As Object = Nothing
                    Dim ts As Object = Num(context.Request.Form("ts"))
                    If ts IsNot Nothing Then
                        recorded = New DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(CDbl(ts)).ToLocalTime()
                    End If
                    dt = BusUtil.RunProc("dbo.usp_Bus_Ingest", BusUtil.PHash(hash), BusUtil.P("@Lat", lat), BusUtil.P("@Lng", lng), _
                                         BusUtil.P("@Speed", Num(context.Request.Form("speed"))), BusUtil.P("@Heading", Num(context.Request.Form("heading"))), _
                                         BusUtil.P("@Accuracy", Num(context.Request.Form("acc"))), BusUtil.P("@RecordedAt", recorded))
                Case Else
                    Fail(context, 400, "Unknown action")
                    Return
            End Select

            Dim res As New Dictionary(Of String, Object)
            Dim code As Integer = Convert.ToInt32(dt.Rows(0)("Code"))
            res("code") = code
            res("msg") = Convert.ToString(dt.Rows(0)("Msg"))
            If dt.Columns.Contains("TripId") AndAlso Not IsDBNull(dt.Rows(0)("TripId")) Then res("tripId") = dt.Rows(0)("TripId")
            Dim http As Integer = 200
            If code = 1 Then http = 401
            BusUtil.WriteJson(context, res, http)
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("BusIngest: " & ex.ToString())
            Fail(context, 500, "Server error")
        End Try
    End Sub

End Class
