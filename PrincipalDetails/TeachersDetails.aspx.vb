
Partial Class PrincipalDetails_TeachersDetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                If Request.QueryString("Id") <> "" Then
                    GetTeacher_details(Request.QueryString("Id"))
                    LBLSendSMS.Text = "<a href='SendMessageSingle.aspx?ToId=" & Request.QueryString("Id") & "&tsp=1' onmouseover=document.but.src='/images/images/send_message_icon1.jpg' onmouseout=document.but.src='/images/images/sendmessage.jpg' > <img src='/images/images/sendmessage.jpg' border='0' NAME='but'/> </a>"
                    CreateTeacherTimetable()
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTeacher_details(ByVal loginid As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from Teachers Where LoginId='" & loginid & "'")

            While Dreader.Read()
                '<a href='SendMessageSingle.aspx?ToId=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "&tsp=1'

                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StdImages/" & Dreader("Photo")
                End If

                If IsDBNull(Dreader("Name")) = False Then
                    LBLNAme.Text = Dreader("Name")

                End If


            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub CreateTeacherTimetable()
        Try

            Dim TotalPeriod, RecessPeriod As Integer
            Dim obj As New clsCommon()
            Dim YrId, TeacherID As Integer
            YrId = obj.GetActiveAcadmicYear
            TeacherID = obj.GetTeachersField("SId", Request.QueryString("Id"))
            LBLTeachername.Text = obj.GetTeachersField("Name", Request.QueryString("Id"))
            TotalPeriod = obj.GetTotalPeriods
            RecessPeriod = obj.GetRecessPeriods
            LBLTotalP.Text = "Total Periods :" & obj.CreateTimeTableTeacher_VT(TeacherID, LBLTimeTable, TotalPeriod, RecessPeriod, 6, YrId)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
