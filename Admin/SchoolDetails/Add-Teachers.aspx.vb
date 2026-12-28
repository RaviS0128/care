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
Partial Class Admin_SchoolDetails_Add_Teachers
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


    Public Const upload_max_size As Integer = 15000   ' max size of the upload (KB) note: this doesn't override any server upload limits
    Dim fileExt As String
    Dim fileName As String    ' used to store the file extension (saves finding it mulitple times)
    Dim newWidth, newHeight As Integer ' new width/height for the thumbnail
    Dim l2 As Integer ' temp variable used when calculating new size
    Dim fileFld As HttpPostedFile   ' used to grab the file upload from the form
    Dim originalimg As System.Drawing.Image ' used to hold the original image
    'Dim msg ' display results
    Public upload_ok As Boolean    ' did the upload work ?

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

        
        Dim userName As String
        Dim obj As New clsCommon()
        If IsPostBack <> True Then
            Application("Mode") = 0
            obj.GetDataInDropDown(LstWing, "Select * from WingMst  where Active=1", "Title", "WingId")
            obj.GetDataInDropDown(LstRelegion, "Select * from ReligionMst  ", "Religion", "ReligionCd")
                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then
                    If obj.Validate_DeleteSender(Request.QueryString("Delete")) = True Then
                        If UCase(Request.QueryString("Img")) <> UCase("NoImage.jpg") Then
                            DelteImageinSRV(Request.QueryString("Img"))
                        End If

                        userName = obj.GetTeachersFieldFromID("LoginID", Request.QueryString("Delete"))
                        If userName <> "" Then
                            Membership.DeleteUser(userName)
                        End If
                        obj.FireQuery("Delete from Teachers where SID=" & Request.QueryString("Delete"))
                    Else
                        LblMsg.Text = "Teacher Is being used"
                    End If
                End If
            GetDataInRepeater()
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

            Dreader = obj.FatchDataFromTable("Select * from Teachers Where SID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("Slno")) = False Then
                    txtsntNo.Text = Dreader("Slno")
                End If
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
                    LblPhotoshow.Text = "<div style='padding:5px; background-color:SILVER; float:left; margin:5px; height:auto; width:auto;font-family: Arial; font-size:small ;'><img src='/StdImages/" & Dreader("Photo") & "' border=1  /> </div>"

                    LblPhoto.Text = Dreader("Photo")
                End If
                'aaa
                If IsDBNull(Dreader("Dob")) = False Then
                    txtdateofadm.Text = CDate(Dreader("Dob")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("LoginID")) = False Then
                    TxtLoginId.Text = Dreader("LoginID")
                End If
                If IsDBNull(Dreader("Active")) = False Then
                    If Dreader("Active") = 1 Then
                        chkActive.Checked = True
                    Else
                        chkActive.Checked = False
                    End If
                End If
                If IsDBNull(Dreader("WingId")) = False Then
                    LstWing.SelectedValue = Dreader("WingId")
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
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 50
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetSender()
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
    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Upload()
    End Sub
    Public Sub SaveToTable(ByVal filename As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, gender, Marital As String
            Dim Aid, Active As Integer
            Dim Pnull As String
            Pnull = "NULL"
            If chkActive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If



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
            If Request.QueryString("Edite") = "" Then
                LblMsg.Text = ""
                Aid = obj.GetMaxID("Teachers", "SID")
                Lblid.Text = Aid
                StrInsert = "insert into Teachers(SId, Slno, Name, Address, Mobile,Photo,Dob,Active,WingId, FirstName, MidName, LastName, Gender, MaritialStatus, DoAnniversary, Doj, Mobile2, HomePhone, Email1, Email2,PermanentAddress, FatherORHusbandMob, EmergencyMobileNo, FatherOrHusbandName, Religion)" & _
               " Values(" & Aid & ",'" & Val(txtsntNo.Text) & "','" & obj.ClearUpperQMark(TXTName.Text) & "','" & obj.ClearUpperQMark(TXTAddress.Text) & "','" & obj.ClearUpperQMark(TXTMobile.Text) & "','" & filename & "'," & IIf(txtdateofadm.Text = "", Pnull, "'" & txtdateofadm.Text & "'") & "," & Active & "," & LstWing.SelectedValue & "," & _
               "'" & obj.ClearUpperQMark(TXTFirstName.Text) & "','" & obj.ClearUpperQMark(TXTMidName.Text) & "','" & obj.ClearUpperQMark(TXTLastName.Text) & "','" & gender & "','" & Marital & "'," & IIf(TxtdateOfAniversary.Text = "", Pnull, "'" & TxtdateOfAniversary.Text & "'") & "," & IIf(TxtDateOfJoin.Text = "", Pnull, "'" & TxtDateOfJoin.Text & "'") & ",'" & _
               obj.ClearUpperQMark(TxtMobile2.Text) & "','" & obj.ClearUpperQMark(TxtHomePhone.Text) & "','" & obj.ClearUpperQMark(TxtEmail1.Text) & "','" & obj.ClearUpperQMark(TxtEmail2.Text) & "','" & obj.ClearUpperQMark(TxtPaddress.Text) & "','" & obj.ClearUpperQMark(TxtFHMob.Text) & "','" & _
                obj.ClearUpperQMark(TxtEmergencyMob.Text) & "','" & obj.ClearUpperQMark(TxtFHName.Text) & "'," & LstRelegion.SelectedValue & ")"

            Else
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update Teachers set Slno='" & obj.ClearUpperQMark(txtsntNo.Text) & "',Name='" & obj.ClearUpperQMark(TXTName.Text) & "',Address='" & obj.ClearUpperQMark(TXTAddress.Text) & "',Mobile='" & obj.ClearUpperQMark(TXTMobile.Text) & "',Photo='" & filename & "',Dob=" & IIf(txtdateofadm.Text = "", Pnull, "'" & txtdateofadm.Text & "'") & ",Active=" & Active & ",WingId=" & LstWing.SelectedValue
                StrInsert = StrInsert + ",FirstName='" & obj.ClearUpperQMark(TXTFirstName.Text) & "', MidName='" & obj.ClearUpperQMark(TXTMidName.Text) & "', LastName='" & obj.ClearUpperQMark(TXTLastName.Text) & "', Gender='" & obj.ClearUpperQMark(gender) & "', MaritialStatus='" & obj.ClearUpperQMark(Marital) & "', DoAnniversary=" & IIf(TxtdateOfAniversary.Text = "", Pnull, "'" & TxtdateOfAniversary.Text & "'") & "," & _
                " Doj=" & IIf(TxtDateOfJoin.Text = "", Pnull, "'" & TxtDateOfJoin.Text & "'") & ", Mobile2='" & obj.ClearUpperQMark(TxtMobile2.Text) & "', HomePhone='" & obj.ClearUpperQMark(TxtHomePhone.Text) & "', Email1='" & obj.ClearUpperQMark(TxtEmail1.Text) & "', Email2='" & obj.ClearUpperQMark(TxtEmail2.Text) & "',PermanentAddress='" & obj.ClearUpperQMark(TxtPaddress.Text) & "', FatherORHusbandMob='" & obj.ClearUpperQMark(TxtFHMob.Text) & "', EmergencyMobileNo='" & obj.ClearUpperQMark(TxtEmergencyMob.Text) & "', FatherOrHusbandName='" & obj.ClearUpperQMark(TxtFHName.Text) & "', Religion=" & LstRelegion.SelectedValue & ", LoginID='" & TxtLoginId.Text & "'"
                StrInsert = StrInsert + " Where SId=" & Val(Lblid.Text)
            End If
            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                If Application("Mode") = 0 Then
                    CreateTeacherLogin(Aid)

                End If
                If Active = 0 Then
                    MakeTeacherUnactive(Lblid.Text)
                Else
                    MakeTeacherActive(Lblid.Text)
                End If
                obj = Nothing
                Response.Redirect("Add-Teachers.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString & StrInsert
            End Try

        Catch ex As Exception

        End Try
    End Sub
    Public Sub MakeTeacherUnactive(ByVal TeacherID As Integer)
        Try

            Dim obj As New clsCommon()
            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim Login As String
            Dreader = obj.FatchDataFromTable("Select * from Teachers Where SID=" & TeacherID)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("LoginID")) = False Then
                    Login = Dreader("LoginID")
                End If
            End While
            Dreader.Close()
            obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=1 where UserName='" & Login & "'")

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub MakeTeacherActive(ByVal TeacherID As Integer)
        Try

            Dim obj As New clsCommon()
            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim Login As String
            Dreader = obj.FatchDataFromTable("Select * from Teachers Where SID=" & TeacherID)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("LoginID")) = False Then
                    Login = Dreader("LoginID")
                End If
            End While
            Dreader.Close()
            obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=0 where UserName='" & Login & "'")

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try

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
                    SaveToTable(LblPhoto.Text)

                Else
                    If LblPhoto.Text <> "" And LblPhoto.Text <> "NoImage.jpg" Then

                        DelteImageinSRV(LblPhoto.Text)

                    End If

                    Try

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

                        'Re-draw the image to the specified height and width
                        gr_dest.DrawImage(originalimg, 0, 0, thumb.Width, thumb.Height)


                        'Dim thumbMed As New Bitmap(newWidth, newHeight)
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

                            fileName = "img"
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
                            upload_ok = True
                        Catch ex As Exception
                            LblMsg.Text = "Sorry, there was a problem saving the image. <br>" & ex.ToString
                        End Try
                        ' Housekeeping for the generated thumbnail
                        If Not thumb Is Nothing Then
                            thumb.Dispose()
                            thumb = Nothing
                        End If
                    Catch
                        LblMsg.Text = "Sorry, that was not an image we could process."
                    End Try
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
    Public Sub CreateTeacherLogin(ByVal Id As String)
        Try

            Dim obj As New clsCommon

            Dim LoginId As String = ""
            Dim Passwd As String = ""
            Dim emailid As String = ""

            Dim PR As New Random


            Passwd = CInt(PR.Next(1000, 50000))
            LoginId = GetFirstName(TXTName.Text) & "." & Id

            emailid = LoginId & "@xyz.in"
            Passwd = LoginId + "@" + Passwd
            'emailidForParents = LoginIdForParents & "@eguardian.in"
            Dim Iquery As String = "Update teachers set "
            Iquery += "LoginID='" & LoginId & "',"
            Iquery += "Password='" & Passwd & "'"
            Iquery += " where SID=" & Lblid.Text
            obj.FireQuery(Iquery)

            CreateUsers(LoginId, Passwd, emailid)
            obj.CloseConnection()
            obj = Nothing
            ' CreateParentsUsers(LoginIdForParents, PasswdForParents, emailidForParents)

        Catch ex As Exception

        End Try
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
    Sub CreateUsers(ByVal username As String, ByVal Password As String, ByVal emailid As String)

        Try
            Dim IStatus As Web.Security.MembershipCreateStatus
            Dim iuser As String = username
            Dim iuserPassword As String = Password
            Dim iuserSecEmail As String = emailid
            Membership.CreateUser(iuser, iuserPassword, iuserSecEmail, "Question", "Answer", True, IStatus)
            If Roles.RoleExists("Teacher") = False Then Roles.CreateRole("Teacher")
            Roles.AddUserToRole(iuser, "Teacher")
        Catch ex As Exception

            LblMsg.Text = "There was a problem creating an account FOR Teacher" & Err.Description
            Exit Sub
        End Try

    End Sub
    Public Sub DelteImageinSRV(ByVal FileName As String)
        Try
            'Lblmsg.Text = MapPath("..\..") & "\ImageGalary\Thumb\" & FileName
            Dim TheFile As FileInfo = New FileInfo(MapPath("~") & "\StdImages\" & FileName)
            If TheFile.Exists Then
                File.Delete(MapPath("~\StdImages\" & FileName))
                File.Delete(MapPath("~\StdImages\Thumb\" & FileName))
            Else

                Throw New FileNotFoundException()
            End If

        Catch ex As FileNotFoundException
            ' LblMsg.Text += "FileNotFoundException Error:" & ex.Message & ":" & MapPath("~\StudentImages\" & FileName)
            LblMsg.Text = FileName & " File"
        Catch ex As Exception
            LblMsg.Text += "Image deletion Error:" & ex.Message & ":" & MapPath("~\StdImages\" & FileName)
        End Try

    End Sub
End Class
