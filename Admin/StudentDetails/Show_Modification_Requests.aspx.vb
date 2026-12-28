
Partial Class Admin_StudentDetails_Show_Modification_Requests
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            If Request.QueryString("Id") <> "" Then
                GetStudent_details1(Request.QueryString("Id"))
                GetStudent_details2(Request.QueryString("Tkt"))
                CompareAll()
            End If
        End If
    End Sub
    Public Sub GetStudent_details1(ByVal stid As String)
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where STId='" & stid & "' and Yrid=" & YrId)

        While Dreader.Read()
            '<a href='SendMessageSingle.aspx?ToId=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "&tsp=1'

            If IsDBNull(Dreader("Photo")) = False Then
                Image1.ImageUrl = "/StudentImages/" & Dreader("Photo")
            End If

            If IsDBNull(Dreader("StName")) = False Then
                LBLNAme.Text = Dreader("StName")
                LBLStname.Text = Dreader("StName")
            End If
            If IsDBNull(Dreader("StId")) = False Then
                LBLStId.Text = Dreader("StId")

            End If
            If IsDBNull(Dreader("motherProfession")) = False Then
                LblMotherProfession.Text = Dreader("motherProfession")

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
            If IsDBNull(Dreader("StDOAd")) = False Then
                LBLDOA.Text = CDate(Dreader("StDOAd")).ToString("dd-MMM-yyyy")
            End If
            If IsDBNull(Dreader("stDOB")) = False Then
                LBLDOB.Text = CDate(Dreader("stDOB")).ToString("dd-MMM-yyyy")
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
                    LblTransport.Text = "Self"
                Else
                    LblTransport.Text = "School"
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
                LblPADate.Text = CDate(Dreader("DateOfanniversary")).ToString("dd-MMM-yyyy")
            End If
            If IsDBNull(Dreader("ContactPerson")) = False Then
                LblContactPerson.Text = Dreader("ContactPerson")
            End If
            If IsDBNull(Dreader("ContactEmail")) = False Then
                LblConEmail.Text = Dreader("ContactEmail")
            End If
            If IsDBNull(Dreader("ParentUser")) = False Then
                LBLParentLogin.Text = Dreader("ParentUser")
            End If
        End While
        obj.CloseConnection()
        obj = Nothing
    End Sub



    Public Sub GetStudent_details2(ByVal Tkt As String)
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        Dreader = obj.FatchDataFromTable("Select * from StudentDetailsTemp where Tktno=" & Tkt)

        While Dreader.Read()
            If IsDBNull(Dreader("StName")) = False Then
                LBLStname0.Text = Dreader("StName")
            End If


            If IsDBNull(Dreader("StAddrres")) = False Then
                LBLAddress0.Text = Dreader("StAddrres")
            End If
            If IsDBNull(Dreader("FatherName")) = False Then
                LBLFatherName0.Text = Dreader("FatherName")
            End If

            If IsDBNull(Dreader("ContactMob")) = False Then
                LBLMob0.Text = Dreader("ContactMob")
            End If
            If IsDBNull(Dreader("StDOAd")) = False Then
                LBLDOA0.Text = CDate(Dreader("StDOAd")).ToString("dd-MMM-yyyy")
            End If
            If IsDBNull(Dreader("stDOB")) = False Then
                LBLDOB0.Text = CDate(Dreader("stDOB")).ToString("dd-MMM-yyyy")
            End If

            If IsDBNull(Dreader("Relegion")) = False Then
                LBLRlegion0.Text = Dreader("Relegion")
            End If
            If IsDBNull(Dreader("FatherName")) = False Then
                LBLFatherName0.Text = Dreader("FatherName")
            End If
            If IsDBNull(Dreader("FatherPhone")) = False Then
                LBLFatherMobile0.Text = Dreader("FatherPhone")
            End If
            If IsDBNull(Dreader("FatherEmail1")) = False Then
                LBLFatherEmail0.Text = Dreader("FatherEmail1")
            End If
            If IsDBNull(Dreader("MotherName")) = False Then
                LblMotherName0.Text = Dreader("MotherName")
            End If
            If IsDBNull(Dreader("MotherPhone")) = False Then
                LblmotherMobile0.Text = Dreader("MotherPhone")
            End If
            If IsDBNull(Dreader("MotherEmail1")) = False Then
                LBLMotherEmail0.Text = Dreader("MotherEmail1")
            End If
            If IsDBNull(Dreader("AdmissionNo")) = False Then
                LBLAdmissionNo0.Text = Dreader("AdmissionNo")
            End If
            '
            If IsDBNull(Dreader("Gender")) = False Then
                If Dreader("Gender") = 1 Then
                    LblGender0.Text = "Male"
                ElseIf Dreader("Gender") = 2 Then
                    LblGender0.Text = "Female"
                End If
            End If

            If IsDBNull(Dreader("BloodGroup")) = False Then
                LblBloodGroup0.Text = Dreader("BloodGroup")
            End If

            If IsDBNull(Dreader("Relegion")) = False Then
                LBLRlegion0.Text = Dreader("Relegion")
            End If
            If IsDBNull(Dreader("Nationality")) = False Then
                LblNtionality0.Text = Dreader("Nationality")
            End If
            If IsDBNull(Dreader("Transport")) = False Then
                If Dreader("Transport") = 1 Then
                    LblTransport0.Text = "Self"
                Else
                    LblTransport0.Text = "School"
                End If
            End If
            If IsDBNull(Dreader("FatherProfession")) = False Then
                LblFatherProfession0.Text = Dreader("FatherProfession")
            End If
            If IsDBNull(Dreader("FatherDesignation")) = False Then
                LblFdesig0.Text = Dreader("FatherDesignation")
            End If

            If IsDBNull(Dreader("FatherDob")) = False Then
                LblFdob0.Text = CDate(Dreader("FatherDob")).ToString("dd-MMM-yyyy")
            End If

            If IsDBNull(Dreader("FatherRAddress")) = False Then
                LblFrAddress0.Text = Dreader("FatherRAddress")
            End If
            If IsDBNull(Dreader("FatherOfficeAddress")) = False Then
                LblFOAddress0.Text = Dreader("FatherOfficeAddress")
            End If
            If IsDBNull(Dreader("FatherEmail2")) = False Then
                LblFEmail3.Text = Dreader("FatherEmail2")
            End If
            If IsDBNull(Dreader("FatherMob2")) = False Then
                LblFMobile3.Text = Dreader("FatherMob2")
            End If
            If IsDBNull(Dreader("motherProfession")) = False Then
                LblMotherProfession0.Text = Dreader("motherProfession")

            End If
            If IsDBNull(Dreader("MotherDesignation")) = False Then
                LblMdesig0.Text = Dreader("MotherDesignation")
            End If
            If IsDBNull(Dreader("Motherdob")) = False Then
                LblMDob0.Text = CDate(Dreader("Motherdob")).ToString("dd-MMM-yyyy")
            End If
            If IsDBNull(Dreader("MotherRAddress")) = False Then
                LblMRAddress0.Text = Dreader("MotherRAddress")
            End If
            If IsDBNull(Dreader("MotherOfficeAddress")) = False Then
                LblMOAddress0.Text = Dreader("MotherOfficeAddress")
            End If
            If IsDBNull(Dreader("MotherEmail2")) = False Then
                LblMEmail3.Text = Dreader("MotherEmail2")
            End If
            If IsDBNull(Dreader("MotherMob2")) = False Then
                LblMmobile3.Text = Dreader("MotherMob2")
            End If
            If IsDBNull(Dreader("DateOfanniversary")) = False Then
                LblPADate0.Text = CDate(Dreader("DateOfanniversary")).ToString("dd-MMM-yyyy")
            End If
            If IsDBNull(Dreader("ContactPerson")) = False Then
                LblContactPerson0.Text = Dreader("ContactPerson")
            End If
            If IsDBNull(Dreader("ContactEmail")) = False Then
                LblConEmail0.Text = Dreader("ContactEmail")
            End If
            If Dreader("Answered") = 1 Then
                Button1.Enabled = False
                Button2.Enabled = False
                LBLInformation.Text = "Request is Answered "
            Else
                Button1.Enabled = True
                Button2.Enabled = True
                LBLInformation.Text = "Request is Not Answered "
            End If
            If Dreader("accepted") = 1 Then
                LBLInformation.Text += "<br>Request is Accepted "
            Else
                LBLInformation.Text += "<br>Request is Not Accepted "
            End If

        End While
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub CompareAll()
        If LBLStname.Text <> LBLStname0.Text Then
            LBLStname.BackColor = Drawing.Color.Yellow
            LBLStname0.BackColor = Drawing.Color.Yellow
        End If

        If LBLAddress.Text <> LBLAddress0.Text Then
            LBLAddress.BackColor = Drawing.Color.Yellow
            LBLAddress0.BackColor = Drawing.Color.Yellow
        End If
        If LBLFatherName0.Text <> LBLFatherName.Text Then
            LBLFatherName.BackColor = Drawing.Color.Yellow
            LBLFatherName0.BackColor = Drawing.Color.Yellow
        End If
        If LBLMob0.Text <> LBLMob.Text Then
            LBLMob.BackColor = Drawing.Color.Yellow
            LBLMob0.BackColor = Drawing.Color.Yellow
        End If
        If LBLDOA0.Text <> LBLDOA.Text Then
            LBLDOA0.BackColor = Drawing.Color.Yellow
            LBLDOA.BackColor = Drawing.Color.Yellow
        End If
        If LBLDOB0.Text <> LBLDOB.Text Then
            LBLDOB.BackColor = Drawing.Color.Yellow
            LBLDOB0.BackColor = Drawing.Color.Yellow
        End If
        If LBLRlegion0.Text <> LBLRlegion.Text Then
            LBLRlegion0.BackColor = Drawing.Color.Yellow
            LBLRlegion.BackColor = Drawing.Color.Yellow
        End If



        If LblMOAddress.Text <> LblMOAddress0.Text Then
            LblMOAddress.BackColor = Drawing.Color.Yellow
            LblMOAddress0.BackColor = Drawing.Color.Yellow
        End If
        If LBLFatherName0.Text <> LBLFatherName.Text Then
            LBLFatherName.BackColor = Drawing.Color.Yellow
            LBLFatherName0.BackColor = Drawing.Color.Yellow
        End If
        If LBLFatherMobile0.Text <> LBLFatherMobile.Text Then
            LBLFatherMobile.BackColor = Drawing.Color.Yellow
            LBLFatherMobile0.BackColor = Drawing.Color.Yellow
        End If
        If LBLFatherEmail0.Text <> LBLFatherEmail.Text Then
            LBLFatherEmail.BackColor = Drawing.Color.Yellow
            LBLFatherEmail0.BackColor = Drawing.Color.Yellow
        End If
        If LblMotherName0.Text <> LblMotherName.Text Then
            LblMotherName.BackColor = Drawing.Color.Yellow
            LblMotherName0.BackColor = Drawing.Color.Yellow
        End If
        If LblmotherMobile0.Text <> LblmotherMobile.Text Then
            LblmotherMobile.BackColor = Drawing.Color.Yellow
            LblmotherMobile0.BackColor = Drawing.Color.Yellow
        End If
        If LblMotherProfession.Text <> LblMotherProfession0.Text Then
            LblMotherProfession.BackColor = Drawing.Color.Yellow
            LblMotherProfession0.BackColor = Drawing.Color.Yellow
        End If
        If LBLMotherEmail0.Text <> LBLMotherEmail.Text Then
            LBLMotherEmail.BackColor = Drawing.Color.Yellow
            LBLMotherEmail0.BackColor = Drawing.Color.Yellow
        End If
        If LBLAdmissionNo0.Text <> LBLAdmissionNo.Text Then
            LBLAdmissionNo0.BackColor = Drawing.Color.Yellow
            LBLAdmissionNo.BackColor = Drawing.Color.Yellow
        End If
        If LblGender0.Text <> LblGender.Text Then
            LblGender0.BackColor = Drawing.Color.Yellow
            LblGender.BackColor = Drawing.Color.Yellow
        End If
        If LblBloodGroup0.Text <> LblBloodGroup.Text Then
            LblBloodGroup.BackColor = Drawing.Color.Yellow
            LblBloodGroup0.BackColor = Drawing.Color.Yellow
        End If
        If LBLRlegion0.Text <> LBLRlegion.Text Then
            LBLRlegion.BackColor = Drawing.Color.Yellow
            LBLRlegion0.BackColor = Drawing.Color.Yellow
        End If
        If LblNtionality0.Text <> LblNtionality.Text Then
            LblNtionality.BackColor = Drawing.Color.Yellow
            LblNtionality0.BackColor = Drawing.Color.Yellow
        End If
        If LblTransport0.Text <> LblTransport.Text Then
            LblTransport.BackColor = Drawing.Color.Yellow
            LblTransport0.BackColor = Drawing.Color.Yellow
        End If
        If LblFatherProfession0.Text <> LblFatherProfession.Text Then
            LblFatherProfession.BackColor = Drawing.Color.Yellow
            LblFatherProfession0.BackColor = Drawing.Color.Yellow
        End If
        If LblFdesig0.Text <> LblFdesig.Text Then
            LblFdesig.BackColor = Drawing.Color.Yellow
            LblFdesig0.BackColor = Drawing.Color.Yellow
        End If
        If LblFdob0.Text <> LblFdob.Text Then
            LblFdob0.BackColor = Drawing.Color.Yellow
            LblFdob.BackColor = Drawing.Color.Yellow
        End If
        If LblFrAddress0.Text <> LblFrAddress.Text Then
            LblFrAddress0.BackColor = Drawing.Color.Yellow
            LblFrAddress.BackColor = Drawing.Color.Yellow
        End If
        If LblFOAddress0.Text <> LblFOAddress.Text Then
            LblFOAddress0.BackColor = Drawing.Color.Yellow
            LblFOAddress.BackColor = Drawing.Color.Yellow
        End If
        If LblFEmail3.Text <> LblFEmail2.Text Then
            LblFEmail2.BackColor = Drawing.Color.Yellow
            LblFEmail3.BackColor = Drawing.Color.Yellow
        End If
        If LblFMobile3.Text <> LblFMobile2.Text Then
            LblFMobile2.BackColor = Drawing.Color.Yellow
            LblFMobile3.BackColor = Drawing.Color.Yellow
        End If

        If LblMdesig0.Text <> LblMdesig.Text Then
            LblMdesig0.BackColor = Drawing.Color.Yellow
            LblMdesig.BackColor = Drawing.Color.Yellow
        End If
        If LBLMob0.Text <> LBLMob.Text Then
            LBLMob.BackColor = Drawing.Color.Yellow
            LBLMob0.BackColor = Drawing.Color.Yellow
        End If

        If LblMRAddress0.Text <> LblMRAddress.Text Then
            LblMRAddress0.BackColor = Drawing.Color.Yellow
            LblMRAddress.BackColor = Drawing.Color.Yellow
        End If

        If LblMDob.Text <> LblMDob0.Text Then
            LblMDob.BackColor = Drawing.Color.Yellow
            LblMDob0.BackColor = Drawing.Color.Yellow
        End If

        If LblMotherProfession.Text <> LblMotherProfession0.Text Then
            LblMotherProfession.BackColor = Drawing.Color.Yellow
            LblMotherProfession0.BackColor = Drawing.Color.Yellow
        End If
        If LblMEmail3.Text <> LblMEmail2.Text Then
            LblMEmail3.BackColor = Drawing.Color.Yellow
            LblMEmail2.BackColor = Drawing.Color.Yellow
        End If
        If LblMmobile2.Text <> LblMmobile3.Text Then
            LblMmobile2.BackColor = Drawing.Color.Yellow
            LblMmobile3.BackColor = Drawing.Color.Yellow
        End If
        If LblPADate.Text <> LblPADate0.Text Then
            LblPADate.BackColor = Drawing.Color.Yellow
            LblPADate0.BackColor = Drawing.Color.Yellow
        End If
        If LblContactPerson0.Text <> LblContactPerson.Text Then
            LblContactPerson0.BackColor = Drawing.Color.Yellow
            LblContactPerson.BackColor = Drawing.Color.Yellow
        End If
        If LblConEmail0.Text <> LblConEmail.Text Then
            LblConEmail.BackColor = Drawing.Color.Yellow
            LblConEmail0.BackColor = Drawing.Color.Yellow
        End If
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim obj As New clsCommon()
        Dim StrInsert As String = ""
        Dim DateOFani As Date
        Dim Gender As Integer
        Dim Yrid As Integer
        Dim GroupNo As Integer
        Dim Pnull As String
        Pnull = "NULL"
        GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
        Yrid = obj.GetActiveAcadmicYear
        If UCase(LblGender0.Text) = UCase("Male") Then
            Gender = 1
        Else
            Gender = 2
        End If
        Try
            StrInsert = "update StudentDetailsTemp set Answered=1,accepted=1 where tktNo=" & Request.QueryString("Tkt")
            obj.FireQuery(StrInsert)
            StrInsert = "update StudentDetails set  AdmissionNo='" & obj.ClearUpperQMark(LBLAdmissionNo0.Text) & "', StName='" & obj.ClearUpperQMark(LBLStname0.Text) & "', StDOB=" & IIf(LBLDOB0.Text = "", Pnull, "'" & LBLDOB0.Text & "'") & ", StDOAd=" & IIf(LBLDOA0.Text = "", Pnull, "'" & LBLDOA0.Text & "'") & ", StAddrres='" & obj.ClearUpperQMark(LBLAddress0.Text) & "', FatherName='" & obj.ClearUpperQMark(LBLFatherName0.Text) & "', FatherDesignation='" & obj.ClearUpperQMark(LblFdesig0.Text) & "', FatherPhone='" & obj.ClearUpperQMark(LBLFatherMobile0.Text) & "', MotherName='" & obj.ClearUpperQMark(LblMotherName0.Text) & "', "
            StrInsert = StrInsert + " MotherDesignation='" & obj.ClearUpperQMark(LblMdesig0.Text) & "', MotherPhone='" & obj.ClearUpperQMark(LblmotherMobile0.Text) & "', ContactPerson='" & obj.ClearUpperQMark(LblContactPerson0.Text) & "', ContactMob='" & obj.ClearUpperQMark(LBLMob0.Text) & "', ContactEmail='" & obj.ClearUpperQMark(LblConEmail0.Text) & "',  BloodGroup='" & LblBloodGroup0.Text & "', Relegion='" & obj.ClearUpperQMark(LBLRlegion0.Text) & "', Nationality='" & obj.ClearUpperQMark(LblNtionality0.Text) & "', Gender=" & Gender & ", FatherDob=" & IIf(LblFdob0.Text = "", Pnull, "'" & LblFdob0.Text & "'") & ", Motherdob=" & IIf(LblMDob0.Text = "", Pnull, "'" & LblMDob0.Text & "'") & ""
            StrInsert = StrInsert + ",FatherRAddress='" & obj.ClearUpperQMark(LblFrAddress0.Text) & "',FatherOfficeAddress='" & obj.ClearUpperQMark(LblFOAddress0.Text) & "',FatherEmail1='" & obj.ClearUpperQMark(LBLFatherEmail0.Text) & "',FatherEmail2='" & obj.ClearUpperQMark(LblFEmail3.Text) & "',FatherMob2='" & obj.ClearUpperQMark(LblFMobile3.Text) & "'"
            StrInsert = StrInsert + ",MotherRAddress='" & obj.ClearUpperQMark(LblMRAddress0.Text) & "',MotherOfficeAddress='" & obj.ClearUpperQMark(LblMOAddress0.Text) & "',MotherEmail1='" & obj.ClearUpperQMark(LBLMotherEmail0.Text) & "',MotherEmail2='" & obj.ClearUpperQMark(LblMEmail3.Text) & "',MotherMob2='" & obj.ClearUpperQMark(LblMmobile3.Text) & "',FatherProfession='" & obj.ClearUpperQMark(LblFatherProfession0.Text) & "',motherProfession='" & obj.ClearUpperQMark(LblMotherProfession0.Text) & "',DateOfanniversary=" & IIf(LblPADate0.Text = "", Pnull, "'" & LblPADate0.Text & "'")
            StrInsert = StrInsert + " Where StID=" & Val(LBLStId.Text) & " and Yrid=" & Yrid
            obj.FireQuery(StrInsert)
            StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
            StrInsert = StrInsert + " Values(' Your request is Accepted ','Scare','" & User.Identity.Name & "','" & LBLFatherName.Text & "','" & LBLParentLogin.Text & "','" & DateAndTime.Now & "','Your Request for changing details is Accepted',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing
            Response.Redirect("New_Request.aspx?Type=0")
        Catch ex As Exception
            ' LblMsg.Text = ex.ToString & StrInsert
            obj.CloseConnection()
            obj = Nothing
        End Try
    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim obj As New clsCommon()
        Dim StrInsert As String = ""
        Dim DateOFani As Date
        Dim Gender As Integer
        Dim GroupNo As Integer
        GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
        Try
            StrInsert = "update StudentDetailsTemp set Answered=1,accepted=0 where tktNo=" & Request.QueryString("Tkt")
            obj.FireQuery(StrInsert)
            StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
            StrInsert = StrInsert + " Values(' Your request is Rejected ' ,'Scare','" & User.Identity.Name & "','" & LBLFatherName.Text & "','" & LBLParentLogin.Text & "','" & DateAndTime.Now & "','Your Request for changing details is rejected  <br> because " & obj.ClearUpperQMark(txtReason.Text) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing
            Response.Redirect("New_Request.aspx?Type=0")
        Catch ex As Exception
            ' LblMsg.Text = ex.ToString & StrInsert
            obj.CloseConnection()
            obj = Nothing
        End Try
    End Sub
End Class
