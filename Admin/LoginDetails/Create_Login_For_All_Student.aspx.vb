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
Partial Class Admin_LoginDetails_Create_Login_For_All_Student
    Inherits System.Web.UI.Page
    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try

            Dim IDSett As New DataSet
            Dim objMailbox As New clsclassmail
            IDSett = objMailbox.GetAllStudents
            Dim LoginId As String = ""
            Dim Passwd As String = ""
            Dim emailid As String = ""
            Dim LoginIdForParents As String = ""
            Dim PasswdForParents As String = ""
            Dim emailidForParents As String = ""
            Dim PR As New Random
            If IDSett.Tables(0).Rows.Count > 0 Then
                For i = 0 To IDSett.Tables(0).Rows.Count - 1
                    ' Passwd = CInt(PR.Next(10000, 50000))
                    PasswdForParents = IDSett.Tables(0).Rows(i)("stid") & "" & CInt(PR.Next(10000, 50000))
                    LoginId = Trim(GetFirstName(IDSett.Tables(0).Rows(i)("StName"))) & "" & IDSett.Tables(0).Rows(i)("stid")
                    LoginIdForParents = "p" & LoginId
                    emailid = LoginId & "@xyz.in"
                    Passwd = IDSett.Tables(0).Rows(i)("stid").ToString + "" + CInt(PR.Next(10000, 50000)).ToString
                    emailidForParents = LoginIdForParents & "@xyz.in"
                    Dim Iquery As String = "Update studentdetails set "
                    Iquery += "STLoginId='" & LoginId & "',"
                    Iquery += "StPassword='" & Passwd & "',"
                    Iquery += "ParentUser='" & LoginIdForParents & "',"
                    Iquery += "ParentPassword='" & PasswdForParents & "'"
                    Iquery += " where StID=" & IDSett.Tables(0).Rows(i)("Stid")
                    objMailbox.FireQuery(Iquery)
                    DeleteUsers(LoginId)
                    CreateUsers(LoginId, Passwd, emailid)
                    CreateParentsUsers(LoginIdForParents, PasswdForParents, emailidForParents)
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
            If Roles.RoleExists("Student") = False Then Roles.CreateRole("Student")
            Roles.AddUserToRole(iuser, "Student")
        Catch ex As Exception
            lblmsg.Text = "There was a problem creating an account FOR Students" & Err.Description
            Exit Sub
        End Try

    End Sub
    Sub CreateParentsUsers(ByVal username As String, ByVal Password As String, ByVal emailid As String)
        Try
            Dim IStatus As Web.Security.MembershipCreateStatus
            Dim iuser As String = username
            Dim iuserPassword As String = Password
            Dim iuserSecEmail As String = emailid
            Membership.DeleteUser(iuser)
            Membership.CreateUser(iuser, iuserPassword, iuserSecEmail, "Question", "Answer", True, IStatus)
            If Roles.RoleExists("Parent") = False Then Roles.CreateRole("Parent")
            Roles.AddUserToRole(iuser, "Parent")
        Catch ex As Exception
            lblmsg.Text = "There was a problem creating an account FOR Parents" & Err.Description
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

