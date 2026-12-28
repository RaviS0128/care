<%@ WebHandler Language="VB" Class="BusLive" %>

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.Web

' Live position of a bus for the logged in user.
'   ?mine=1        parent / student: the routes of their own children (with stops and the live bus)
'   ?route=12      one route (admins any route, others only a route of their own child)
'   ?all=1         admins only: every bus
Public Class BusLive
    Implements IHttpHandler

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return True
        End Get
    End Property

    Private Shared Sub Fail(ByVal ctx As HttpContext, ByVal code As Integer, ByVal msg As String)
        Dim res As New Dictionary(Of String, Object)
        res("code") = code
        res("msg") = msg
        BusUtil.WriteJson(ctx, res, code)
    End Sub

    Private Shared Function LiveRow(ByVal r As DataRow) As Dictionary(Of String, Object)
        Dim d As New Dictionary(Of String, Object)
        d("busId") = r("BusId")
        d("regNo") = Convert.ToString(r("RegNo"))
        d("route") = Convert.ToString(r("RouteNo"))
        d("driver") = Convert.ToString(r("DriverName"))
        d("tripActive") = Not IsDBNull(r("TripId"))
        d("direction") = Convert.ToString(r("Direction"))
        If Not IsDBNull(r("StartedAt")) Then d("startedAt") = Convert.ToDateTime(r("StartedAt")).ToString("hh:mm tt", CultureInfo.InvariantCulture)
        If Not IsDBNull(r("Latitude")) AndAlso Not IsDBNull(r("Longitude")) Then
            d("lat") = Convert.ToDouble(r("Latitude"))
            d("lng") = Convert.ToDouble(r("Longitude"))
            If Not IsDBNull(r("SpeedKmph")) Then d("speed") = Convert.ToDouble(r("SpeedKmph"))
            If Not IsDBNull(r("Heading")) Then d("heading") = Convert.ToDouble(r("Heading"))
            d("secondsAgo") = Convert.ToInt32(r("SecondsAgo"))
        End If
        Return d
    End Function

    Private Shared Function LiveForRoute(ByVal route As String) As Object
        Dim dt As DataTable = BusUtil.RunProc("dbo.usp_Bus_GetLive", BusUtil.P("@BusRouteNo", route))
        Dim list As New List(Of Object)
        For Each r As DataRow In dt.Rows
            list.Add(LiveRow(r))
        Next
        Return list
    End Function

    Private Shared Function StopsForRoute(ByVal route As String) As Object
        Dim list As New List(Of Object)
        Dim n As Integer
        If Not Integer.TryParse(route, n) Then Return list
        Dim dt As DataTable = BusUtil.RunProc("dbo.usp_Bus_RouteStops", BusUtil.P("@BusRouteNo", n))
        For Each r As DataRow In dt.Rows
            Dim d As New Dictionary(Of String, Object)
            d("no") = r("BusstopNo")
            d("name") = Convert.ToString(r("BusStopName"))
            d("morning") = Convert.ToString(r("arrivalTimeMorning"))
            d("afternoon") = Convert.ToString(r("arrivalTimeAfterNoon"))
            Dim lat As Double
            Dim lng As Double
            If BusUtil.ParseLatLng(r("StopX"), r("StopY"), lat, lng) Then
                d("lat") = lat
                d("lng") = lng
            End If
            list.Add(d)
        Next
        Return list
    End Function

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        If context.User Is Nothing OrElse Not context.User.Identity.IsAuthenticated Then
            Fail(context, 401, "Please log in")
            Return
        End If

        Try
            Dim isAdmin As Boolean = BusUtil.IsAdminUser(context.User)
            Dim res As New Dictionary(Of String, Object)
            res("serverTime") = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture)

            If context.Request.QueryString("all") = "1" Then
                If Not isAdmin Then
                    Fail(context, 403, "Not allowed")
                    Return
                End If
                res("buses") = LiveForRoute(Nothing)
                BusUtil.WriteJson(context, res)
                Return
            End If

            ' Which routes does this user own through a child?
            Dim mine As DataTable = BusUtil.RunProc("dbo.usp_Bus_MyRoutes", BusUtil.P("@LoginId", context.User.Identity.Name))
            Dim allowed As New List(Of String)
            Dim children As New List(Of Object)
            For Each r As DataRow In mine.Rows
                Dim route As String = Convert.ToString(r("BusRouteNO"))
                If Not allowed.Contains(route) Then allowed.Add(route)
                Dim c As New Dictionary(Of String, Object)
                c("stId") = r("StID")
                c("name") = Convert.ToString(r("StName"))
                c("route") = route
                c("stopNo") = r("BusstopNo")
                c("stopName") = Convert.ToString(r("BusStopName"))
                c("morning") = Convert.ToString(r("arrivalTimeMorning"))
                c("afternoon") = Convert.ToString(r("arrivalTimeAfterNoon"))
                Dim lat As Double
                Dim lng As Double
                If BusUtil.ParseLatLng(r("StopX"), r("StopY"), lat, lng) Then
                    c("lat") = lat
                    c("lng") = lng
                End If
                children.Add(c)
            Next
            res("children") = children

            Dim wanted As New List(Of String)
            Dim routeQ As String = Convert.ToString(context.Request.QueryString("route")).Trim()
            If routeQ <> "" Then
                If isAdmin OrElse allowed.Contains(routeQ) Then
                    wanted.Add(routeQ)
                Else
                    Fail(context, 403, "Not allowed")
                    Return
                End If
            Else
                wanted.AddRange(allowed)
            End If

            Dim routes As New Dictionary(Of String, Object)
            For Each route As String In wanted
                Dim one As New Dictionary(Of String, Object)
                one("stops") = StopsForRoute(route)
                one("live") = LiveForRoute(route)
                routes(route) = one
            Next
            res("routes") = routes
            BusUtil.WriteJson(context, res)
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("BusLive: " & ex.ToString())
            Fail(context, 500, "Server error")
        End Try
    End Sub

End Class
