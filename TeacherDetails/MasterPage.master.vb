
Partial Class Student_MasterPage
    Inherits System.Web.UI.MasterPage
   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                Dim obj As New clsCommon()
                Dim YrId, TeacherId As Integer
                YrId = obj.GetActiveAcadmicYear
                TeacherId = obj.GetTeachersField("SId", Page.User.Identity.Name)
                GetTeacher_details()
                lblmsgdata.Text += "<tr>" & obj.GetMsg_alert(Page.User.Identity.Name) & "</tr>"
                lblCarculer.Text += "<tr>" & obj.GetCicular(YrId, 2) & "</tr> </table>"
               

            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetTeacher_details()
        Try

       
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from Teachers Where LoginId='" & Page.User.Identity.Name & "'")
            While Dreader.Read()
               
                If IsDBNull(Dreader("Photo")) = False Then
                    imgphoto.ImageUrl = "/StdImages/" & Dreader("Photo")
                    imgsmal.ImageUrl = "/StdImages/" & Dreader("Photo")

                End If

                If IsDBNull(Dreader("Name")) = False Then
                    lblstudentName.Text = Dreader("Name")
                    lblsmallname.Text = Dreader("Name")
                End If
                lblprofile2.Text = " <a href='My-Profile.aspx?Id=" & Page.User.Identity.Name & "'class='fa fa-user'>Profile </a>"
                lblprofile.Text = " <a href='My-Profile.aspx?Id=" & Page.User.Identity.Name & "'class='glyphicon glyphicon-user'>Profile </a>"

            End While
        obj.CloseConnection()
            obj = Nothing
        Catch ex As Exception

        End Try
    End Sub

End Class

