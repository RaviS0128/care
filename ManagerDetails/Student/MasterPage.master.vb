
Partial Class Student_MasterPage
    Inherits System.Web.UI.MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                GetStudent_details()
                Dim YrId, Classid As Integer
                YrId = obj.GetActiveAcadmicYear
                Classid = obj.GetStudentField_ofStudent("StClass", Page.User.Identity.Name, YrId)
                obj.GetThoughtRandom(Lblthought)
                LBLAlerts.Text += "<table cellspacing='3' border=0><tr>" & obj.GetMsg_alert(Page.User.Identity.Name)
                LBLAlerts.Text += "<tr>" & obj.GetCicular(YrId, 1) & "</tr>"
                LBLActivity.Text = obj.GetUpcomingActivitiesStudents(YrId, Classid)
                LBLQuestion.Text = obj.GetLatestQuestion

            End If
        Catch ex As Exception

        End Try
    End Sub
   
    Public Sub GetStudent_details()
        Try
            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where STLoginId='" & Page.User.Identity.Name & "' and Yrid=" & YrId)
            While Dreader.Read()
                If IsDBNull(Dreader("Photo")) = False Then
                    imgphoto.ImageUrl = "/StdImages/" & Dreader("Photo")

                End If

                If IsDBNull(Dreader("StName")) = False Then
                    lblstudentName.Text = Dreader("StName")
                End If

                LblLink.Text = " <a href='My-Profile.aspx?Id=" & Page.User.Identity.Name & "'class='glyphicon glyphicon-user'> My Profile </a>"
            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class

