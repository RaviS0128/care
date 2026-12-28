
Partial Class ParentDetails_Leave_Application
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        Dim YrId, Classid As Integer
        Dim Student_login As String = ""
        Try
            ' Student_login = obj.GetStudentField_ofStudent_FromParent("STLoginId", User.Identity.Name, YrId)
            'Session("login") = Student_login
            'Session("Yrid") = YrId
            If IsPostBack <> True Then
                YrId = obj.GetActiveAcadmicYear
                LBlStudentName.Text = obj.GetStudentField_ofStudent_FromParent("Stname", User.Identity.Name, YrId)
                LBlClass.Text = obj.GetStudentField_ofStudent_FromParent("Class", User.Identity.Name, YrId)
                LBlClassId.Text = obj.GetStudentField_ofStudent_FromParent("stClass", User.Identity.Name, YrId)
                'TxtADate.Text = obj.GetIndianDateTime
            End If
        Catch ex As Exception

        End Try
        obj.CloseConnection()
        obj = Nothing

    End Sub
    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()

        Dim obj As New clsCommon()
        Dim StrInsert As String
        Dim DayType As Integer
        Dim Aid As Integer
        Dim YrId As Integer
        Aid = obj.GetMaxID("LeaveApplication", "AplicationID")
        Lblid.Text = Aid
        StrInsert = "insert into LeaveApplication( AplicationID, UserId, ApDate, TotalDays, StudentName, CLassName,ClassId,Reason, DateFrom, DateTo, LeaveSubmitedBy, IsAproved, Remarks )"
        StrInsert += " Values(" & Aid & ",'" & User.Identity.Name & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(TxtTotalNoOfDays.Text)
        StrInsert += "','" & obj.ClearUpperQMark(LBlStudentName.Text) & "','" & obj.ClearUpperQMark(LBlClass.Text) & "'," & LBlClassId.Text & ",'" & obj.ClearUpperQMark(TxtReason.Text)
        StrInsert += "','" & TxtFromDate.Text & "','" & TxtToDate.Text & "','" & obj.ClearUpperQMark(TxtSubmitedby.Text) & "',0,'Waiting')"
        Try
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing
            ' LblMsg.Text = StrInsert
            Response.Redirect("Leave-Application.aspx")
        Catch ex As Exception
            LBLMsg.Text = StrInsert & "<br>" & ex.ToString '
        End Try

    End Sub
End Class
