Imports System.Data

Partial Class Birthday_Default
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        getShowBirthday()
        getShowBirthday1()
    End Sub
    Public Sub getShowBirthday()
        Dim obj As New clsBithday
        Dim Dds As DataSet
        Dim strphoto As String = Nothing
        Dds = obj.GetStudentBirthday()
        obj.CloseCon()
        If (Dds.Tables(0).Rows.Count > 0) Then
            For i As Integer = 0 To Dds.Tables(0).Rows.Count - 1
                rptStudentBirthday.DataSource = Dds
                rptStudentBirthday.DataBind()
            Next
        Else
        End If
    End Sub
    Public Sub getShowBirthday1()
        Dim obj As New clsBithday
        Dim Dds As DataSet
        Dim strphoto As String = Nothing
        Dds = obj.GetTeachersBirthday()
        obj.CloseCon()
        If (Dds.Tables(0).Rows.Count > 0) Then
            For i As Integer = 0 To Dds.Tables(0).Rows.Count - 1
                rptTeachersbirthday.DataSource = Dds
                rptTeachersbirthday.DataBind()
               
            Next
        Else

        End If
    End Sub
    Public Function DateFormate(ByVal dt As DateTime) As String
        Try
            Dim obj As New clsCommon
            Dim ds As New DataSet
            Dim DateCreate As New DateTime
            Dim sup As String = Nothing
            Dim strdatefarmate As String = Nothing
            DateCreate = dt

            strdatefarmate = DateCreate.Day.ToString() & " -  " & DateCreate.Date.ToString("MMM")
            Return strdatefarmate
            obj.CloseConnection()
            obj = Nothing
        Catch ex As Exception

        End Try
    End Function
    Public Function DateWithYear(ByVal dt As DateTime) As String
        Try

            Dim obj As New clsCommon
            Dim ds As New DataSet
            Dim DateCreate As New DateTime
            Dim sup As String = Nothing
            Dim strdatefarmate As String = Nothing
            DateCreate = dt
           
            strdatefarmate = DateCreate.Day.ToString() & " -  " & DateCreate.Date.ToString("MMM") & "- " & DateCreate.Date.ToString("yyyy")
            Return strdatefarmate
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Function
   
End Class
