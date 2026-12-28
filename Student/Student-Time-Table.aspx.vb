
Partial Class Student_Student_Time_Table
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim TotalPeriod, RecessPeriod As Integer
            Dim obj As New clsCommon
            Dim YrId, Classid As Integer
            YrId = obj.GetActiveAcadmicYear
            Classid = obj.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)
            TotalPeriod = obj.GetTotalPeriodsInClass(Classid, YrId)
            RecessPeriod = obj.GetRecessPeriodsInClass(Classid, YrId)
            
            LBLClasname.Text = obj.GetStudentField_ofStudent("Class", User.Identity.Name, YrId)

            obj.CreateTimeTableForClass_VarticalDays_ST(Classid, LBLTimeTable, TotalPeriod, RecessPeriod, YrId)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
