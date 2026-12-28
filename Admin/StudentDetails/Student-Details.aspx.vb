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
Partial Class Admin_StudentDetails_Student_Details
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Private counter1 As Integer = 0
    Public Shared Pg As Integer
    Public Shared cnt As Integer

    Const Lx As Integer = 136  ' max width for thumbnails
    Const Ly As Integer = 159  ' max height for thumbnails
    Const Lx1 As Integer = 64  ' max width for thumbnails
    Const Ly1 As Integer = 74  ' max height for thumbnails
    'Const upload_dir = "/Uploaded/" ' directory to upload file
    'Const upload_original = "sample"    ' filename to save original as (suffix added by script)
    'Const upload_thumb = "thumb"    ' filename to save thumbnail as (suffix added by script)
    Public Const upload_max_size As Integer = 5000   ' max size of the upload (KB) note: this doesn't override any server upload limits
    Dim fileExt As String
    Dim fileName As String    ' used to store the file extension (saves finding it mulitple times)
    Dim newWidth, newHeight As Integer ' new width/height for the thumbnail
    Dim l2 As Integer ' temp variable used when calculating new size
    Dim fileFld As HttpPostedFile   ' used to grab the file upload from the form
    Dim originalimg As System.Drawing.Image ' used to hold the original image
    'Dim msg ' display results
    Public upload_ok As Boolean    ' did the upload work ?



    Public Sub GetDataInRepeater(ByVal ClassId As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            Dim NoOFRows As Integer = 50
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetStudents(YrId, ClassId)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = NoOFRows
            Dim curPage As Integer
            If Not IsNothing(Request.QueryString("Page")) Then
                curPage = Convert.ToInt32(Request.QueryString("Page"))
                pageNo = curPage
            Else
                curPage = 1
                pageNo = 1
            End If
            PDSource.CurrentPageIndex = curPage - 1
            TotalRec.Text = " <i>Total Records: " & IDSett.Tables(0).Rows.Count & "</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            Dim UserNameP, UserNameS As String
            Dim YrId, Classid As Integer


            If IsPostBack <> True Then
                Application("Mode") = 0
                'lblstuser.Visible = False
                'lblstpassword.Visible = False
                'lblpuser.Visible = False
                'lblPPassword.Visible = False
                'TxtStudentUser.Visible = False
                'TxtStudentPassword.Visible = False
                'TxtParentPassword.Visible = False
                'TxtParentUser.Visible = False
                GetAllClasses()
                If Request.QueryString("ED") = "" Then
                    GetDataInRepeater(Session("ClassId"))
                End If
                If Not Request.QueryString("Edite") = "" Then ' edit mode
                    Application("Mode") = 1
                    If Not Request.QueryString("Img") = "" Then
                        ' obj.FireQuery("Delete from PhotoMst where PHoto='" & Request.QueryString("Img") & "'")
                        If UCase(Request.QueryString("IMG")) <> UCase("NoImage.jpg") Then
                            obj.FireQuery("update StudentDetails set Photo='NoImage.jpg' where StID=" & Request.QueryString("Edite"))
                            DelteImageinSRV(Request.QueryString("IMG"))
                        End If
                    End If
                    GetTitleDetails(Request.QueryString("Edite"))
                    GetDataInRepeater(Session("ClassId"))
                    If LstClass.SelectedIndex > 0 Then
                        GetDataInRepeater(LstClass.SelectedValue)
                    End If
                End If
                If Not Request.QueryString("Delete") = "" Then
                    'If obj.Validate_DeleteStudent(Request.QueryString("DL")) = True Then
                    YrId = obj.GetActiveAcadmicYear
                    UserNameS = obj.GetStudentFieldByID("STLoginId", Request.QueryString("Delete"), YrId)
                    UserNameP = obj.GetStudentFieldByID("ParentUser", Request.QueryString("Delete"), YrId)

                    If UserNameS <> "" Then
                        obj.FireQuery("Delete from Mailbox where FromID='" & UserNameS & "' or Toid='" & UserNameS & "'")
                        obj.FireQuery("Delete from Mailbox where FromID='" & UserNameP & "' or Toid='" & UserNameP & "'")
                        Membership.DeleteUser(UserNameS)
                        Membership.DeleteUser(UserNameP)
                    End If
                    obj.FireQuery("Delete from Attendence where StID=" & Request.QueryString("Delete"))
                    obj.FireQuery("Delete from StudentDetails where StID=" & Request.QueryString("Delete"))
                    GetDataInRepeater(Session("ClassId"))
                End If
                LstClass.SelectedValue = Session("ClassId")

            End If

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from StudentDetails Where StID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                Lblid.Text = Dreader("Stid")
                If IsDBNull(Dreader("AdmissionNo")) = False Then
                    TxtadmnNo.Text = Dreader("AdmissionNo")
                End If
                If IsDBNull(Dreader("StName")) = False Then
                    TxtName.Text = Dreader("StName")
                End If
                If IsDBNull(Dreader("StDOB")) = False Then
                    TXTDATEOFBIRTH.Text = CDate(Dreader("StDOB")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("StDOAd")) = False Then
                    txtdateofadm.Text = CDate(Dreader("StDOAd")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("StAddrres")) = False Then
                    TxtAddress.Text = Dreader("StAddrres")
                End If
                If IsDBNull(Dreader("StContact")) = False Then
                    TxtContactNo.Text = Dreader("StContact")
                End If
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
                If IsDBNull(Dreader("MedicalHistory")) = False Then
                    TxtMedical.Text = Dreader("MedicalHistory")
                End If
                If IsDBNull(Dreader("Photo")) = False Then

                    LblPhotoshow.Text = "<div style='padding:5px; background-color:SILVER; float:left; margin:5px; height:auto; width:auto;font-family: Arial; font-size:small ;'><img src='/StdImages/" & Dreader("PHOTO") & "' border=1  /><br><a href='StudentDetails.aspx?ED=" & Lblid.Text & "&Img=" & Dreader("PHOTO") & "' onclick=return confirm('Are you sure you want to delete this record?')> Delete Photo </a> </div>"
                    LblPhoto.Text = Dreader("PHOTO")
                End If
                If IsDBNull(Dreader("Gender")) = False Then
                    If Dreader("Gender") = 1 Then
                        RadioButton1.Checked = True
                    Else
                        RadioButton2.Checked = True
                    End If
                End If
                If IsDBNull(Dreader("STLoginId")) = False Then
                    TxtStudentUser.Text = Dreader("STLoginId")
                End If
                If IsDBNull(Dreader("StPassword")) = False Then
                    TxtStudentPassword.Text = Dreader("StPassword")
                End If
                If IsDBNull(Dreader("ParentUser")) = False Then
                    TxtParentUser.Text = Dreader("ParentUser")
                End If
                If IsDBNull(Dreader("ParentPassword")) = False Then
                    TxtParentPassword.Text = Dreader("ParentPassword")
                End If
                If IsDBNull(Dreader("FatherDob")) = False Then
                    TxtFaterDob.Text = CDate(Dreader("FatherDob")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("Motherdob")) = False Then
                    TxtMotherdob.Text = CDate(Dreader("Motherdob")).ToString("dd-MMM-yyyy")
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
                        rdoSibling2.Checked = True
                    End If
                End If
                If IsDBNull(Dreader("DateOfanniversary")) = False Then
                    TxtAnniversary.Text = Dreader("DateOfanniversary")
                End If

                If IsDBNull(Dreader("active")) = False Then
                    If Dreader("active") = 1 Then
                        Chkactive.Checked = True
                    Else
                        Chkactive.Checked = False
                    End If
                End If
                LstClass.SelectedValue = Dreader("StClass")
            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Upload()
    End Sub

    Sub Upload()
        Try

            Randomize() ' used to help the cache-busting on the preview images
            upload_ok = False
            If LCase(Request.ServerVariables("REQUEST_METHOD")) = "post" Then
                fileFld = Request.Files(0)  ' get the first file uploaded from the form (note:- you can use this to itterate through more than one image)
                If fileFld.ContentLength > upload_max_size * 1024 Then
                    LblMsg.Text = "Sorry, the image must be less than " & upload_max_size & "Kb"
                ElseIf fileFld.ContentLength = 0 Then
                    If LblPhoto.Text = "" Then
                        LblPhoto.Text = "NoImage.jpg"

                    End If
                    Try
                        SaveToTable(LblPhoto.Text)
                        Response.Redirect("Student-Details.aspx")

                    Catch ex As Exception
                        LblMsg.Text = ex.ToString
                    End Try


                Else
                    If LblPhoto.Text <> "" And LblPhoto.Text <> "NoImage.jpg" Then
                        DelteImageinSRV(LblPhoto.Text)
                    End If
                    originalimg = System.Drawing.Image.FromStream(fileFld.InputStream)
                    Dim thumb As New Bitmap(Lx, Ly)
                    'Create a graphics object           
                    Dim gr_dest As Graphics = Graphics.FromImage(thumb)
                    gr_dest.CompositingQuality = Drawing2D.CompositingQuality.HighQuality
                    gr_dest.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
                    gr_dest.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                    ' just in case it's a transparent GIF force the bg to white 
                    Dim sb = New SolidBrush(System.Drawing.Color.White)
                    gr_dest.FillRectangle(sb, 0, 0, thumb.Width, thumb.Height)
                    gr_dest.DrawImage(originalimg, 0, 0, thumb.Width, thumb.Height)
                    Dim thumbMed As New Bitmap(Lx1, Ly1)
                    'Create a graphics object           
                    Dim gr_destMed As Graphics = Graphics.FromImage(thumbMed)
                    gr_destMed.CompositingQuality = Drawing2D.CompositingQuality.HighQuality
                    gr_destMed.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
                    gr_destMed.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic

                    ' just in case it's a transparent GIF force the bg to white 
                    Dim sbMed = New SolidBrush(System.Drawing.Color.White)
                    gr_destMed.FillRectangle(sbMed, 0, 0, thumbMed.Width, thumbMed.Height)

                    'Re-draw the image to the specified height and width
                    gr_destMed.DrawImage(originalimg, 0, 0, thumbMed.Width, thumbMed.Height)


                    Try
                        fileExt = System.IO.Path.GetExtension(fileFld.FileName).ToLower()
                        fileName = System.IO.Path.GetFileNameWithoutExtension(fileFld.FileName).ToLower()

                        fileName = "Student_"
                        fileName = fileName & Date.Now.Month
                        fileName = fileName & Date.Now.Day
                        fileName = fileName & Date.Now.Hour
                        fileName = fileName & Date.Now.Minute
                        fileName = fileName & Date.Now.Second
                        fileName = fileName & Date.Now.Millisecond
                        fileName = fileName & fileExt
                        ' LblMsg.Text = fileName

                        thumb.Save(Server.MapPath("~/StdImages/" & fileName), originalimg.RawFormat)
                        thumbMed.Save(Server.MapPath("~/StdImages/Thumb/" & fileName), originalimg.RawFormat)
                        SaveToTable(fileName)
                        ' msg = "Uploaded " & fileFld.FileName & " to " & Server.MapPath(upload_dir & upload_original & fileExt)
                        Response.Redirect("Student-Details.aspx")
                        upload_ok = True
                    Catch ex As Exception
                        '    LblMsg.Text += "<br>Sorry, there was a problem saving the image. <br>" & ex.ToString
                    End Try
                    ' Housekeeping for the generated thumbnail
                    If Not thumb Is Nothing Then
                        thumb.Dispose()
                        thumb = Nothing
                    End If
                    'Catch
                    '    LblMsg.Text += "Sorry, that was not an image we could process."
                    'End Try
                End If
                ' House Keeping !
                If Not originalimg Is Nothing Then
                    originalimg.Dispose()
                    originalimg = Nothing
                End If



                '  msg = "Uploaded " & fileFld.FileName & " to " & Server.MapPath(upload_dir & upload_original & fileExt)
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal filename As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String = ""
            Dim UserNm As String
            Dim Pws As String
            Dim Aid As Integer
            Dim Pnull As String
            Pnull = "NULL"
            Dim Active As Integer
            Dim gender, sib, tran As Integer
            If Chkactive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If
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
            If Application("Mode") = 0 Then
                LblMsg.Text = ""
                Aid = obj.GetMaxID("StudentDetails", "StID")
                Lblid.Text = Aid
                StrInsert = "insert into StudentDetails(YrId, StID, StClass, AdmissionNo, StName, StDOB, StDOAd, StAddrres, StContact, FatherName, FatherDesignation, FatherPhone, MotherName, "
                StrInsert = StrInsert + " MotherDesignation, MotherPhone, ContactPerson, ContactMob, ContactEmail,  BloodGroup, Relegion, Nationality, MedicalHistory, Gender,Photo,StPassword,ParentUser,ParentPassword,FatherDob,Motherdob"
                StrInsert = StrInsert + ",FatherRAddress, FatherOfficeAddress, FatherEmail1, FatherEmail2, FatherMob2, MotherRAddress, MotherOfficeAddress, MotherEmail1, MotherEmail2, MotherMob2,FatherProfession,motherProfession,Transport,Sibling,DateOfanniversary,Active)"
                StrInsert = StrInsert + " Values(" & YrId & "," & Aid & "," & LstClass.SelectedValue & ",'" & obj.ClearUpperQMark(TxtadmnNo.Text) & "','" & obj.ClearUpperQMark(TxtName.Text) & "'," & IIf(TXTDATEOFBIRTH.Text = "", Pnull, "'" & TXTDATEOFBIRTH.Text & "'") & "," & IIf(txtdateofadm.Text = "", Pnull, "'" & txtdateofadm.Text & "'") & ",'" & obj.ClearUpperQMark(TxtAddress.Text) & "','" & obj.ClearUpperQMark(TxtContactNo.Text) & "','" & obj.ClearUpperQMark(Txtfathername.Text) & "','" & obj.ClearUpperQMark(TxtFatherDesignation.Text) & "','" & obj.ClearUpperQMark(TxtFatherPhone.Text) & "','" & obj.ClearUpperQMark(TxtMotherName.Text)
                StrInsert = StrInsert + "','" & obj.ClearUpperQMark(TxtmotherDesignation.Text) & "','" & obj.ClearUpperQMark(TxtMotherPhone.Text) & "','" & obj.ClearUpperQMark(TxtContactPerson.Text) & "','" & obj.ClearUpperQMark(TxtContactMobile.Text) & "','" & obj.ClearUpperQMark(TxtContactEmail.Text) & "','" & obj.ClearUpperQMark(LstBloodGroup.Text) & "','" & obj.ClearUpperQMark(TxtRelegion.Text) & "','" & obj.ClearUpperQMark(TxtNationality.Text) & "','" & obj.ClearUpperQMark(TxtMedical.Text) & "'," & gender & ",'" & filename & "','" & obj.ClearUpperQMark(TxtStudentPassword.Text) & "','" & obj.ClearUpperQMark(TxtParentUser.Text) & "','" & obj.ClearUpperQMark(TxtParentPassword.Text) & "'," & IIf(TxtFaterDob.Text = "", Pnull, "'" & TxtFaterDob.Text & "'") & "," & IIf(TxtMotherdob.Text = "", Pnull, "'" & TxtMotherdob.Text & "'") & ""
                StrInsert = StrInsert + ",'" & obj.ClearUpperQMark(TxtFatherRadress.Text) & "','" & obj.ClearUpperQMark(TxtfatherOaddress.Text) & "','" & obj.ClearUpperQMark(TxtFatherEmail1.Text) & "','" & obj.ClearUpperQMark(TxtFatherEmail2.Text) & "','" & obj.ClearUpperQMark(TxtFatherMob2.Text) & "'"
                StrInsert = StrInsert + ",'" & obj.ClearUpperQMark(TxtMotherRadd.Text) & "','" & obj.ClearUpperQMark(TxtMotherOadd.Text) & "','" & obj.ClearUpperQMark(TxtMotherEmail1.Text) & "','" & obj.ClearUpperQMark(TxtMotherEmail2.Text) & "','" & obj.ClearUpperQMark(TxtMotherMob2.Text) & "','" & obj.ClearUpperQMark(TxtfatherProfession.Text) & "','" & obj.ClearUpperQMark(TxtMotherProfession.Text) & "'," & tran & "," & sib & "," & IIf(TxtAnniversary.Text = "", Pnull, "'" & TxtAnniversary.Text & "'") & "," & Active & ")"
            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update StudentDetails set StClass=" & LstClass.SelectedValue & ", AdmissionNo='" & obj.ClearUpperQMark(TxtadmnNo.Text) & "', StName='" & obj.ClearUpperQMark(TxtName.Text) & "', StDOB=" & IIf(TXTDATEOFBIRTH.Text = "", Pnull, "'" & TXTDATEOFBIRTH.Text & "'") & ", StDOAd=" & IIf(txtdateofadm.Text = "", Pnull, "'" & txtdateofadm.Text & "'") & ", StAddrres='" & obj.ClearUpperQMark(TxtAddress.Text) & "', StContact='" & obj.ClearUpperQMark(TxtContactNo.Text) & "', FatherName='" & obj.ClearUpperQMark(Txtfathername.Text) & "', FatherDesignation='" & obj.ClearUpperQMark(TxtFatherDesignation.Text) & "', FatherPhone='" & obj.ClearUpperQMark(TxtFatherPhone.Text) & "', MotherName='" & obj.ClearUpperQMark(TxtMotherName.Text) & "', "
                StrInsert = StrInsert + " MotherDesignation='" & obj.ClearUpperQMark(TxtmotherDesignation.Text) & "', MotherPhone='" & obj.ClearUpperQMark(TxtMotherPhone.Text) & "', ContactPerson='" & obj.ClearUpperQMark(TxtContactPerson.Text) & "', ContactMob='" & obj.ClearUpperQMark(TxtContactMobile.Text) & "', ContactEmail='" & obj.ClearUpperQMark(TxtContactEmail.Text) & "',  BloodGroup='" & LstBloodGroup.SelectedValue & "', Relegion='" & obj.ClearUpperQMark(TxtRelegion.Text) & "', Nationality='" & obj.ClearUpperQMark(TxtNationality.Text) & "', MedicalHistory='" & obj.ClearUpperQMark(TxtMedical.Text) & "', Gender=" & gender & ", Photo='" & filename & "',STLoginId='" & obj.ClearUpperQMark(TxtStudentUser.Text) & "',StPassword='" & obj.ClearUpperQMark(TxtStudentPassword.Text) & "',ParentUser='" & obj.ClearUpperQMark(TxtParentUser.Text) & "',ParentPassword='" & obj.ClearUpperQMark(TxtParentPassword.Text) & "',FatherDob=" & IIf(TxtFaterDob.Text = "", Pnull, "'" & TxtFaterDob.Text & "'") & ", Motherdob=" & IIf(TXTDATEOFBIRTH.Text = "", Pnull, "'" & TxtMotherdob.Text & "'") & ""
                StrInsert = StrInsert + ",FatherRAddress='" & obj.ClearUpperQMark(TxtFatherRadress.Text) & "',FatherOfficeAddress='" & obj.ClearUpperQMark(TxtfatherOaddress.Text) & "',FatherEmail1='" & obj.ClearUpperQMark(TxtFatherEmail1.Text) & "',FatherEmail2='" & obj.ClearUpperQMark(TxtFatherEmail2.Text) & "',FatherMob2='" & obj.ClearUpperQMark(TxtMotherMob2.Text) & "'"
                StrInsert = StrInsert + ",MotherRAddress='" & obj.ClearUpperQMark(TxtMotherRadd.Text) & "',MotherOfficeAddress='" & obj.ClearUpperQMark(TxtMotherOadd.Text) & "',MotherEmail1='" & obj.ClearUpperQMark(TxtMotherEmail1.Text) & "',MotherEmail2='" & obj.ClearUpperQMark(TxtMotherEmail2.Text) & "',MotherMob2='" & obj.ClearUpperQMark(TxtMotherMob2.Text) & "',FatherProfession='" & obj.ClearUpperQMark(TxtfatherProfession.Text) & "',motherProfession='" & obj.ClearUpperQMark(TxtMotherProfession.Text) & "',Transport=" & tran & ",Sibling=" & sib & ",DateOfanniversary=" & IIf(TxtAnniversary.Text = "", Pnull, "'" & TxtAnniversary.Text & "'") & ",active=" & Active
                StrInsert = StrInsert + " Where StID=" & Val(Lblid.Text)
            End If

            ' Try
            obj.FireQuery(StrInsert)


            If Application("Mode") = 0 Then
                CreareLogins(Aid)
            Else
                obj.FireQuery("Update Attendence set CLassId=" & LstClass.SelectedValue & " where StID=" & Val(Lblid.Text) & " and YrId=" & YrId)

            End If
            If Active = 1 Then
                MakeStudentAndParent(Lblid.Text, 1) 'active
            Else
                MakeStudentAndParent(Lblid.Text, 0) 'unactive
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub MakeStudentAndParent(ByVal ID As Integer, ByVal Action As Integer)
        Try

            Dim obj As New clsCommon()
            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim Logins, LoginP As String
            Dreader = obj.FatchDataFromTable("Select * from StudentDetails Where StID=" & ID)
            Lblid.Text = ""
            While Dreader.Read()
                If IsDBNull(Dreader("STLoginId")) = False Then
                    Logins = Dreader("STLoginId")
                Else
                    Logins = ""
                End If
                If IsDBNull(Dreader("ParentUser")) = False Then
                    LoginP = Dreader("ParentUser")
                Else
                    LoginP = ""
                End If
            End While
            Dreader.Close()
            If Action = 0 Then
                If Logins <> "" Then
                    obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=1 where UserName='" & Logins & "'")
                End If
                If LoginP <> "" Then
                    obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=1 where UserName='" & LoginP & "'")
                End If
                LblMsg.Text = "Locked " & Logins & " and " & LoginP
            Else
                If Logins <> "" Then
                    obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=0 where UserName='" & Logins & "'")
                End If
                If LoginP <> "" Then
                    obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=0 where UserName='" & LoginP & "'")
                End If
                LblMsg.Text = "UnLocked " & Logins & " and " & LoginP
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub CreareLogins(ByVal Aid As Integer)
        Try

            Dim obj As New clsCommon()
            Dim LoginId As String = ""
            Dim Passwd As String = ""
            Dim emailid As String = ""
            Dim LoginIdForParents As String = ""
            Dim PasswdForParents As String = ""
            Dim emailidForParents As String = ""
            Dim PR As New Random
            Passwd = PR.Next(1000, 50000)
            PasswdForParents = Aid & "." & CInt(PR.Next(2000, 5000))
            LoginId = GetFirstName(TxtName.Text) & "_" & Aid
            LoginIdForParents = "p" & LoginId
            emailid = LoginId & "@xyz.in"
            Passwd = Passwd & "." & CInt(PR.Next(2000, 10000))
            emailidForParents = LoginIdForParents & "@xyz.in"
            Dim Iquery As String = "Update studentdetails set "
            Iquery += "STLoginId='" & LoginId & "',"
            Iquery += "StPassword='" & Passwd & "',"
            Iquery += "ParentUser='" & LoginIdForParents & "',"
            Iquery += "ParentPassword='" & PasswdForParents & "'"
            Iquery += " where StID=" & Lblid.Text
            obj.FireQuery(Iquery)
            obj.CloseConnection()
            obj = Nothing
            ' lblmsg.Text += Iquery & "<br />"
            CreateUsers(LoginId, Passwd, emailid)
            CreateParentsUsers(LoginIdForParents, PasswdForParents, emailidForParents)

        Catch ex As Exception

        End Try
    End Sub

    Sub CreateUsers(ByVal username As String, ByVal Password As String, ByVal emailid As String)
        Try
            Dim IStatus As Web.Security.MembershipCreateStatus
            Dim iuser As String = username
            Dim iuserPassword As String = Password
            Dim iuserSecEmail As String = emailid
            Membership.CreateUser(iuser, iuserPassword, iuserSecEmail, "Question", "Answer", True, IStatus)
            If Roles.RoleExists("Students") = False Then Roles.CreateRole("Student")
            Roles.AddUserToRole(iuser, "Student")
        Catch ex As Exception

            LblMsg.Text = "There was a problem creating an account FOR Students" & Err.Description
            Exit Sub
        End Try

    End Sub
    Sub CreateParentsUsers(ByVal username As String, ByVal Password As String, ByVal emailid As String)
        Try
            Dim IStatus As Web.Security.MembershipCreateStatus
            Dim iuser As String = username
            Dim iuserPassword As String = Password
            Dim iuserSecEmail As String = emailid
            Membership.CreateUser(iuser, iuserPassword, iuserSecEmail, "Question", "Answer", True, IStatus)
            If Roles.RoleExists("Parent") = False Then Roles.CreateRole("Parent")
            Roles.AddUserToRole(iuser, "Parent")
        Catch ex As Exception

            LblMsg.Text = "There was a problem creating an account FOR Parents" & Err.Description
            Exit Sub
        End Try
    End Sub



    Public Sub DelteImageinSRV(ByVal FileName As String)
        Try
            'Lblmsg.Text = MapPath("..\..") & "\ImageGalary\Thumb\" & FileName
            Dim TheFile As FileInfo = New FileInfo(MapPath("..\..\..") & "\StdImages\" & FileName)
            If TheFile.Exists Then
                File.Delete(MapPath("..\..\..") & "\StdImages\" & FileName)
            Else

                Throw New FileNotFoundException()
            End If

        Catch ex As FileNotFoundException

            LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("..\..\..") & "\StdImages\" & FileName
        Catch ex As Exception

            LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("..\..\..") & "\StdImages\" & FileName
        End Try

    End Sub
    Public Sub GetAllClasses()
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by slno", "ClassName", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            Session("ClassId") = LstClass.SelectedValue
            GetDataInRepeater(LstClass.SelectedValue)
        Else
            Session("ClassId") = 0
            GetDataInRepeater(0)

        End If
    End Sub
    Public Function GetFirstName(ByVal Name As String) As String
        Dim TempStr As String = ""
        For i As Integer = 0 To Name.Length - 1
            If Name(i) = " " Then
                GoTo over
            Else
                TempStr += Name(i)
            End If
        Next
over:
        Return TempStr
    End Function
End Class
