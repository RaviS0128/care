Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class TeacherDetails_Default
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        Dim YrId, TeacherId As Integer
        Dim Student_login As String = ""
        Try
            YrId = obj.GetActiveAcadmicYear
            TeacherId = obj.GetTeachersField("SId", User.Identity.Name)


            If IsPostBack <> True Then
                obj.CreateTeacherList_ForTeachers(LBLTeachers, User.Identity.Name)
                obj.CreateTeacherList_ForFacilitator(LBLFacilitor, User.Identity.Name)
                obj.GetDataInDropDown_label(LStClass, "SELECT distinct (ClassId), Class FROM TeacherClass where  TeacherID=" & TeacherId & " AND (Yrid = " & YrId & ") order by ClassId", "CLass", "ClassId", "All")
                If LStClass.Items.Count > 1 Then
                    LStClass.SelectedIndex = 1
                    obj.CreateStudentlist_forTeacher(TeacherId, LBLStudents, YrId, LStClass.SelectedValue)
                End If
                'obj.GetThoughtRandom(Lblthought)
                'LBLAlerts.Text += "<table cellspacing='3' border=0 ><tr>" & obj.GetMsg_alert(User.Identity.Name) & "</tr>"
                'LBLAlerts.Text += "<tr>" & obj.GetCicular(YrId, 2) & "</tr> </table>"
                'LBLQuestion.Text = obj.GetLatestQuestion
                ''LBLAlerts.Text += "<br>" & obj.GetAssignment(Classid)
                'LBLActivity.Text = obj.GetUpcomingActivitiesFromAll(YrId)
                GetAllTeachers()

            End If
        Catch ex As Exception
            ' LBLAlerts.Text += "Error :" & ex.ToString
        End Try
        obj.FireQuery("Update Users_Roles_and_Passwords set LastLoginDate='" & DateAndTime.Now & "' where  UserName ='" & User.Identity.Name & "'")

        obj.CloseConnection()
        obj = Nothing

    End Sub
    Public Sub GetAllTeachers()
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon
        Dim sqlquery As String
        sqlquery = "SELECT     *, CAST(DAY(Dob) AS VARCHAR(2)) + ' ' + DATENAME(MM, Dob) AS date1, DATEPART(month, Dob) AS PMM, DAY(Dob) AS PDD"
        sqlquery += " FROM  Teachers WHERE     (DATEPART(dayofyear, Dob) BETWEEN DATEPART(dayofyear, GETDATE()) AND DATEPART(dayofyear, DATEADD(day, 15, GETDATE())))  and Active=1 "
        sqlquery += " ORDER BY PMM, PDD"
        Dreader = obj.FatchDataFromTable(sqlquery)
        ' lblFProj.Text = "<table style='width: 2520px;' id='table-content' align='center' border='0' cellpadding='0' cellspacing='0'>"
        '  " CAST(DAY(dob) AS VARCHAR(2)) + ' ' + DATENAME(MM, dob) AS date1"

        ' lblFProj.Text += " <tbody><tr>"
        While Dreader.Read()
            'lblFProj.Text += "<td><div style='border:solid 0px gray;'>" & obj.GetTeacherIamgeAndName(Dreader("Sid"), ) & "</div></td>"
            '   lblFProj.Text += "<td><div style='border:dotted 0px gray; width:74px;background-color:#DEDEDE;padding-top:5px;'>" & "<a href='SendMessageSingle.aspx?ToId=" & Dreader("LoginID") & "&tsp=1' style='text-decoration:none;'> <center><img src='/StdImages/Thumbs/" & Dreader("Photo") & "'   border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(Dreader("Name").ToString(), 1, 10) & "<br>" & Dreader("date1") & "</center></a>" & "</div></td>"
        End While
        'lblFProj.Text += " </tr></tbody></table>"
        Dreader.Close()
        Dreader = Nothing
        obj.CloseConnection()
        obj = Nothing
    End Sub
   

    Protected Sub LStClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LStClass.SelectedIndexChanged
        Dim obj As New clsCommon()
        Dim YrId, TeacherId As Integer
        Dim Student_login As String = ""
        YrId = obj.GetActiveAcadmicYear
        TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
        If LStClass.SelectedIndex = 0 Then
            obj.CreateStudentlist_forTeacher(TeacherId, LBLStudents, YrId, 0)
        Else
            obj.CreateStudentlist_forTeacher(TeacherId, LBLStudents, YrId, LStClass.SelectedValue)
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
End Class
