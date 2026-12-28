
Partial Class TeacherDetails_TimeTable_for_Teacher
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim TotalPeriod, RecessPeriod As Integer
            Dim obj As New clsCommon()
            Dim YrId, TeacherID As Integer
            YrId = obj.GetActiveAcadmicYear
            TeacherID = obj.GetTeachersField("SId", User.Identity.Name)

            LBLTeachername.Text = obj.GetTeachersField("Name", User.Identity.Name)
            TotalPeriod = obj.GetTotalPeriods
            RecessPeriod = obj.GetRecessPeriods

            LBLTotalP.Text = "Total Periods :" & obj.CreateTimeTableTeacher_VT(TeacherID, LBLTimeTable, TotalPeriod, RecessPeriod, 6, YrId)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
