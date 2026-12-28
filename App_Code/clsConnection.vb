
Imports System.Data.SqlClient

Public Class NConnection
    Private objconn As New SqlConnection
    Private connstring As String = System.Web.Configuration.WebConfigurationManager.ConnectionStrings("netcare").ToString()
    Public ReadOnly Property _connstring() As System.String
        Get
            Return connstring
        End Get
    End Property
    Public Function connectioncreate() As SqlConnection
        Me.objconn = New SqlConnection(connstring)
        Return objconn
    End Function


End Class
