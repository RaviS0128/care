
Partial Class Admin_LoginDetails_Delete_Users
    Inherits System.Web.UI.Page
    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Membership.DeleteUser(TxtOldId.Text)
        Catch ex As Exception

        End Try
    End Sub
End Class
