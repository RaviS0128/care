Imports System
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Security.Cryptography
Imports System.Text
Imports System.Web
Imports System.Web.Script.Serialization

' Helper functions shared by the live bus tracking handlers and pages.
' Put this file in the App_Code folder.
Public Module BusUtil

    ' EDIT: the name of your connection string in web.config
    Public Const ConnName As String = "netcare"

    ' EDIT: role names that may see every bus and the admin map
    Public ReadOnly AdminRoles As String() = New String() {"Admin"}

    Public Function ConnStr() As String
        Return ConfigurationManager.ConnectionStrings(ConnName).ConnectionString
    End Function

    ' The device token is never stored. Only its SHA-256 hash is.
    Public Function HashToken(ByVal token As String) As Byte()
        Using sha As SHA256 = SHA256.Create()
            Return sha.ComputeHash(Encoding.UTF8.GetBytes(token))
        End Using
    End Function

    ' 24 random bytes -> 32 characters
    Public Function NewToken() As String
        Dim b(23) As Byte
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(b)
        End Using
        Return Convert.ToBase64String(b).Replace("+", "-").Replace("/", "_")
    End Function

    Public Function IsAdminUser(ByVal user As System.Security.Principal.IPrincipal) As Boolean
        If user Is Nothing OrElse Not user.Identity.IsAuthenticated Then Return False
        For Each r As String In AdminRoles
            If user.IsInRole(r) Then Return True
        Next
        Return False
    End Function

    Public Function P(ByVal name As String, ByVal value As Object) As SqlParameter
        If value Is Nothing Then value = DBNull.Value
        Return New SqlParameter(name, value)
    End Function

    Public Function PHash(ByVal hash As Byte()) As SqlParameter
        Dim prm As New SqlParameter("@TokenHash", SqlDbType.VarBinary, 32)
        prm.Value = hash
        Return prm
    End Function

    Public Function RunProc(ByVal procName As String, ByVal ParamArray prm() As SqlParameter) As DataTable
        Dim dt As New DataTable()
        Using cn As New SqlConnection(ConnStr())
            Using cmd As New SqlCommand(procName, cn)
                cmd.CommandType = CommandType.StoredProcedure
                If prm IsNot Nothing Then cmd.Parameters.AddRange(prm)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Sub WriteJson(ByVal ctx As HttpContext, ByVal obj As Object, Optional ByVal status As Integer = 200)
        ctx.Response.StatusCode = status
        ctx.Response.ContentType = "application/json"
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache)
        ctx.Response.Cache.SetNoStore()
        Dim js As New JavaScriptSerializer()
        ctx.Response.Write(js.Serialize(obj))
    End Sub

    ' StopX / StopY are saved as text in your Bus Stands table. For places in India the latitude is
    ' between 8 and 37 and the longitude between 68 and 98, so whichever column holds the smaller
    ' number is the latitude. (For a school outside India change these limits.)
    Public Function ParseLatLng(ByVal x As Object, ByVal y As Object, ByRef lat As Double, ByRef lng As Double) As Boolean
        Dim a As Double
        Dim b As Double
        If Not Double.TryParse(Convert.ToString(x).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, a) Then Return False
        If Not Double.TryParse(Convert.ToString(y).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, b) Then Return False
        If a >= 6 AndAlso a <= 38 AndAlso b >= 66 AndAlso b <= 99 Then
            lat = a
            lng = b
            Return True
        End If
        If b >= 6 AndAlso b <= 38 AndAlso a >= 66 AndAlso a <= 99 Then
            lat = b
            lng = a
            Return True
        End If
        Return False
    End Function

End Module
