
Partial Class Student_MasterPage
    Inherits System.Web.UI.MasterPage
   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            Dim obj As New clsCommon()
            GetStudent_details()
            Dim YrId, Classid As Integer
            YrId = obj.GetActiveAcadmicYear
            Classid = obj.GetStudentField_ofStudent_FromParent("StClass", Page.User.Identity.Name, YrId)
            obj.GetThoughtRandom(Lblthought)
            ' LBLAlerts.Text = "<table cellspacing='3'><tr>" & obj.GetMsg_alert(User.Identity.Name)
            ' LBLAlerts.Text += "<tr>" & obj.GetCicular(YrId, 2) & "</tr> "
            ' LBLAlerts.Text += "<tr>" & obj.GetAssignment(Classid) & "</tr> </table>"
            LBLActivity.Text = obj.GetUpcomingActivitiesStudents(YrId, Classid)
            LBLQuestion.Text = obj.GetLatestQuestion
            ''GetAllTeachers()
        End If

      
    End Sub
    Public Sub GetStudent_details()
        Try
            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where ParentUser='" & Page.User.Identity.Name & "' and Yrid=" & YrId)
            While Dreader.Read()
                If IsDBNull(Dreader("Photo")) = False Then
                    imgphoto.ImageUrl = "/StdImages/" & Dreader("Photo")

                End If

                If IsDBNull(Dreader("ContactPerson")) = False Then
                    lblstudentName.Text = "Panel for : " & Dreader("ContactPerson") & " <br> Parent of " & Dreader("stname")
                End If
                LblLink.Text = " <a href='MyProfile.aspx?Id=" & Page.User.Identity.Name & "&PS=2' class='glyphicon glyphicon-user'>Profile </a>"
                ' PLnkView.Text = " <a href='MyProfile.aspx?Id=" & Page.User.Identity.Name & "&PS=2'  class='button' > View Profile  </a>"

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class

