
Partial Class TeacherDetails_IT_Executive_Details
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                If Request.QueryString("Id") <> "" Then
                    GetTeacher_details(Request.QueryString("Id"))
                    LBLSendSMS.Text = "<a href='Send-Message-Single.aspx?ToId=" & Request.QueryString("Id") & "&tsp=3' onmouseover=document.but.src='/images/images/send_message_icon1.jpg' onmouseout=document.but.src='/images/images/send_message_icon.jpg' > <img src='/images/images/send_message_icon.jpg' border='0' NAME='but'/> </a>"
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTeacher_details(ByVal loginid As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from Facilitator Where LoginId='" & loginid & "'")

            While Dreader.Read()


                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StdImages/" & Dreader("Photo")
                End If

                If IsDBNull(Dreader("Name")) = False Then
                    LBLNAme.Text = Dreader("Name")
                End If

                If IsDBNull(Dreader("Address")) = False Then
                    LBLAddress.Text = Dreader("Address")
                End If

                If IsDBNull(Dreader("Mobile2")) = False Then
                    LBLmob2.Text = Dreader("Mobile2")
                End If
                If IsDBNull(Dreader("HomePhone")) = False Then
                    LBLHomePhone.Text = Dreader("HomePhone")
                End If
                If IsDBNull(Dreader("Email2")) = False Then
                    LBLemail2.Text = Dreader("Email2")
                End If

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
