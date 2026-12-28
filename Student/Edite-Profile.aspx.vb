
Partial Class ParentDetails_Edite_Profile
    Inherits System.Web.UI.Page
    Public Sub GetTitleDetails()
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where ParentUser='" & User.Identity.Name & "' and Yrid=" & YrId)

        Lblid.Text = ""
        While Dreader.Read()
            'LstClass.SelectedValue = Dreader("StClass")
            Lblid.Text = Dreader("Stid")
            Lblyrid.Text = YrId
            If IsDBNull(Dreader("AdmissionNo")) = False Then
                TxtadmnNo.Text = Dreader("AdmissionNo")
            End If
            If IsDBNull(Dreader("StName")) = False Then
                TxtName.Text = Dreader("StName")
            End If
            If IsDBNull(Dreader("StDOB")) = False Then
                TXTDATEOFBIRTH.Text = CDate(Dreader("StDOB")).ToString("MM/dd/yyyy")
            End If
            If IsDBNull(Dreader("StDOAd")) = False Then
                txtdateofadm.Text = CDate(Dreader("StDOAd")).ToString("MM/dd/yyyy")
            End If
            If IsDBNull(Dreader("StAddrres")) = False Then
                TxtAddress.Text = Dreader("StAddrres")
            End If
            'If IsDBNull(Dreader("StContact")) = False Then
            '    TxtContactNo.Text = Dreader("StContact")
            'End If
            If IsDBNull(Dreader("FatherName")) = False Then
                Txtfathername.Text = Dreader("FatherName")
            End If
            If IsDBNull(Dreader("FatherDesignation")) = False Then
                TxtFatherDesignation.Text = Dreader("FatherDesignation")
            End If
            If IsDBNull(Dreader("FatherPhone")) = False Then
                TxtFatherPhone.Text = Dreader("FatherPhone")
            End If
            If IsDBNull(Dreader("MotherName")) = False Then
                TxtMotherName.Text = Dreader("MotherName")
            End If
            If IsDBNull(Dreader("MotherDesignation")) = False Then
                TxtmotherDesignation.Text = Dreader("MotherDesignation")
            End If
            If IsDBNull(Dreader("MotherPhone")) = False Then
                TxtMotherPhone.Text = Dreader("MotherPhone")
            End If
            If IsDBNull(Dreader("ContactPerson")) = False Then
                TxtContactPerson.Text = Dreader("ContactPerson")
            End If
            If IsDBNull(Dreader("ContactMob")) = False Then
                TxtContactMobile.Text = Dreader("ContactMob")
            End If
            If IsDBNull(Dreader("ContactEmail")) = False Then
                TxtContactEmail.Text = Dreader("ContactEmail")
            End If
            If IsDBNull(Dreader("BloodGroup")) = False Then
                LstBloodGroup.SelectedValue = Dreader("BloodGroup")
            End If

            If IsDBNull(Dreader("Relegion")) = False Then
                TxtRelegion.Text = Dreader("Relegion")
            End If
            If IsDBNull(Dreader("Nationality")) = False Then
                TxtNationality.Text = Dreader("Nationality")
            End If
            'If IsDBNull(Dreader("MedicalHistory")) = False Then
            '    TxtMedical.Text = Dreader("MedicalHistory")
            'End If
            'If IsDBNull(Dreader("Photo")) = False Then

            '    LblPhotoshow.Text = "<div style='padding:5px; background-color:SILVER; float:left; margin:5px; height:auto; width:auto;font-family: Arial; font-size:small ;'><img src='/main/StudentImages/" & Dreader("PHOTO") & "' border=1  /><br><a href='StudentDetails.aspx?ED=" & Lblid.Text & "&Img=" & Dreader("PHOTO") & "' onclick=return confirm('Are you sure you want to delete this record?')> Delete Photo </a> </div>"
            '    LblPhoto.Text = Dreader("PHOTO")
            'End If
            If IsDBNull(Dreader("Gender")) = False Then
                If Dreader("Gender") = 1 Then
                    RadioButton1.Checked = True
                Else
                    RadioButton2.Checked = True
                End If
            End If
            'If IsDBNull(Dreader("StPassword")) = False Then
            '    TxtStudentPassword.Text = Dreader("StPassword")
            'End If
            'If IsDBNull(Dreader("ParentUser")) = False Then
            '    TxtParentUser.Text = Dreader("ParentUser")
            'End If
            'If IsDBNull(Dreader("ParentPassword")) = False Then
            '    TxtParentPassword.Text = Dreader("ParentPassword")
            'End If
            If IsDBNull(Dreader("FatherDob")) = False Then
                TxtFaterDob.Text = CDate(Dreader("FatherDob")).ToString("MM/dd/yyyy")
            End If
            If IsDBNull(Dreader("Motherdob")) = False Then
                TxtMotherdob.Text = CDate(Dreader("Motherdob")).ToString("MM/dd/yyyy")
            End If
            'MotherRAddress, MotherOfficeAddress, MotherEmail1, MotherEmail2, MotherMob2
            If IsDBNull(Dreader("FatherRAddress")) = False Then
                TxtFatherRadress.Text = Dreader("FatherRAddress")
            End If
            If IsDBNull(Dreader("FatherOfficeAddress")) = False Then
                TxtfatherOaddress.Text = Dreader("FatherOfficeAddress")
            End If
            If IsDBNull(Dreader("FatherEmail1")) = False Then
                TxtFatherEmail1.Text = Dreader("FatherEmail1")
            End If
            If IsDBNull(Dreader("FatherEmail2")) = False Then
                TxtFatherEmail2.Text = Dreader("FatherEmail2")
            End If
            If IsDBNull(Dreader("FatherMob2")) = False Then
                TxtFatherMob2.Text = Dreader("FatherMob2")
            End If
            If IsDBNull(Dreader("MotherRAddress")) = False Then
                TxtMotherRadd.Text = Dreader("MotherRAddress")
            End If
            If IsDBNull(Dreader("MotherOfficeAddress")) = False Then
                TxtMotherOadd.Text = Dreader("MotherOfficeAddress")
            End If
            If IsDBNull(Dreader("MotherEmail1")) = False Then
                TxtMotherEmail1.Text = Dreader("MotherEmail1")
            End If
            If IsDBNull(Dreader("MotherEmail2")) = False Then
                TxtMotherEmail2.Text = Dreader("MotherEmail2")
            End If
            If IsDBNull(Dreader("MotherMob2")) = False Then
                TxtMotherMob2.Text = Dreader("MotherMob2")
            End If
            If IsDBNull(Dreader("FatherProfession")) = False Then
                TxtfatherProfession.Text = Dreader("FatherProfession")
            End If
            If IsDBNull(Dreader("motherProfession")) = False Then
                TxtMotherProfession.Text = Dreader("motherProfession")
            End If

            If IsDBNull(Dreader("Transport")) = False Then
                If Dreader("Transport") = 1 Then
                    rdotrans2.Checked = True
                Else
                    rdotrans1.Checked = True
                End If
            End If
            If IsDBNull(Dreader("Sibling")) = False Then
                If Dreader("Sibling") = 1 Then
                    rdoSibling1.Checked = True
                Else
                    rdoSibling1.Checked = True
                End If
            End If
            If IsDBNull(Dreader("DateOfanniversary")) = False Then
                TxtAnniversary.Text = CDate(Dreader("DateOfanniversary")).ToString("MM/dd/yyyy")
            End If



        End While
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            GetTitleDetails()
        End If
    End Sub

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()

        Dim obj As New clsCommon()
        Dim StrInsert As String = ""
        Dim UserNm As String
        Dim Pws As String
        Dim Aid As Integer
        Dim gender, sib, tran As Integer
        Dim Pnull As String
        Pnull = "NULL"
        If RadioButton1.Checked = True Then
            gender = 1

        Else
            gender = 2
        End If
        If rdoSibling1.Checked = True Then
            sib = 1
        Else
            sib = 2
        End If

        If rdotrans1.Checked = True Then
            tran = 0
        Else
            tran = 1
        End If



        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        LblMsg.Text = ""
        Aid = obj.GetMaxID("StudentDetailsTemp", "tktNo")

        StrInsert = "insert into StudentDetailsTemp(tktNo,Answered,accepted,YrId, StID,  AdmissionNo, StName, StDOB, StDOAd, StAddrres,  FatherName, FatherDesignation, FatherPhone, MotherName, "
        StrInsert = StrInsert + " MotherDesignation, MotherPhone, ContactPerson, ContactMob, ContactEmail,  BloodGroup, Relegion, Nationality,  Gender,FatherDob,Motherdob"
        StrInsert = StrInsert + ",FatherRAddress, FatherOfficeAddress, FatherEmail1, FatherEmail2, FatherMob2, MotherRAddress, MotherOfficeAddress, MotherEmail1, MotherEmail2, MotherMob2,FatherProfession,motherProfession,Transport,Sibling,DateOfanniversary)"
        StrInsert = StrInsert + " Values(" & Aid & ",0,0," & YrId & "," & Lblid.Text & ",'" & obj.ClearUpperQMark(TxtadmnNo.Text) & "','" & obj.ClearUpperQMark(TxtName.Text) & "'," & IIf(TXTDATEOFBIRTH.Text = "", Pnull, "'" & TXTDATEOFBIRTH.Text & "'") & "," & IIf(txtdateofadm.Text = "", Pnull, "'" & txtdateofadm.Text & "'") & ",'" & obj.ClearUpperQMark(TxtAddress.Text) & "','" & obj.ClearUpperQMark(Txtfathername.Text) & "','" & obj.ClearUpperQMark(TxtFatherDesignation.Text) & "','" & obj.ClearUpperQMark(TxtFatherPhone.Text) & "','" & obj.ClearUpperQMark(TxtMotherName.Text)
        StrInsert = StrInsert + "','" & obj.ClearUpperQMark(TxtmotherDesignation.Text) & "','" & obj.ClearUpperQMark(TxtMotherPhone.Text) & "','" & obj.ClearUpperQMark(TxtContactPerson.Text) & "','" & obj.ClearUpperQMark(TxtContactMobile.Text) & "','" & obj.ClearUpperQMark(TxtContactEmail.Text) & "','" & obj.ClearUpperQMark(LstBloodGroup.Text) & "','" & obj.ClearUpperQMark(TxtRelegion.Text) & "','" & obj.ClearUpperQMark(TxtNationality.Text) & "'," & gender & "," & IIf(TxtFaterDob.Text = "", Pnull, "'" & TxtFaterDob.Text & "'") & "," & IIf(TxtMotherdob.Text = "", Pnull, "'" & TxtMotherdob.Text & "'") & ""
        StrInsert = StrInsert + ",'" & obj.ClearUpperQMark(TxtFatherRadress.Text) & "','" & obj.ClearUpperQMark(TxtfatherOaddress.Text) & "','" & obj.ClearUpperQMark(TxtFatherEmail1.Text) & "','" & obj.ClearUpperQMark(TxtFatherEmail2.Text) & "','" & obj.ClearUpperQMark(TxtFatherMob2.Text) & "'"
        StrInsert = StrInsert + ",'" & obj.ClearUpperQMark(TxtMotherRadd.Text) & "','" & obj.ClearUpperQMark(TxtMotherOadd.Text) & "','" & obj.ClearUpperQMark(TxtMotherEmail1.Text) & "','" & obj.ClearUpperQMark(TxtMotherEmail2.Text) & "','" & obj.ClearUpperQMark(TxtMotherMob2.Text) & "','" & obj.ClearUpperQMark(TxtfatherProfession.Text) & "','" & obj.ClearUpperQMark(TxtMotherProfession.Text) & "'," & tran & "," & sib & "," & IIf(TxtAnniversary.Text = "", Pnull, "'" & TxtAnniversary.Text & "'") & ")"
        Try
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing


            Response.Redirect("RequestSubmitted.aspx")

        Catch ex As Exception
            LblMsg.Text = ex.ToString & StrInsert
            obj.CloseConnection()
            obj = Nothing
        End Try

    End Sub
End Class
