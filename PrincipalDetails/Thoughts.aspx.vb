Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class PrincipalDetails_Thoughts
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

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, TeacherName As String
            Dim Active As Integer
            Dim Aid As Integer
            Dim YrId, Classid As Integer
            YrId = obj.GetActiveAcadmicYear

            TeacherName = obj.GetTeachersField("Name", User.Identity.Name)

            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("thought", "thoughtId")
                Lblid.Text = Aid
                StrInsert = "insert into thought( thoughtId, ThoughtTxt, Entered_by, Active )" & _
               " Values(" & Aid & ",'" & obj.ClearUpperQMark(txtThought.Content) & "','" & TeacherName & "  : (Teacher) ',0)"

            End If

            Try
                obj.FireQuery(StrInsert)
                Response.Redirect("thanks.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub
End Class
