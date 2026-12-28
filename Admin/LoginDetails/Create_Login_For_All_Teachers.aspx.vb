Imports System
Imports System.Data
Imports System.Configuration
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Data.SqlClient
Imports System.Net.Mail
Imports AjaxControlToolkit
Partial Class Admin_LoginDetails_Create_Login_For_All_Teachers
    Inherits System.Web.UI.Page
    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try

            Dim IDSett As New DataSet
            Dim objMailbox As New clsclassmail
            IDSett = objMailbox.GetAllTeachers
            Dim LoginId As String = ""
            Dim Passwd As String = ""
            Dim emailid As String = ""

            Dim PR As New Random

            If IDSett.Tables(0).Rows.Count > 0 Then
                For i = 0 To IDSett.Tables(0).Rows.Count - 1
                    Passwd = CInt(PR.Next(1000, 50000))
                    LoginId = Trim((IDSett.Tables(0).Rows(i)("FirstName").ToString))
                    If IsDBNull(IDSett.Tables(0).Rows(i)("sid").ToString) = False Then
                        LoginId += "" & Trim(IDSett.Tables(0).Rows(i)("sid").ToString)
                    End If
                    emailid = LoginId & "@xyz.in"
                    Passwd = LoginId + "" + Passwd

                    Dim Iquery As String = "Update teachers set "
                    Iquery += "LoginID='" & LoginId & "',"
                    Iquery += "Password='" & Passwd & "'"
                    Iquery += " where SID=" & IDSett.Tables(0).Rows(i)("sid").ToString
                    objMailbox.FireQuery(Iquery)
                    DeleteUsers(LoginId)
                    CreateUsers(LoginId, Passwd, emailid)

                Next
            End If
            objMailbox.CloseConnection()

        Catch ex As Exception

        End Try
    End Sub
    Public Function GetFirstName(ByVal Name As String) As String
        Dim TempStr As String = ""
        For i As Integer = 0 To Name.Length - 1
            If Name(i) = " " Then
                GoTo over
            Else
                TempStr += Name(i)
            End If
        Next
over:
        Return TempStr
    End Function
    Sub CreateUsers(ByVal username As String, ByVal Password As String, ByVal emailid As String)
        Try
            Dim IStatus As Web.Security.MembershipCreateStatus
            Dim iuser As String = username
            Dim iuserPassword As String = Password
            Dim iuserSecEmail As String = emailid
            Membership.DeleteUser(iuser)
            Membership.CreateUser(iuser, iuserPassword, iuserSecEmail, "Question", "Answer", True, IStatus)
            If Roles.RoleExists("Teacher") = False Then Roles.CreateRole("Teacher")
            Roles.AddUserToRole(iuser, "Teacher")
        Catch ex As Exception

            lblmsg.Text += "<br>A problem creating an account FOR Teacher" & Err.Description
            Exit Sub
        End Try

    End Sub
    Sub DeleteUsers(ByVal username As String)
        Try
            'Roles.RemoveUserFromRoles(username, "Teachers")
            Membership.DeleteUser(username)
        Catch ex As Exception

            ' lblmsg.Text += "<br>There was a problem creating an account FOR Teacher" & Err.Description
            Exit Sub
        End Try

    End Sub
End Class

