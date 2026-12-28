
Partial Class PrincipalDetails_IT_Executive
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            If Request.QueryString("Id") <> "" Then
                GetTeacher_details(Request.QueryString("Id"))
                LBLSendSMS.Text = "<a href='SendMessageSingle.aspx?ToId=" & Request.QueryString("Id") & "&tsp=3' onmouseover=document.but.src='/images/images/send_message_icon1.jpg' onmouseout=document.but.src='/images/images/sendmessage.jpg' > <img src='/images/images/sendmessage.jpg' border='0' NAME='but'/> </a>"
            End If
        End If
    End Sub
    Public Sub GetTeacher_details(ByVal loginid As String)
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()

        Dreader = obj.FatchDataFromTable("Select * from Facilitator Where LoginId='" & loginid & "'")

        While Dreader.Read()
            '<a href='SendMessageSingle.aspx?ToId=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "&tsp=1'

            If IsDBNull(Dreader("Photo")) = False Then
                Image1.ImageUrl = "/StdImages/" & Dreader("Photo")
            End If

            If IsDBNull(Dreader("Name")) = False Then
                LBLNAme.Text = Dreader("Name")
            End If

            If IsDBNull(Dreader("Address")) = False Then
                LBLAddress.Text = Dreader("Address")
            End If
            'If IsDBNull(Dreader("FatherOrHusbandName")) = False Then
            '    LBLHFNAME.Text = Dreader("FatherOrHusbandName")
            'End If

            'If IsDBNull(Dreader("Mobile")) = False Then
            '    LBLMob.Text = Dreader("Mobile")
            'End If
            'If IsDBNull(Dreader("MaritialStatus")) = False Then
            '    LblM_UM.Text = Dreader("MaritialStatus")
            'End If

            'If IsDBNull(Dreader("DoAnniversary")) = False Then
            '    LBLDO_A.Text = CDate(Dreader("DoAnniversary")).ToString("dd-MMM-yyyy")
            'End If
            'If IsDBNull(Dreader("Doj")) = False Then
            '    LblDOJ.Text = CDate(Dreader("Doj")).ToString("dd-MMM-yyyy")
            'End If
            If IsDBNull(Dreader("Mobile2")) = False Then
                LBLmob2.Text = Dreader("Mobile2")
            End If
            If IsDBNull(Dreader("HomePhone")) = False Then
                LBLHomePhone.Text = Dreader("HomePhone")
            End If
            If IsDBNull(Dreader("Email2")) = False Then
                LBLemail2.Text = Dreader("Email2")
            End If
            'If IsDBNull(Dreader("FatherORHusbandMob")) = False Then
            '    LBLHFmobno.Text = Dreader("FatherORHusbandMob")
            'End If
        End While
        obj.CloseConnection()
        obj = Nothing
    End Sub
End Class
