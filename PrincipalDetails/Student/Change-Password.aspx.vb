
Partial Class ParentDetails_Change_Password
    Inherits System.Web.UI.Page

    Protected Sub btnchangepassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnchangepassword.Click
        Try
            Dim oldpassword As String
        Dim obj As New clsCommon
        oldpassword = obj.GetPassword(User.Identity.Name)
        If txtoldpassword.Text = oldpassword Then
            obj.FireQuery("update Users_Roles_and_Passwords set Password='" & txtpassword.Text & "' where UserName='" & User.Identity.Name & "'")
                obj.FireQuery("update StudentDetails set ParentPassword='" & txtpassword.Text & "' where STLoginId='" & User.Identity.Name & "'")
                lblmessage.Text = "Your Password is change Successfully. "
        Else
            lblmessage.Text = "<br>Old password is wrong.Please enter valid password."
        End If

        obj.CloseConnection()
        obj = Nothing
        Catch ex As Exception

        End Try

    End Sub
End Class
