Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls
Imports System.Net.Mail
Imports System.IO
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System
Imports System.Web
Imports System.Configuration
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls.WebParts
Partial Class TeacherDetails_Edit_Profile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            ' Dim userName As String
            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                obj.GetDataInDropDown(LstRelegion, "Select * from ReligionMst  ", "Religion", "ReligionCd")
                GetTitleDetails()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetTitleDetails()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from Teachers Where LoginID='" & User.Identity.Name & "'")
            Lblid.Text = ""
            While Dreader.Read()


                If IsDBNull(Dreader("SId")) = False Then
                    Lblid.Text = Dreader("SId")
                End If
                If IsDBNull(Dreader("Name")) = False Then
                    TXTName.Text = Dreader("Name")
                End If
                If IsDBNull(Dreader("Address")) = False Then
                    TXTAddress.Text = Dreader("Address")
                End If
                If IsDBNull(Dreader("Mobile")) = False Then
                    TXTMobile.Text = Dreader("Mobile")
                End If
                If IsDBNull(Dreader("Photo")) = False Then
                    LblPhotoshow.Text = "<div style='padding:5px; background-color:SILVER; float:left; margin:5px; height:auto; width:auto;font-family: Arial; font-size:small ;'><img src='/StudentImages/" & Dreader("Photo") & "' border=1  /> </div>"

                    LblPhoto.Text = Dreader("Photo")
                End If
                'aaa
                If IsDBNull(Dreader("Dob")) = False Then
                    txtdateofadm.Text = CDate(Dreader("Dob")).ToString("dd-MMM-yyyy")
                End If



                If IsDBNull(Dreader("FirstName")) = False Then
                    TXTFirstName.Text = Dreader("FirstName")
                End If
                If IsDBNull(Dreader("MidName")) = False Then
                    TXTMidName.Text = Dreader("MidName")
                End If
                If IsDBNull(Dreader("LastName")) = False Then
                    TXTLastName.Text = Dreader("LastName")
                End If

                If IsDBNull(Dreader("Gender")) = False Then
                    If UCase(Dreader("Gender")) = UCase("Male") Then
                        RdoMale.Checked = True

                    Else
                        RdoFemale.Checked = True
                    End If
                End If
                If IsDBNull(Dreader("MaritialStatus")) = False Then
                    If UCase(Dreader("MaritialStatus")) = UCase("Married") Then
                        RdoMarried.Checked = True
                    Else
                        RdoUnmarried.Checked = True
                    End If
                End If
                If IsDBNull(Dreader("DoAnniversary")) = False Then
                    TxtdateOfAniversary.Text = CDate(Dreader("DoAnniversary")).ToString("dd-MMM-yyyy")
                End If

                If IsDBNull(Dreader("Doj")) = False Then
                    TxtDateOfJoin.Text = CDate(Dreader("Doj")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("Mobile2")) = False Then
                    TxtMobile2.Text = Dreader("Mobile2")
                End If
                If IsDBNull(Dreader("HOmePhone")) = False Then
                    TxtHomePhone.Text = Dreader("HomePhone")
                End If
                If IsDBNull(Dreader("Email1")) = False Then
                    TxtEmail1.Text = Dreader("Email1")
                End If
                If IsDBNull(Dreader("Email1")) = False Then
                    TxtEmail1.Text = Dreader("Email1")
                End If
                If IsDBNull(Dreader("Email2")) = False Then
                    TxtEmail2.Text = Dreader("Email2")
                End If

                If IsDBNull(Dreader("PermanentAddress")) = False Then
                    TxtPaddress.Text = Dreader("PermanentAddress")
                End If
                If IsDBNull(Dreader("FatherORHusbandMob")) = False Then
                    TxtFHMob.Text = Dreader("FatherORHusbandMob")
                End If
                If IsDBNull(Dreader("EmergencyMobileNo")) = False Then
                    TxtEmergencyMob.Text = Dreader("EmergencyMobileNo")
                End If
                If IsDBNull(Dreader("FatherOrHusbandName")) = False Then
                    TxtFHName.Text = Dreader("FatherOrHusbandName")
                End If
                If IsDBNull(Dreader("Religion")) = False Then
                    LstRelegion.SelectedValue = Dreader("Religion")
                End If




            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try

            SaveToTable(LblPhoto.Text)

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal filename As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, gender, Marital As String
            Dim Aid, Active As Integer
            Dim Pnull As String
            Pnull = "NULL"
            If RdoFemale.Checked = True Then
                gender = "Female"
            ElseIf RdoMale.Checked = True Then
                gender = "Male"
            End If


            If RdoMarried.Checked = True Then
                Marital = "Married"
            ElseIf RdoUnmarried.Checked = True Then
                Marital = "Unmarried"
            End If
            StrInsert = "update Teachers set Name='" & obj.ClearUpperQMark(TXTName.Text) & "',Address='" & obj.ClearUpperQMark(TXTAddress.Text) & "',Mobile='" & obj.ClearUpperQMark(TXTMobile.Text) & "',Photo='" & filename & "',Dob=" & IIf(txtdateofadm.Text = "", Pnull, "'" & txtdateofadm.Text & "'") & ",Active=" & Active & ""
            StrInsert = StrInsert + ",FirstName='" & obj.ClearUpperQMark(TXTFirstName.Text) & "', MidName='" & obj.ClearUpperQMark(TXTMidName.Text) & "', LastName='" & obj.ClearUpperQMark(TXTLastName.Text) & "', Gender='" & obj.ClearUpperQMark(gender) & "', MaritialStatus='" & obj.ClearUpperQMark(Marital) & "', DoAnniversary=" & IIf(TxtdateOfAniversary.Text = "", Pnull, "'" & TxtdateOfAniversary.Text & "'") & "," & _
            " Doj=" & IIf(TxtDateOfJoin.Text = "", Pnull, "'" & TxtDateOfJoin.Text & "'") & ", Mobile2='" & obj.ClearUpperQMark(TxtMobile2.Text) & "', HomePhone='" & obj.ClearUpperQMark(TxtHomePhone.Text) & "', Email1='" & obj.ClearUpperQMark(TxtEmail1.Text) & "', Email2='" & obj.ClearUpperQMark(TxtEmail2.Text) & "',PermanentAddress='" & obj.ClearUpperQMark(TxtPaddress.Text) & "', FatherORHusbandMob='" & obj.ClearUpperQMark(TxtFHMob.Text) & "', EmergencyMobileNo='" & obj.ClearUpperQMark(TxtEmergencyMob.Text) & "', FatherOrHusbandName='" & obj.ClearUpperQMark(TxtFHName.Text) & "', Religion=" & LstRelegion.SelectedValue & ""
            StrInsert = StrInsert + " Where SId=" & Val(Lblid.Text)

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                Response.Redirect("My-Profile.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub

End Class
