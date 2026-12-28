Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient

Public Class clsBithday
    Private Birthdaystr As String
    Public strcon As SqlConnection
    Dim Dreader As System.Data.SqlClient.SqlDataReader
    Public cmd As SqlCommand
    Dim selectstringCmd As String
    Dim Adapter As SqlDataAdapter
    Dim dsDataset As DataSet
    Public Sub New()
        Birthdaystr = System.Web.Configuration.WebConfigurationManager.ConnectionStrings("netcare").ToString()
        strcon = New SqlConnection(Birthdaystr)
        Try
            strcon.Open()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub CloseCon()
        strcon.Close()
        strcon.Dispose()
    End Sub
    Public Function GetStudentBirthday() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim data As New DataSet
        strCmd = "select * from ViewStudentMstClass  where (365 + datediff(d,getdate(),cast(cast(datepart(yy,getdate()) as varchar(4)) + '-' + cast(datepart(m,StDOB) as varchar(2)) + '-' + cast(datepart(d,StDOB) as varchar(2)) as datetime))) % 365 < 365"
        cmd = New SqlCommand(strCmd, strcon)
        Adapter.SelectCommand = cmd
        Adapter.Fill(data)
        GetStudentBirthday = data
    End Function
    Public Function GetTeachersBirthday() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim data As New DataSet
        strCmd = "select * from Teachers  where (365 + datediff(d,getdate(),cast(cast(datepart(yy,getdate()) as varchar(4)) + '-' + cast(datepart(m,DOB) as varchar(2)) + '-' + cast(datepart(d,DOB) as varchar(2)) as datetime))) % 365 < 365"
        cmd = New SqlCommand(strCmd, strcon)
        Adapter.SelectCommand = cmd
        Adapter.Fill(data)
        GetTeachersBirthday = data
    End Function
End Class
