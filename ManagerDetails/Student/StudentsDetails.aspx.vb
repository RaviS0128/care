
Partial Class Student_StudentsDetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            If Request.QueryString("Id") <> "" Then
                GetTeacher_details(Request.QueryString("Id"))


                LBLSendSMS.Text = "<a href='Send-Message-Single.aspx?ToId=" & Request.QueryString("Id") & "&tsp=2' onmouseover=document.but.src='/images/images/send_message_icon1.jpg' onmouseout=document.but.src='/images/images/send_message_icon.jpg' > <img src='/images/images/send_message_icon.jpg' border='0' NAME='but'/> </a>"
            End If
        End If
    End Sub
    Public Sub GetTeacher_details(ByVal loginid As String)
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where STLoginId='" & loginid & "' and Yrid=" & YrId)

        While Dreader.Read()
            '<a href='SendMessageSingle.aspx?ToId=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "&tsp=1'

            If IsDBNull(Dreader("Photo")) = False Then
                Image1.ImageUrl = "/StdImages/" & Dreader("Photo")
            End If

            If IsDBNull(Dreader("StName")) = False Then
                LBLNAme.Text = Dreader("StName")

            End If

            If IsDBNull(Dreader("DDOB")) = False Then
                LBLDOB.Text = Dreader("DDOB")
            End If

            If IsDBNull(Dreader("FatherName")) = False Then
                LBLFatherName.Text = Dreader("FatherName")
            End If
            


        End While
        obj.CloseConnection()
        obj = Nothing
    End Sub
End Class
