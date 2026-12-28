
Partial Class ParentDetails_StudentDetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            If Request.QueryString("Id") <> "" Then
                If Request.QueryString("PS") = "" Then
                    GetStudent_details(Request.QueryString("Id"), 1)
                Else
                    GetStudent_details(Request.QueryString("Id"), Request.QueryString("PS"))
                End If

                LBLSendSMS.Text = "<a href='Send-Message-Single.aspx?ToId=" & Request.QueryString("Id") & "&tsp=2' onmouseover=document.but.src='/images/images/send_message_icon1.jpg' onmouseout=document.but.src='/images/images/sendmessage.jpg' > <img src='/images/images/sendmessage.jpg' border='0' NAME='but'/> </a>"
            End If
        End If
    End Sub
    Public Sub GetStudent_details(ByVal loginid As String, ByVal PS As Integer)
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        If PS = 1 Then
            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where STLoginId='" & loginid & "' and Yrid=" & YrId)
        ElseIf PS = 2 Then
            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where ParentUser='" & loginid & "' and Yrid=" & YrId)

        End If
        While Dreader.Read()


            If IsDBNull(Dreader("Photo")) = False Then
                Image1.ImageUrl = "/StdImages/" & Dreader("Photo")
            End If

            If IsDBNull(Dreader("StName")) = False Then
                LBLNAme.Text = Dreader("StName")
            End If


           
            If IsDBNull(Dreader("FatherName")) = False Then
                LBLFatherName.Text = Dreader("FatherName")
            End If

            If IsDBNull(Dreader("DDOB")) = False Then
                LBLDOB.Text = Dreader("DDOB")
            End If


        End While
        obj.CloseConnection()
        obj = Nothing
    End Sub
End Class
