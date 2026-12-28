Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class PrincipalDetails_Default2
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            Dim YrId, TeacherId As Integer
            Dim Student_login As String = ""
            Try
                YrId = obj.GetActiveAcadmicYear
                TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
                If IsPostBack <> True Then
                    obj.CreateTeacherList_ForManagement(LBLTeachers, User.Identity.Name)
                    obj.CreateTeacherList_ForFacilitator(lblITExecutive, User.Identity.Name)
                    obj.GetDataInDropDown_label(LStClass, "SELECT CLassID, Class_Name +'-'+ Section as Class FROM Class where  (Yrid = " & YrId & ") order by ClassId", "CLass", "ClassId", "Select")
                    If LStClass.Items.Count > 1 Then
                        LStClass.SelectedIndex = 25
                        obj.CreateStudentlist_forManagement(LBLStudents, YrId, LStClass.SelectedValue)
                    End If
                    If Application("dt") = "" Then
                        Application("dt") = ""
                    End If
                    GetAllTeachers()
                    GetTeacher_details()
                End If
            Catch ex As Exception

            End Try
            obj.FireQuery("Update Users_Roles_and_Passwords set LastLoginDate='" & DateAndTime.Now & "' where  UserName ='" & User.Identity.Name & "'")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Public Sub GetAllTeachers()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon
            Dim sqlquery As String
            sqlquery = "SELECT     *, CAST(DAY(Dob) AS VARCHAR(2)) + ' ' + DATENAME(MM, Dob) AS date1, DATEPART(month, Dob) AS PMM, DAY(Dob) AS PDD"
            sqlquery += " FROM  Teachers WHERE     (DATEPART(dayofyear, Dob) BETWEEN DATEPART(dayofyear, GETDATE()) AND DATEPART(dayofyear, DATEADD(day, 15, GETDATE())))  and Active=1 "
            sqlquery += " ORDER BY PMM, PDD"
            Dreader = obj.FatchDataFromTable(sqlquery)
            Dreader.Close()
            Dreader = Nothing
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub LStClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LStClass.SelectedIndexChanged
        Try

            Dim obj As New clsCommon()
            Dim YrId, TeacherId As Integer
            Dim Student_login As String = ""
            YrId = obj.GetActiveAcadmicYear
            TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
            If LStClass.SelectedIndex = 0 Then
                obj.CreateStudentlist_forPrincipal(LBLStudents, YrId, 0)
            Else
                obj.CreateStudentlist_forPrincipal(LBLStudents, YrId, LStClass.SelectedValue)
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTeacher_details()
        Try
            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon
            Dreader = obj.FatchDataFromTable("Select * from Teachers Where LoginId='" & Page.User.Identity.Name & "'")
            While Dreader.Read()

                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StdImages/" & Dreader("Photo")

                End If

                If IsDBNull(Dreader("Name")) = False Then
                    LBLName.Text = Dreader("Name")

                End If
                If IsDBNull(Dreader("Dob")) = False Then
                    lblDOB.Text = CDate(Dreader("Dob")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("Address")) = False Then
                    lbladdress.Text = Dreader("Address")
                End If

                If IsDBNull(Dreader("Mobile")) = False Then
                    lblcontactno.Text = Dreader("Mobile")
                End If
                lblreadmore.Text = " <a href='My-Profile.aspx?Id=" & Page.User.Identity.Name & "' style='text-decoration:none;font-weight: bold; color: #4F5458;'>Read More </a>"

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
