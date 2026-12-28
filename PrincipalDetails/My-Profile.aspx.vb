
Partial Class TeacherDetails_My_Profile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then

                GetTeacher_details()
                LBLSendSMS.Text = "<a href='Edit-Profile.aspx' onmouseover=document.but.src='/images/images/EditProfile2.jpg' onmouseout=document.but.src='/images/images/EditProfile1.jpg' > <img src='/images/images/EditProfile1.jpg' border='0' NAME='but'/> </a>"


            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTeacher_details()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from Teachers Where LoginId='" & User.Identity.Name & "'")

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
                If IsDBNull(Dreader("FatherOrHusbandName")) = False Then
                    LBLHFNAME.Text = Dreader("FatherOrHusbandName")
                End If

                If IsDBNull(Dreader("Mobile")) = False Then
                    LBLMob.Text = Dreader("Mobile")
                End If
                If IsDBNull(Dreader("MaritialStatus")) = False Then
                    LblM_UM.Text = Dreader("MaritialStatus")
                End If

                If IsDBNull(Dreader("DoAnniversary")) = False Then
                    LBLDO_A.Text = CDate(Dreader("DoAnniversary")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("Doj")) = False Then
                    LblDOJ.Text = CDate(Dreader("Doj")).ToString("dd-MMM-yyyy")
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
                If IsDBNull(Dreader("FatherORHusbandMob")) = False Then
                    LBLHFmobno.Text = Dreader("FatherORHusbandMob")
                End If

                If IsDBNull(Dreader("PermanentAddress")) = False Then
                    LBLPaddress.Text = Dreader("PermanentAddress")
                End If
                If IsDBNull(Dreader("Dob")) = False Then
                    LBLDob.Text = CDate(Dreader("Dob")).ToString("dd-MMM-yyyy")
                End If

                If IsDBNull(Dreader("FirstName")) = False Then
                    LBLFname.Text = Dreader("FirstName")
                End If
                If IsDBNull(Dreader("LastName")) = False Then
                    LblLastName.Text = Dreader("LastName")
                End If
                If IsDBNull(Dreader("MidName")) = False Then
                    LBLMidName.Text = Dreader("MidName")
                End If
                If IsDBNull(Dreader("Gender")) = False Then
                    LBLGender.Text = Dreader("Gender")
                End If

                If IsDBNull(Dreader("Mobile2")) = False Then
                    LBLmob2.Text = Dreader("Mobile2")
                End If
                If IsDBNull(Dreader("EmergencyMobileNo")) = False Then
                    LBLEmer.Text = Dreader("EmergencyMobileNo")
                End If

                If IsDBNull(Dreader("Email1")) = False Then
                    LBLEmail.Text = Dreader("Email1")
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
