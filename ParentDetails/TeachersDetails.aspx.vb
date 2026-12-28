
Partial Class ParentDetails_TeacherDetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim TotalPeriod, RecessPeriod As Integer
            Dim obj As New clsCommon()
            Dim YrId, Classid As Integer
            Dim TeacherNme As String
            If IsPostBack <> True Then
                If Request.QueryString("Id") <> "" Then
                    GetTeacher_details(Request.QueryString("Id"))
                    LBLSendSMS.Text = "<a href='Send-Message-Single.aspx?ToId=" & Request.QueryString("Id") & "&tsp=1'  > Send Message </a>"
                    YrId = obj.GetActiveAcadmicYear
                    Classid = obj.GetStudentField_ofStudent_FromParent("StClass", User.Identity.Name, YrId)

                    TeacherNme = obj.GetTeachersFieldFromLoginId("Name", Request.QueryString("Id"))


                    TotalPeriod = obj.GetTotalPeriodsInClass(Classid, YrId)
                    RecessPeriod = obj.GetRecessPeriodsInClass(Classid, YrId)

                    LBLClasname.Text = obj.GetStudentField_ofStudent_FromParent("Class", User.Identity.Name, YrId)

                    obj.CreateTimeTableForClass_VarticalDays_ST_OneTeacher(Classid, LBLTimeTable, TotalPeriod, RecessPeriod, TeacherNme, YrId)
                    obj.CloseConnection()
                    obj = Nothing
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTeacher_details(ByVal loginid As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dim Student_login As String = ""
            Dim YrId, Classid As Integer
            Dim TeacherId As String = ""
            YrId = obj.GetActiveAcadmicYear
            Classid = obj.GetStudentField_ofStudent_FromParent("StClass", User.Identity.Name, YrId)
            ' Student_login = obj.GetStudentField_ofStudent_FromParent("STLoginId", User.Identity.Name, YrId)

            Dreader = obj.FatchDataFromTable("Select * from Teachers Where LoginId='" & loginid & "'")

            While Dreader.Read()


                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StdImages/" & Dreader("Photo")
                End If

                If IsDBNull(Dreader("Name")) = False Then
                    LBLNAme.Text = Dreader("Name")

                End If
                TeacherId = Dreader("sid")


            End While

            LBLTeacherTeaching.Text = obj.GetSubjectTeacherTeaches(TeacherId, Classid, YrId)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
