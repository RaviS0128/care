Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Student_Thought
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            Application("Mode") = 0
        End If
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()

        Dim obj As New clsCommon()
        Dim StrInsert, StudentClass, StudentName As String
        Dim Active As Integer
        Dim Aid As Integer
        Dim YrId, Classid As Integer
        YrId = obj.GetActiveAcadmicYear
        StudentClass = obj.GetStudentField_ofStudent("Class", User.Identity.Name, YrId)
        StudentName = obj.GetStudentField_ofStudent("StName", User.Identity.Name, YrId)

        If Application("Mode") = 0 Then

            LblMsg.Text = ""
            Aid = obj.GetMaxID("thought", "thoughtId")
            Lblid.Text = Aid
            StrInsert = "insert into thought( thoughtId, ThoughtTxt, Entered_by, Active )" & _
           " Values(" & Aid & ",'" & obj.ClearUpperQMark(txtThought.Content) & "','" & StudentName & " Class: " & StudentClass & "',0)"

        End If

        Try
            obj.FireQuery(StrInsert)
            Response.Redirect("default.aspx")
        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try

    End Sub
End Class
