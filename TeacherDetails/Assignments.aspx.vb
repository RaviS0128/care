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
Partial Class TeacherDetails_Assignments
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Dim fileExt As String
    Dim fileName As String    ' used to store the file extension (saves finding it mulitple times)
    Dim fileFld As HttpPostedFile   ' used to grab the file upload from the form
    Public Const upload_max_size As Integer = 5000
    Public Sub GetAllSender()
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown(LstTeacher, "Select * FROM Teachers where LoginID='" & User.Identity.Name & "' order by Slno", "Name", "SId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Try

        Dim obj As New clsCommon()
        If IsPostBack <> True Then

            Application("Mode") = 0
            TxtDate.Text = Date.Today.ToString("dd-MMM-yyyy")
            GetAllSender()
            LstTeacher.SelectedIndex = 1
            GetAssignedClass(LstTeacher.SelectedValue)


            If Not Request.QueryString("Edite") = "" Then ' normal mode
                Application("Mode") = 1
                GetTitleDetails(Request.QueryString("Edite"))
            End If

            If Not Request.QueryString("Delete") = "" Then

                obj.FireQuery("Delete from Assignment where assignId=" & Request.QueryString("Delete"))

            End If
            GetDataInRepeater()



        End If
        obj.CloseConnection()
        obj = Nothing

        ' Catch ex As Exception

        ' End Try
    End Sub

    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from Assignment Where assignId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()
                If IsDBNull(Dreader("assignId")) = False Then
                    Lblid.Text = Dreader("assignId")
                End If
                If IsDBNull(Dreader("assignmentby")) = False Then
                    LstTeacher.SelectedValue = Dreader("assignmentby")
                    'GetAssignedClass(LstTeacher.SelectedValue)
                End If
                If IsDBNull(Dreader("classId")) = False Then
                    LstClass.SelectedValue = Dreader("classId")
                    ' GetAssignedSubjects(LstTeacher.SelectedValue, LstClass.SelectedValue)
                End If
                If IsDBNull(Dreader("SubjectId")) = False Then
                    LstSubject.SelectedValue = (Dreader("SubjectId"))
                End If
                If IsDBNull(Dreader("Date")) = False Then
                    TxtDate.Text = Dreader("Date")
                End If
                If IsDBNull(Dreader("Title")) = False Then
                    TxtTitle.Text = Dreader("Title")
                End If
                If IsDBNull(Dreader("Assignment")) = False Then
                    txtThought.Content = Dreader("Assignment")
                End If
                If IsDBNull(Dreader("Isnew")) = False Then
                    If Val(Dreader("Isnew")) = 1 Then
                        CHKShowAlert.Checked = True
                    Else
                        CHKShowAlert.Checked = False
                    End If
                End If
                If IsDBNull(Dreader("AssignmentFile")) = False Then
                    LBLFileName.Text = Dreader("AssignmentFile")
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
            Dim NoOFRows As Integer = 100
            Dim NoOfCounter As Integer = 6
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetAssignmentsBy_Teacher(YrId, LstTeacher.SelectedValue)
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

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Upload()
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
                    SaveToTable(LBLFileName.Text)
                    Response.Redirect("Assignments.aspx")

                Else
                    Try
                        fileExt = System.IO.Path.GetExtension(fileFld.FileName).ToLower()
                        fileName = System.IO.Path.GetFileNameWithoutExtension(fileFld.FileName).ToLower()

                        fileName = "Assignment_"
                        fileName = fileName & Date.Now.Month
                        fileName = fileName & Date.Now.Day
                        fileName = fileName & Date.Now.Hour
                        fileName = fileName & Date.Now.Minute
                        fileName = fileName & Date.Now.Second
                        fileName = fileName & Date.Now.Millisecond
                        fileName = fileName & fileExt
                        LblMsg.Text = fileName
                        FUForDownload.SaveAs(Server.MapPath("~\DownLoadData\" & fileName))
                        SaveToTable(fileName)
                        If Not IsNothing(Request.QueryString("Page")) Then
                            curPage = Convert.ToInt32(Request.QueryString("Page"))
                            Response.Redirect("Assignments.aspx?Page=" & curPage)
                        Else
                            Response.Redirect("Assignments.aspx?Page=1")
                        End If
                    Catch ex As Exception
                        LblMsg.Text = "Sorry, there was a problem saving the File.<br>" & ex.ToString
                    End Try

                End If


            End If

        Catch ex As Exception

        End Try
    End Sub


    Public Sub SaveToTable(ByVal Filename As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim A As Integer
            Dim Aid As Integer
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            If CHKShowAlert.Checked = True Then
                A = 1
            Else
                A = 0
            End If
            If Application("Mode") = 0 Then
                LblMsg.Text = ""
                Aid = obj.GetMaxID("Assignment", "assignId")
                Lblid.Text = Aid
                StrInsert = "insert into Assignment(YrId,assignId, assignmentby, classId, SubjectId, Date, Title, Assignment,Isnew,AssignmentFile )" & _
               " Values(" & YrId & "," & Aid & "," & LstTeacher.SelectedValue & "," & LstClass.SelectedValue & "," & LstSubject.SelectedValue & ",'" & TxtDate.Text & "','" & obj.ClearUpperQMark(TxtTitle.Text) & "','" & obj.ClearUpperQMark(txtThought.Content) & "'," & A & ",'" & Filename & "')"
            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update Assignment set assignmentby=" & LstTeacher.SelectedValue & ",classId=" & LstClass.SelectedValue & ",SubjectId=" & LstSubject.SelectedValue & ",Date='" & TxtDate.Text & "',Title='" & obj.ClearUpperQMark(TxtTitle.Text) & "',Assignment='" & obj.ClearUpperQMark(txtThought.Content) & "', Isnew=" & A
                StrInsert = StrInsert + " Where assignId=" & Val(Lblid.Text)
            End If
            Try
                obj.FireQuery(StrInsert)
                'LblMsg.Text = StrInsert





            Catch ex As Exception
                LblMsg.Text = ex.ToString & "<br>" & StrInsert
            End Try

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedClass(ByVal TeacherId As Integer)
        '   Try

        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstClass, "SELECT Distinct Subject_Class_Teacher_Relation.CLassID,(Class_Name +' '+ Section) as Class  FROM Subject_Class_Teacher_Relation INNER JOIN Class ON Subject_Class_Teacher_Relation.CLassID = Class.CLassID and Subject_Class_Teacher_Relation.Yrid = Class.YrId where TeacherId=" & TeacherId & "", "Class", "CLassID")
        'obj.GetDataInDropDown(LstClass, "Select CLassID ,(Class_Name +' '+ Section) as Class FROM class where yrid=" & YrId & "  order by slno", "class", "CLassID")
        '   obj.GetDataInDropDown(LstClass, "select Distinct Class , ClassId  FROM TeacherClass where yrid=" & YrId & " and TeacherId=" & TeacherId, "class", "ClassId")
        obj.CloseConnection()
        obj = Nothing

        ' Catch ex As Exception

        ' End Try
    End Sub
    Protected Sub LstTeacher_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstTeacher.SelectedIndexChanged

        If LstTeacher.SelectedIndex > 0 Then
            GetAssignedClass(LstTeacher.SelectedValue)
        Else
            LstClass.Items.Clear()
        End If
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 And LstTeacher.SelectedIndex > 0 Then
            GetAssignedSubjects(LstTeacher.SelectedValue, LstClass.SelectedValue)
        Else
            LstSubject.Items.Clear()
        End If
    End Sub
    Public Sub GetAssignedSubjects(ByVal TeacherId As Integer, ByVal ClassId As Integer)
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        'obj.GetDataInDropDown(LstSubject, "Select distinct SubjectName,SubjectId FROM TeacherClass where Yrid=" & YrId & " and TeacherId=" & TeacherId & " and ClassId=" & ClassId, "SubjectName", "SubjectId")
        obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName as SubjectName ,Subject_Class_Teacher_Relation.SubjectId as SubjectId  FROM Subject_Class_Teacher_Relation INNER JOIN Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId where ClassId=" & ClassId & "and TeacherId = " & TeacherId & "", "SubjectName", "SubjectId")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Function GetFormatDate(ByVal strdate As String) As System.String
        Try
            If IsNothing(strdate) = True Then
                Return ""
            Else
                Return Convert.ToDateTime(strdate).ToString("dd,MMM yyyy")

            End If
        Catch ex As Exception
            Return ex.Message.ToString()
        End Try
    End Function
End Class
