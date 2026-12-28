
Partial Class PrincipalDetails_StudentsDetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                If Request.QueryString("LoginId") <> "" Then
                    GetStudent_details(Request.QueryString("LoginId"), 1)
                    LBLSendSMS.Text = "<a href='SendMessageSingle.aspx?ToId=" & Request.QueryString("LoginId") & "&tsp=2' onmouseover=document.but.src='/images/images/send_message_icon1.jpg' onmouseout=document.but.src='/images/images/sendmessage.jpg' > <img src='/images/images/sendmessage.jpg' border='0' NAME='but'/> </a>"
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetStudent_details(ByVal loginid As String, ByVal PS As Integer)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where STLoginId='" & Request.QueryString("LoginId") & "' and Yrid=" & YrId)
            While Dreader.Read()
                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StudentImages/" & Dreader("Photo")
                End If
                If IsDBNull(Dreader("StName")) = False Then
                    LBLNAme.Text = Dreader("StName")
                End If
                If IsDBNull(Dreader("StAddrres")) = False Then
                    LBLAddress.Text = Dreader("StAddrres")
                End If
                If IsDBNull(Dreader("FatherName")) = False Then
                    LBLFatherName.Text = Dreader("FatherName")
                End If

                If IsDBNull(Dreader("ContactMob")) = False Then
                    LBLMob.Text = Dreader("ContactMob")
                End If
                If IsDBNull(Dreader("StDOAd1")) = False Then
                    LBLDOA.Text = Dreader("StDOAd1")
                End If
                If IsDBNull(Dreader("DDOB")) = False Then
                    LBLDOB.Text = Dreader("DDOB")
                End If

                If IsDBNull(Dreader("Relegion")) = False Then
                    LBLRlegion.Text = Dreader("Relegion")
                End If
                If IsDBNull(Dreader("FatherName")) = False Then
                    LBLFatherName.Text = Dreader("FatherName")
                End If
                If IsDBNull(Dreader("FatherPhone")) = False Then
                    LBLFatherMobile.Text = Dreader("FatherPhone")
                End If
                If IsDBNull(Dreader("FatherEmail1")) = False Then
                    LBLFatherEmail.Text = Dreader("FatherEmail1")
                End If
                If IsDBNull(Dreader("MotherName")) = False Then
                    LblMotherName.Text = Dreader("MotherName")
                End If
                If IsDBNull(Dreader("MotherPhone")) = False Then
                    LblmotherMobile.Text = Dreader("MotherPhone")
                End If
                If IsDBNull(Dreader("MotherEmail1")) = False Then
                    LBLMotherEmail.Text = Dreader("MotherEmail1")
                End If
                If IsDBNull(Dreader("AdmissionNo")) = False Then
                    LBLAdmissionNo.Text = Dreader("AdmissionNo")
                End If
                '
                If IsDBNull(Dreader("Gender")) = False Then
                    If Dreader("Gender") = 1 Then
                        LblGender.Text = "Male"
                    ElseIf Dreader("Gender") = 2 Then
                        LblGender.Text = "Female"
                    End If
                End If

                If IsDBNull(Dreader("BloodGroup")) = False Then
                    LblBloodGroup.Text = Dreader("BloodGroup")
                End If

                If IsDBNull(Dreader("Relegion")) = False Then
                    LBLRlegion.Text = Dreader("Relegion")
                End If
                If IsDBNull(Dreader("Nationality")) = False Then
                    LblNtionality.Text = Dreader("Nationality")
                End If
                If IsDBNull(Dreader("Transport")) = False Then
                    If Dreader("Transport") = 1 Then
                        LblTransport.Text = "School"
                    Else
                        LblTransport.Text = "Self"
                    End If
                End If
                If IsDBNull(Dreader("FatherProfession")) = False Then
                    LblFatherProfession.Text = Dreader("FatherProfession")
                End If
                If IsDBNull(Dreader("FatherDesignation")) = False Then
                    LblFdesig.Text = Dreader("FatherDesignation")
                End If

                If IsDBNull(Dreader("FatherDob")) = False Then
                    LblFdob.Text = CDate(Dreader("FatherDob")).ToString("dd-MMM-yyyy")
                End If

                If IsDBNull(Dreader("FatherRAddress")) = False Then
                    LblFrAddress.Text = Dreader("FatherRAddress")
                End If
                If IsDBNull(Dreader("FatherOfficeAddress")) = False Then
                    LblFOAddress.Text = Dreader("FatherOfficeAddress")
                End If
                If IsDBNull(Dreader("FatherEmail2")) = False Then
                    LblFEmail2.Text = Dreader("FatherEmail2")
                End If
                If IsDBNull(Dreader("FatherMob2")) = False Then
                    LblFMobile2.Text = Dreader("FatherMob2")
                End If
                If IsDBNull(Dreader("MotherDesignation")) = False Then
                    LblMdesig.Text = Dreader("MotherDesignation")
                End If
                If IsDBNull(Dreader("Motherdob")) = False Then
                    LblMDob.Text = CDate(Dreader("Motherdob")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("MotherRAddress")) = False Then
                    LblMRAddress.Text = Dreader("MotherRAddress")
                End If
                If IsDBNull(Dreader("MotherOfficeAddress")) = False Then
                    LblMOAddress.Text = Dreader("MotherOfficeAddress")
                End If
                If IsDBNull(Dreader("MotherEmail2")) = False Then
                    LblMEmail2.Text = Dreader("MotherEmail2")
                End If
                If IsDBNull(Dreader("MotherMob2")) = False Then
                    LblMmobile2.Text = Dreader("MotherMob2")
                End If
                If IsDBNull(Dreader("DateOfanniversary")) = False Then
                    LblPADate.Text = Dreader("DateOfanniversary")
                End If
                If IsDBNull(Dreader("ContactPerson")) = False Then
                    LblContactPerson.Text = Dreader("ContactPerson")
                End If
                If IsDBNull(Dreader("ContactEmail")) = False Then
                    LblConEmail.Text = Dreader("ContactEmail")
                End If
            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
