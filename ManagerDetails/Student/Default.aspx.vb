Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Student_Default
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            Dim YrId, Classid, ClassStd As Integer
            'Try Class_Std
            YrId = obj.GetActiveAcadmicYear
            Classid = obj.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)
            ClassStd = obj.GetStudentField_ofStudent("Class_Std", User.Identity.Name, YrId)
            Session("login") = User.Identity.Name
            Session("Yrid") = YrId
            If IsPostBack <> True Then
                obj.CreateMyTeacherList(Classid, LBLTeachers, YrId, 1)
                obj.CreateCLassMateList(Classid, LBLStudents, YrId, User.Identity.Name)
                ' obj.GetThoughtRandom(Lblthought)
                ' LBLAlerts.Text += "<table cellspacing='3' border=0><tr>" & obj.GetMsg_alert(User.Identity.Name)
                '  LBLAlerts.Text += "<tr>" & obj.GetCicular(YrId, 1) & "</tr>"
                ' LBLAlerts.Text += "<tr>" & obj.GetAssignment(Classid) & "</tr> </table>"
                'LBLActivity.Text = obj.GetUpcomingActivitiesStudents(YrId, Classid)
                'LBLQuestion.Text = obj.GetLatestQuestion
                GetAllTeachers()
                If ClassStd >= 9 And ClassStd <= 10 Then
                    '  LblLink_.Text = "<Marquee> <a href='ReportCardDtls.aspx' style='text-decoration:none;font-weight: bold; font-size:12px; color: Green;'> Details Entry For IX And X Class </a></Marquee>"
                End If
            End If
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
            sqlquery += " FROM  Teachers WHERE     (DATEPART(dayofyear, Dob) BETWEEN DATEPART(dayofyear, GETDATE()) AND DATEPART(dayofyear, DATEADD(day, 15, GETDATE()))) "
            sqlquery += " ORDER BY PMM, PDD"
            Dreader = obj.FatchDataFromTable(sqlquery)
            ' lblFProj.Text = "<table style='width: 2520px;' id='table-content' align='center' border='0' cellpadding='0' cellspacing='0'>"
            '  " CAST(DAY(dob) AS VARCHAR(2)) + ' ' + DATENAME(MM, dob) AS date1"

            ' lblFProj.Text += " <tbody><tr>"
            While Dreader.Read()
                'lblFProj.Text += "<td><div style='border:solid 0px gray;'>" & obj.GetTeacherIamgeAndName(Dreader("Sid"), ) & "</div></td>"
                '   lblFProj.Text += "<td><div class='back' >" & "<a href='Send-Message-Single.aspx?ToId=" & Dreader("LoginID") & "&tsp=1' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & Dreader("Photo") & "'   border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(Dreader("Name").ToString(), 1, 10) & "<br>" & Dreader("date1") & "</center></a>" & "</div></td>"
            End While
            'lblFProj.Text += " </tr></tbody></table>"
            Dreader.Close()
            Dreader = Nothing
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DropDownList1.SelectedIndexChanged
        Try

            Dim obj As New clsCommon
            Dim YrId, Classid As Integer
            YrId = obj.GetActiveAcadmicYear
            Classid = obj.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)
            If DropDownList1.SelectedIndex = 0 Then
                obj.CreateMyTeacherList(Classid, LBLTeachers, YrId, 1)
            Else
                obj.CreateMyTeacherList(Classid, LBLTeachers, YrId, 2)
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

End Class

