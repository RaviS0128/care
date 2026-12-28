
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_LoginDetails_Create_Logins_For_Class_wize
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Sub GetAllClassesAndAcadmicYear()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by Slno", "ClassName", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                GetAllClassesAndAcadmicYear()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater(ByVal ClassId As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            Dim NoOFRows As Integer = 100
            IDSett = objBlogCodes.GetStudents(YrId, ClassId)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = NoOFRows
            Dim curPage As Integer
            If Not IsNothing(Request.QueryString("Page")) Then
                curPage = Convert.ToInt32(Request.QueryString("Page"))
                pageNo = curPage
            Else
                curPage = 1
                pageNo = 1
            End If
            PDSource.CurrentPageIndex = curPage - 1
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        GetDataInRepeater(LstClass.Items(LstClass.SelectedIndex).Value)
    End Sub

    Protected Sub BtnSaveRpt_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSaveRpt.Click

        Dim StrInsert, StID, StName As String

        Try
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                    StID = CType(ctr.FindControl("LBLSLNO"), Label).Text
                    StName = CType(ctr.FindControl("LBLStName"), Label).Text
                    CreareLogins(StID, StName)
                End If
            Next
            LblMsg.Text += "Done"
        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try

    End Sub
    Public Sub CreareLogins(ByVal Aid As Integer, ByVal Stname As String)
        Try

            Dim obj As New clsCommon()
            Dim LoginId As String = ""
            Dim Passwd As String = ""
            Dim emailid As String = ""
            Dim LoginIdForParents As String = ""
            Dim PasswdForParents As String = ""
            Dim emailidForParents As String = ""
            Dim PR As New Random
            Passwd = PR.Next(1000, 50000)
            PasswdForParents = Aid & "" & CInt(PR.Next(2000, 5000))
            LoginId = GetFirstName(Stname) & "" & Aid
            LoginIdForParents = "p" & LoginId
            emailid = LoginId & "@xyz.in"
            Passwd = Aid & "" & CInt(PR.Next(2000, 5000))
            emailidForParents = LoginIdForParents & "@xyz.in"
            Dim Iquery As String = "Update studentdetails set "
            Iquery += "STLoginId='" & LoginId & "',"
            Iquery += "StPassword='" & Passwd & "',"
            Iquery += "ParentUser='" & LoginIdForParents & "',"
            Iquery += "ParentPassword='" & PasswdForParents & "'"
            Iquery += " where StID=" & Aid
            obj.FireQuery(Iquery)
            obj.CloseConnection()
            obj = Nothing
            ' lblmsg.Text += Iquery & "<br />"

            CreateUsers(LoginId, Passwd, emailid)
            CreateParentsUsers(LoginIdForParents, PasswdForParents, emailidForParents)

        Catch ex As Exception

        End Try
    End Sub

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
            LblMsg.Text += "There was a problem creating an account FOR Students" & Err.Description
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
            LblMsg.Text += "There was a problem creating an account FOR Parents" & Err.Description
            Exit Sub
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
End Class
