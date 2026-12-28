Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_Thoughts
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                Application("Mode") = 0
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, StudentClass, StudentName, Parent As String
            Dim Active As Integer
            Dim Aid As Integer
            Dim YrId, Classid As Integer
            YrId = obj.GetActiveAcadmicYear
            StudentClass = obj.GetStudentField_ofStudent_FromParent("Class", User.Identity.Name, YrId)
            StudentName = obj.GetStudentField_ofStudent_FromParent("StName", User.Identity.Name, YrId)
            Parent = obj.GetStudentField_ofStudent_FromParent("ContactPerson", User.Identity.Name, YrId)
            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("thought", "thoughtId")
                Lblid.Text = Aid
                StrInsert = "insert into thought( thoughtId, ThoughtTxt, Entered_by, Active )" & _
               " Values(" & Aid & ",'" & obj.ClearUpperQMark(txtThought.Content) & "','" & Parent & " Parent  of ( " & StudentName & " Class: " & StudentClass & ") ',0)"

            End If

            Try
                obj.FireQuery(StrInsert)
                Response.Redirect("Thanks.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub
End Class
