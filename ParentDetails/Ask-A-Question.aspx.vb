Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_Ask_A_Question
    Inherits System.Web.UI.Page
    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, Usr, MyRole As String
            Dim Active As Integer
            Dim Aid As Integer
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Usr = User.Identity.Name
            MyRole = Roles.GetRolesForUser(User.Identity.Name)(0).ToString
            Aid = obj.GetMaxID("QuestionnaireMst", "Qid")
            StrInsert = "insert into QuestionnaireMst(  Yrid, Qid, Question, QDate, Userid, Role, AskedTo, Varified )" & _
            " Values(" & YrId & "," & Aid & ",'" & obj.ClearUpperQMark(txtThought.Content) & "','" & obj.GetIndianDateTime & "','" & Usr & "','" & MyRole & "',0,0)"

            Try
                obj.FireQuery(StrInsert)
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try
            Response.Redirect("thanks.aspx")

        Catch ex As Exception

        End Try
    End Sub
End Class
