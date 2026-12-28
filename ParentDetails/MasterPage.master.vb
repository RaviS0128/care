
Partial Class Student_MasterPage
    Inherits System.Web.UI.MasterPage
   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                Dim obj As New clsCommon()
                GetStudent_details()
                Dim YrId, Classid As Integer
                YrId = obj.GetActiveAcadmicYear
                Classid = obj.GetStudentField_ofStudent_FromParent("StClass", Page.User.Identity.Name, YrId)
                ' obj.GetThoughtRandom(Lblthought)

                ' lblactivity.Text = obj.GetUpcomingActivitiesStudents(YrId, Classid)
                'lblquestion.Text = obj.GetLatestQuestion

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
            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where ParentUser='" & Page.User.Identity.Name & "' and Yrid=" & YrId)
            While Dreader.Read()
                If IsDBNull(Dreader("Photo")) = False Then
                    imgphoto.ImageUrl = "/StdImages/" & Dreader("Photo")
                    imgsmal.ImageUrl = "/StdImages/" & Dreader("Photo")

                End If
                If IsDBNull(Dreader("ContactPerson")) = False Then
                    lblstudentName.Text = " " & Dreader("ContactPerson") & "  Parent of " & Dreader("stname")
                    lblsmallname.Text = " " & Dreader("ContactPerson") & "  Parent of " & Dreader("stname")
                End If
                lbluserprofile.Text = " <a href='Profile.aspx?Id=" & Page.User.Identity.Name & "&PS=2' class='glyphicon glyphicon-user'>My Profile </a>"
                lblprofile.Text = " <a href='Profile.aspx?Id=" & Page.User.Identity.Name & "&PS=2'>My Profile </a>"

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class

