
Partial Class Admin_LoginDetails_Create_Users
    Inherits System.Web.UI.Page
    Dim NewUser As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    Protected Sub AssignUserToRoles_Activate(ByVal sender As Object, ByVal e As EventArgs)

        CheckBoxList1.DataSource = Web.Security.Roles.GetAllRoles
        CheckBoxList1.DataBind()

    End Sub
    Protected Sub AssignUserToRoles_Deactivate(ByVal sender As Object, ByVal e As EventArgs)

        Dim i As Integer
        For i = 0 To CheckBoxList1.Items.Count - 1
            If CheckBoxList1.Items(i).Selected = True Then
                Web.Security.Roles.AddUserToRole(CreateUserWizard1.UserName, CheckBoxList1.Items(i).Value)
            End If
        Next
    End Sub
    Protected Sub CompleteWizardStep1_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles CompleteWizardStep1.Deactivate
        Response.Redirect("Create_users.aspx")
    End Sub
    Protected Sub CreateUserWizard1_CreatedUser(ByVal sender As Object, ByVal e As System.EventArgs) Handles CreateUserWizard1.CreatedUser
        NewUser = CreateUserWizard1.UserName.ToString
    End Sub

End Class
