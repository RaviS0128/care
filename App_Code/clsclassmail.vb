Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient

Public Class clsclassmail
    Private connString As String
    Private Con As SqlConnection
    Dim Dreader As System.Data.SqlClient.SqlDataReader
    Dim cmd As SqlCommand
    Dim selectCmd As String
    Dim Adapter As SqlDataAdapter
    Dim ds As DataSet
    Public Sub New()
        Try
            connString = System.Web.Configuration.WebConfigurationManager.ConnectionStrings("netcare").ToString()
            Con = New SqlConnection(connString)
            Con.Open()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub CloseConnection()
        Con.Close()
        Con.Dispose()
    End Sub
    Public Sub FireQuery(ByVal Query As String)
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = Query
        cmd = New SqlCommand(selectCmd, Con)
        cmd.ExecuteNonQuery()
    End Sub
    Public Function ClearUpperQMark(ByVal Str As String) As String
        Dim temp As String = ""
        For m As Integer = 1 To Str.Length
            If Mid(Str, m, 1) <> Chr(39) Then
                temp = temp & Mid(Str, m, 1)
            Else
                temp = temp & Chr(39) & Chr(39)
            End If
        Next
        ClearUpperQMark = temp
    End Function
    Public Function GetUserPatientsSentMails(ByVal str As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM Mailbox where FromID= '" & str & "' and isdeleted=0 order By CreatedOn"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetUserPatientsSentMails = ds
        '        Return ds.Tables(0)
    End Function
    Public Function GetUserPatientsInputMails(ByVal str As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM Mailbox where ToID= '" & str & "' and isdeleted=0 order By CreatedOn"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetUserPatientsInputMails = ds
        '        Return ds.Tables(0)
    End Function

    Public Function GetUserPatientsTrashMails(ByVal str As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM Mailbox where (ToID= '" & str & "' or fromid='" & str & "') and isdeleted=1 order By CreatedOn"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetUserPatientsTrashMails = ds
        '        Return ds.Tables(0)
    End Function

    Public Function GetUserMailById(ByVal MID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM Mailbox where MailId= " & MID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetUserMailById = ds
        '        Return ds.Tables(0)
    End Function


    Public Function GetParentsByLoginId(ByVal str As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM ParentsMaster where LoginID= '" & str & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetParentsByLoginId = ds
        '        Return ds.Tables(0)
    End Function
    Public Function GetAllActiveClassesFromSingleWing(ByVal wid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM class where wingid=" & wid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllActiveClassesFromSingleWing = ds
        '        Return ds.Tables(0)
    End Function
    Public Function GetAllActiveWings() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM wingmst where active=1"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllActiveWings = ds
        '        Return ds.Tables(0)
    End Function
    Public Function GetSingleActiveWing(ByVal wid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM wingmst where active=1 and wingid=" & wid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSingleActiveWing = ds
        '        Return ds.Tables(0)
    End Function
    Public Function GetAllActiveStudentsFromASingleClassID(ByVal CId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM studentdetails where Stclass=" & CId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllActiveStudentsFromASingleClassID = ds
        '        Return ds.Tables(0)
    End Function
    Public Function GetAllStudents() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM studentdetails order by stid"
        'selectCmd = "SELECT * FROM studentdetails where stid=7"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllStudents = ds
        '        Return ds.Tables(0)
    End Function
    Public Function GetAllTeachers() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM TEachers"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllTeachers = ds
        '        Return ds.Tables(0)
    End Function
End Class
