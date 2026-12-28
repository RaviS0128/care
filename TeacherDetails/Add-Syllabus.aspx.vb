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
Partial Class Admin_AcadmicDetails_Add_Syllabus
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Dim fileExt As String
    Dim fileName As String    ' used to store the file extension (saves finding it mulitple times)
    Dim fileFld As HttpPostedFile   ' used to grab the file upload from the form
    Public Const upload_max_size As Integer = 5000
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Try

        Dim obj As New clsCommon()
        If IsPostBack <> True Then
            Application("Mode") = 0

            If Not Request.QueryString("Edite") = "" Then ' normal mode
                Application("Mode") = 1
                GetTitleDetails(Request.QueryString("Edite"))
            End If
            If Not Request.QueryString("Delete") = "" Then
                obj.FireQuery("Delete from Syllabus where SyllabusID=" & Request.QueryString("Delete"))
                If Request.QueryString("File") <> "" Then
                    DelteImageinSRV(Request.QueryString("File"))
                End If
            End If
            GetDataInRepeater()
            GetAllClasses()
        End If
        obj.CloseConnection()
        obj = Nothing

        '  Catch ex As Exception

        '  End Try
    End Sub
    Public Sub GetAllClasses()
        'Try

        Dim obj As New clsCommon()
        Dim Yrid, TeacherId As Integer
        Yrid = obj.GetActiveAcadmicYear
        '  obj.GetDataInDropDown(LstTeacher, "Select SId,(FirstName +' '+ LastName)as PName FROM Teachers order by FirstName", "PName", "SId")
        TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
        obj.GetDataInDropDown(LstClass, "SELECT Distinct Subject_Class_Teacher_Relation.CLassID,(Class_Name +' '+ Section) as Class  FROM Subject_Class_Teacher_Relation INNER JOIN Class ON Subject_Class_Teacher_Relation.CLassID = Class.CLassID and Subject_Class_Teacher_Relation.Yrid = Class.YrId where TeacherId=" & TeacherId & "", "Class", "CLassID")
        'obj.GetDataInDropDown(LstSubject, "Select SubjectName,MnSubtId FROM SubjectsMain  ", "SubjectName", "MnSubtId")
        '///modified by ravi 24 may
        'obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName,SubjectRelateClass.SubjectId FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where SubjectRelateClass.ClassId=" & LstClass.SelectedValue & " ", "SubjectName", "MnSubtId")
        'obj.GetDataInDropDown(LstTerm, "Select term,tid FROM TermMst ", "term", "tid")
        obj.CloseConnection()
        obj = Nothing

        '  Catch ex As Exception

        ' End Try
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetAssignedSubjects(LstClass.SelectedValue)
        Else
            LstSubject.Items.Clear()
        End If
    End Sub
    Public Sub GetAssignedSubjects(ByVal ClassId As Integer)
        Dim obj As New clsCommon()
        Dim YrId, TeacherId As Integer
        YrId = obj.GetActiveAcadmicYear
        TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
        obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName as SubjectName ,Subject_Class_Teacher_Relation.SubjectId as SubjectId  FROM Subject_Class_Teacher_Relation INNER JOIN Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId where ClassId=" & ClassId & "and TeacherId = " & TeacherId & "", "SubjectName", "SubjectId")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from Syllabus Where SyllabusID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()
                If IsDBNull(Dreader("SyllabusID")) = False Then
                    Lblid.Text = Dreader("SyllabusID")
                End If
                'If IsDBNull(Dreader("SyllabusTxt")) = False Then
                '    txtMessage.Content = Dreader("SyllabusTxt")
                'End If

                If IsDBNull(Dreader("ClassId")) = False Then
                    LstClass.SelectedValue = Dreader("ClassId")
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
            Dim NoOfCounter As Integer = 6
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetSyllabus(YrId)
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
    Public Sub SaveToTable(ByVal Filename As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim Active, T, P, S As Integer
            Dim Aid As Integer
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            If Application("Mode") = 0 Then
                LblMsg.Text = ""
                Aid = obj.GetMaxID("Syllabus", "SyllabusID")
                Lblid.Text = Aid
                StrInsert = "insert into Syllabus(YrId,SyllabusID, ClassId, SyllabusTxt,SubjectID,tid)" & _
               " Values(" & YrId & "," & Aid & "," & LstClass.SelectedValue & ",'" & Filename & "'," & LstSubject.SelectedValue & "," & LstTerm.SelectedValue & ")"

            ElseIf Application("Mode") = 1 Then

            End If
            Try
                obj.FireQuery(StrInsert)

            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub

    Sub Upload()
        Try

            Dim curPage As Integer
            Randomize() ' used to help the cache-busting on the preview images


            If LCase(Request.ServerVariables("REQUEST_METHOD")) = "post" Then
                fileFld = Request.Files(0)  ' get the first file uploaded from the form (note:- you can use this to itterate through more than one image)

                If fileFld.ContentLength > upload_max_size * 1024 Then
                    LblMsg.Text = "Sorry, the File must be less than " & upload_max_size & "Kb"
                ElseIf fileFld.ContentLength = 0 Then
                    LblMsg.Text = "No Attachment"
                Else

                    Try
                        fileExt = System.IO.Path.GetExtension(fileFld.FileName).ToLower()
                        fileName = System.IO.Path.GetFileNameWithoutExtension(fileFld.FileName).ToLower()

                        fileName = "Syll_"
                        fileName = fileName & Date.Now.Month
                        fileName = fileName & Date.Now.Day
                        fileName = fileName & Date.Now.Hour
                        fileName = fileName & Date.Now.Minute
                        fileName = fileName & Date.Now.Second
                        fileName = fileName & Date.Now.Millisecond
                        fileName = fileName & fileExt
                        FUForDownload.SaveAs(Server.MapPath("~/DownLoadData/" & fileName))
                        SaveToTable(fileName)
                        If Not IsNothing(Request.QueryString("Page")) Then
                            curPage = Convert.ToInt32(Request.QueryString("Page"))
                            Response.Redirect("Add-Syllabus.aspx?Page=" & curPage)
                        Else
                            Response.Redirect("Add-Syllabus.aspx?Page=1")
                        End If
                    Catch ex As Exception
                        LblMsg.Text = "Sorry, there was a problem saving the file. <br>" & ex.ToString
                    End Try

                End If


            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub DelteImageinSRV(ByVal FileName As String)
        Try
            'Lblmsg.Text = MapPath("..\..") & "\ImageGalary\Thumb\" & FileName
            Dim TheFile As FileInfo = New FileInfo(MapPath("~") & "\DownLoadData\" & FileName)
            If TheFile.Exists Then
                File.Delete(MapPath("~") & "\DownLoadData\" & FileName)
            Else

                Throw New FileNotFoundException()
            End If

        Catch ex As FileNotFoundException

            LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("~") & "\DownLoadData\" & FileName
        Catch ex As Exception

            LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("~") & "\DownLoadData\" & FileName
        End Try

    End Sub


    Protected Sub LstSubject_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstSubject.SelectedIndexChanged
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        If LstSubject.SelectedIndex > 0 Then
            obj.GetDataInDropDown(LstTerm, "Select term,tid FROM TermMst ", "term", "tid")
        Else
            LstTerm.Items.Clear()
        End If
    End Sub
End Class
