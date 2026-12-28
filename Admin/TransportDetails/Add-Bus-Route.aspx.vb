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
Partial Class Admin_TransportDetails_Add_Buss_Route
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Private counter1 As Integer = 0
    Public Shared Pg As Integer
    Public Shared cnt As Integer

    Const Lx As Integer = 200  ' max width for thumbnails
    Const Ly As Integer = 300  ' max height for thumbnails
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                Application("Mode") = 0

                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    If Not Request.QueryString("Img") = "" Then
                        ' obj.FireQuery("Delete from PhotoMst where PHoto='" & Request.QueryString("Img") & "'")
                        If UCase(Request.QueryString("IMG")) <> UCase("Noimage.gif") Then
                            obj.FireQuery("update BusrouteMst set mainmapImage='Noimage.gif' where BusrouteID=" & Request.QueryString("Edite"))
                            DelteImageinSRV(Request.QueryString("IMG"))
                        End If
                    End If
                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then
                    If obj.Validate_DeleteRoute(Request.QueryString("Delete")) = True Then
                        DelteImageinSRV(Request.QueryString("IMG"))
                        obj.FireQuery("Delete from BusrouteMst where BusrouteID=" & Request.QueryString("Delete"))
                    Else
                        LblMsg.Text = "Route has some Stands can not be deleted"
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

            Dreader = obj.FatchDataFromTable("Select * from BusrouteMst Where BusrouteID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("BusRouteNO")) = False Then
                    txtrouteNo.Text = Dreader("BusRouteNO")
                End If
                If IsDBNull(Dreader("BusrouteID")) = False Then
                    Lblid.Text = Dreader("BusrouteID")
                End If
                If IsDBNull(Dreader("RouteDescription")) = False Then
                    TXTrouteDesc.Text = Dreader("RouteDescription")
                End If
                If IsDBNull(Dreader("MorningBusTiming")) = False Then
                    TXTDepart.Text = Dreader("MorningBusTiming")
                End If
                If IsDBNull(Dreader("AfternoonBusTiming")) = False Then
                    Txtarrive.Text = Dreader("AfternoonBusTiming")
                End If
                If IsDBNull(Dreader("DriverName")) = False Then
                    TxtDrivername.Text = Dreader("DriverName")
                End If
                If IsDBNull(Dreader("DriverConactNO")) = False Then
                    TxtDriverMob.Text = Dreader("DriverConactNO")
                End If
                If IsDBNull(Dreader("mainmapImage")) = False Then
                    LblPhotoshow.Text = "<center><div style='padding:5px; background-color:SILVER;margin:5px; height:auto; width:auto;font-family: Arial; font-size:small ;'><img src='/RouteImages/" & Dreader("mainmapImage") & "' border=1  /><br><a href='Add-Bus-Route.aspx?Edite=" & Lblid.Text & "&Img=" & Dreader("mainmapImage") & "' onclick=return confirm('Are you sure you want to delete this record?')> Delete Location Image </a> </div></center>"
                    LblPhoto.Text = Dreader("mainmapImage")
                End If
                If IsDBNull(Dreader("RouteInchargeName")) = False Then
                    TxtRouteIncharge.Text = Dreader("RouteInchargeName")
                End If
                If IsDBNull(Dreader("RouteInchargeMob")) = False Then
                    TxtRouteInchargeMOb.Text = Dreader("RouteInchargeMob")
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
        Dim NoOFRows As Integer = 10
        Dim NoOfCounter As Integer = 6
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear
        IDSett = objBlogCodes.GetRoute(YrId)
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
                        LblPhoto.Text = "NoImage.gif"

                    End If
                    SaveToTable(LblPhoto.Text)

                Else
                    If LblPhoto.Text <> "" And LblPhoto.Text <> "NoImage.gif" Then

                        DelteImageinSRV(LblPhoto.Text)

                    End If

                    Try

                        originalimg = System.Drawing.Image.FromStream(fileFld.InputStream)
                        'work out the width/height for the thumbnail. Preserve aspect ratio and honour max width/height
                        'Note: if the original is smaller than the thumbnail size it will be scaled up
                        If (originalimg.Width / Lx) > (originalimg.Width / Ly) Then
                            l2 = originalimg.Width
                            newWidth = Lx
                            newHeight = originalimg.Height * (Lx / l2)
                            If newHeight > Ly Then
                                newWidth = newWidth * (Ly / newHeight)
                                newHeight = Ly
                            End If
                        Else
                            l2 = originalimg.Height
                            newHeight = Ly
                            newWidth = originalimg.Width * (Ly / l2)
                            If newWidth > Lx Then
                                newHeight = newHeight * (Lx / newWidth)
                                newWidth = Lx
                            End If
                        End If

                        Dim thumb As New Bitmap(newWidth, newHeight)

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





                        Try
                            fileExt = System.IO.Path.GetExtension(fileFld.FileName).ToLower()
                            fileName = System.IO.Path.GetFileNameWithoutExtension(fileFld.FileName).ToLower()

                            fileName = "RImg"
                            fileName = fileName & Date.Now.Month
                            fileName = fileName & Date.Now.Day
                            fileName = fileName & Date.Now.Hour
                            fileName = fileName & Date.Now.Minute
                            fileName = fileName & Date.Now.Second
                            fileName = fileName & Date.Now.Millisecond
                            fileName = fileName & fileExt
                            ' LblMsg.Text = fileName
                            ' originalimg.Save(Server.MapPath("/ImagesBigger/" & fileName), originalimg.RawFormat)

                            thumb.Save(Server.MapPath("~/RouteImages/" & fileName), originalimg.RawFormat)
                            SaveToTable(fileName)
                            ' msg = "Uploaded " & fileFld.FileName & " to " & Server.MapPath(upload_dir & upload_original & fileExt)
                            upload_ok = True
                            Response.Redirect("Add-Bus-Route.aspx")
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
    Public Sub SaveToTable(ByVal filename As String)
        Try
            Dim obj As New clsCommon()
            Dim StrInsert As String

            Dim Aid As Integer
            Dim gender As Integer
            If Application("Mode") = 0 Then
                LblMsg.Text = ""
                Aid = obj.GetMaxID("BusrouteMst", "BusrouteID")
                Lblid.Text = Aid
                StrInsert = "insert into BusrouteMst( BusrouteID, BusRouteNO, RouteDescription, MorningBusTiming, AfternoonBusTiming, DriverName, DriverConactNO, mainmapImage,RouteInchargeName,RouteInchargeMob"
                StrInsert = StrInsert + ")"
                StrInsert = StrInsert + " Values(" & Aid & ",'" & txtrouteNo.Text & "','" & obj.ClearUpperQMark(TXTrouteDesc.Text) & "','" & obj.ClearUpperQMark(TXTDepart.Text) & "','" & obj.ClearUpperQMark(Txtarrive.Text) & "','" & obj.ClearUpperQMark(TxtDrivername.Text) & "','" & obj.ClearUpperQMark(TxtDriverMob.Text) & "','" & filename & "','" & obj.ClearUpperQMark(TxtRouteIncharge.Text) & "','" & obj.ClearUpperQMark(TxtRouteInchargeMOb.Text) & "')"
            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update BusrouteMst set BusRouteNO='" & txtrouteNo.Text & "', RouteDescription='" & obj.ClearUpperQMark(TXTrouteDesc.Text) & "', MorningBusTiming='" & obj.ClearUpperQMark(TXTDepart.Text) & "', AfternoonBusTiming='" & obj.ClearUpperQMark(Txtarrive.Text) & "', DriverName='" & obj.ClearUpperQMark(TxtDrivername.Text) & "', DriverConactNO='" & obj.ClearUpperQMark(TxtDriverMob.Text) & "', mainmapImage='" & filename & "',RouteInchargeName='" & obj.ClearUpperQMark(TxtRouteIncharge.Text) & "', RouteInchargeMob='" & obj.ClearUpperQMark(TxtRouteInchargeMOb.Text) & "'"
                StrInsert = StrInsert + " Where BusrouteID=" & Val(Lblid.Text)
            End If
            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                Response.Redirect("Add-Bus-Route.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub
    Public Sub DelteImageinSRV(ByVal FileName As String)
        Try
            'Lblmsg.Text = MapPath("..\..") & "\ImageGalary\Thumb\" & FileName
            Dim TheFile As FileInfo = New FileInfo(MapPath("..\..\..") & "\RouteImages\" & FileName)
            If TheFile.Exists Then
                File.Delete(MapPath("..\..\..") & "\RouteImages\" & FileName)
            Else

                Throw New FileNotFoundException()
            End If

        Catch ex As FileNotFoundException

            LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("..\..\..") & "\RouteImages\" & FileName
        Catch ex As Exception

            LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("..\..\..") & "\RouteImages\" & FileName
        End Try

    End Sub

End Class
