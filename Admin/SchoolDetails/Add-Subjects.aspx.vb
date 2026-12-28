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
Partial Class Admin_SchoolDetails_Add_Subjects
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
            IDSett = objBlogCodes.GetSubjects()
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
                obj.GetDataInDropDown_label(CmbMainSubjects, "SELECT  * FROM  SubjectsMain order by slno", "SubjectName", "MnSubtId", "Select")

                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then
                    If obj.Validate_DeleteSubject(Request.QueryString("Delete")) = True Then
                        obj.FireQuery("Delete from Subjects where SubjectId=" & Request.QueryString("Delete"))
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

            Dreader = obj.FatchDataFromTable("Select * from Subjects Where SubjectId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()
                CmbMainSubjects.SelectedValue = Dreader("MnSubjectID")
                If IsDBNull(Dreader("SLNO")) = False Then
                    TXTSubSlno.Text = Dreader("SLNO")
                End If
                If IsDBNull(Dreader("SubjectId")) = False Then
                    Lblid.Text = Dreader("SubjectId")
                End If
                If IsDBNull(Dreader("SubjectName")) = False Then
                    TxtSubName.Text = Dreader("SubjectName")
                End If
                If IsDBNull(Dreader("ShortName")) = False Then
                    TxtshortName.Text = Dreader("ShortName")
                End If



            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        SaveToTable()
    End Sub
    
    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim Aid As Integer
            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("Subjects", "SubjectId")
                Lblid.Text = Aid
                StrInsert = "insert into Subjects(MnSubjectID,SubjectId, SLNO, SubjectName, ShortName)" & _
               " Values(" & CmbMainSubjects.SelectedValue & "," & Aid & ",'" & Val(TXTSubSlno.Text) & "','" & obj.ClearUpperQMark(TxtSubName.Text) & "','" & obj.ClearUpperQMark(TxtshortName.Text) & "')"
            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If

                StrInsert = "update Subjects set SLNO=" & obj.ClearUpperQMark(TXTSubSlno.Text) & ",SubjectName='" & obj.ClearUpperQMark(TxtSubName.Text) & "',ShortName='" & obj.ClearUpperQMark(TxtshortName.Text) & "'"
                StrInsert = StrInsert + " Where SubjectId=" & Val(Lblid.Text)
            End If

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                If Request.QueryString("Page") = "" Then
                    Response.Redirect("Add-Subjects.aspx?page=1")
                Else
                    Response.Redirect("Add-subjects.aspx?page=" & Request.QueryString("Page"))
                End If
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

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

  

End Class
