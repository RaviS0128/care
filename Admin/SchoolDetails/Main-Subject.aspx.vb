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
Partial Class Admin_SchoolDetails_Main_Subject
    Inherits System.Web.UI.Page
    Public pageNo As Integer

    Private counter1 As Integer = 0
    Public Shared Pg As Integer
    Public Shared cnt As Integer

    Const Lx As Integer = 64  ' max width for thumbnails
    Const Ly As Integer = 64  ' max height for thumbnails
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

    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 100
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetMainSubjects()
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

            If IsPostBack <> True Then

                Application("Mode") = 0

                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then
                    If obj.Validate_DeleteSubject(Request.QueryString("Delete")) = True Then
                        obj.FireQuery("Delete from SubjectsMain where MnSubtId=" & Request.QueryString("Delete"))
                        DelteImageinSRV(Request.QueryString("Img"))
                    Else
                        LblMsg.Text = "Subejct is Assigned to A Class can not be deleted"
                    End If
                End If

                If Not Request.QueryString("DI") = "" Then
                    If Request.QueryString("Img") <> "NoImage.jpg" Then
                        DelteImageinSRV(Request.QueryString("Img"))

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

            Dreader = obj.FatchDataFromTable("Select * from SubjectsMain Where MnSubtId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("SLNO")) = False Then
                    TXTSubSlno.Text = Dreader("SLNO")
                End If
                If IsDBNull(Dreader("MnSubtId")) = False Then
                    Lblid.Text = Dreader("MnSubtId")
                End If
                If IsDBNull(Dreader("SubjectName")) = False Then
                    TxtSubName.Text = Dreader("SubjectName")
                End If
                If IsDBNull(Dreader("ShortName")) = False Then
                    TxtshortName.Text = Dreader("ShortName")
                End If
                If IsDBNull(Dreader("SubPhoto")) = False Then
                    LblPhotoshow.Text = "<div style='padding:5px; background-color:SILVER; float:left; margin:5px; height:auto; width:auto;font-family: Arial; font-size:small ;'><img src='/StudentImages/" & Dreader("SubPhoto") & "' border=1  /><br><a href='subjects.aspx?DI=" & Lblid.Text & "&Img=" & Dreader("SubPhoto") & "' onclick=return confirm('Are you sure you want to delete this record?')> Delete Photo </a> </div>"

                    LblPhoto.Text = Dreader("SubPhoto")
                End If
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
                    SaveToTable(LblPhoto.Text)

                Else
                    If LblPhoto.Text <> "" And LblPhoto.Text <> "NoImage.jpg" Then

                        DelteImageinSRV(LblPhoto.Text)

                    End If

                    ' Try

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

                    '  Try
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
                    ' originalimg.Save(Server.MapPath("/ImagesBigger/" & fileName), originalimg.RawFormat)
                    thumb.Save(Server.MapPath("~/StdImages/" & fileName), originalimg.RawFormat)

                    '    thumb.Save(Server.MapPath("~/main/StudentImages/" & fileName), originalimg.RawFormat)
                    SaveToTable(fileName)
                    ' msg = "Uploaded " & fileFld.FileName & " to " & Server.MapPath(upload_dir & upload_original & fileExt)
                    upload_ok = True

                    'Catch
                    '    LblMsg.Text = "Sorry, there was a problem saving the image."
                    'End Try
                    ' Housekeeping for the generated thumbnail
                    If Not thumb Is Nothing Then
                        thumb.Dispose()
                        thumb = Nothing
                    End If
                    'Catch
                    '    LblMsg.Text = "Sorry, that was not an image we could process."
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
            Dim StrInsert As String

            Dim Aid As Integer


            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("SubjectsMain", "MnSubtId")
                Lblid.Text = Aid
                StrInsert = "insert into SubjectsMain(MnSubtId, SLNO, SubjectName, SubPhoto,ShortName,ExamSub)" & _
               " Values(" & Aid & ",'" & Val(TXTSubSlno.Text) & "','" & obj.ClearUpperQMark(TxtSubName.Text) & "','" & filename & "','" & obj.ClearUpperQMark(TxtshortName.Text) & "'," & (LstSubtype.SelectedValue) & ")"


            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If


                StrInsert = "update SubjectsMain set SLNO=" & obj.ClearUpperQMark(TXTSubSlno.Text) & ",SubjectName='" & obj.ClearUpperQMark(TxtSubName.Text) & "',ExamSub=" & (LstSubtype.SelectedValue) & ",SubPhoto='" & filename & "',ShortName='" & obj.ClearUpperQMark(TxtshortName.Text) & "'"
                StrInsert = StrInsert + " Where MnSubtId=" & Val(Lblid.Text)


            End If

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                If Request.QueryString("Page") = "" Then
                    Response.Redirect("Main-Subject.aspx?page=1")
                Else
                    Response.Redirect("Main-Subject.aspx?page=" & Request.QueryString("Page"))
                End If


            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub

    Public Sub DelteImageinSRV(ByVal FileName As String)
        Try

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
End Class
