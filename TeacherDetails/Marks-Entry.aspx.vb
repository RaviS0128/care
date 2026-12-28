Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class TeacherDetails_Marks_Entry
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public EntryType As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        If IsPostBack <> True Then

            Application("Mode") = 0

            GetAllClasses()
          
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId, TeacherId As Integer
            YrId = obj.GetActiveAcadmicYear
            TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
            'obj.GetDataInDropDown(LstClass, "SELECT distinct (ClassId), Class FROM TeacherClass where  TeacherID=" & TeacherId & " AND (Yrid = " & YrId & ") order by ClassId", "CLass", "CLassID")
            obj.GetDataInDropDown(LstClass, "SELECT Distinct Subject_Class_Teacher_Relation.CLassID,(Class_Name +' '+ Section) as Class  FROM Subject_Class_Teacher_Relation INNER JOIN Class ON Subject_Class_Teacher_Relation.CLassID = Class.CLassID and Subject_Class_Teacher_Relation.Yrid = Class.YrId where TeacherId=" & TeacherId & "", "Class", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            Dim TeacherId As Integer
            Dim obj As New clsCommon()
            If LstClass.SelectedIndex > 0 Then
                TeacherId = obj.GetTeachersField("SId", User.Identity.Name)

                GetAssignedSubjects(TeacherId, LstClass.SelectedValue)

            Else
                LstSubject.Items.Clear()
            End If

            obj.CloseConnection()
            obj = Nothing
            clearAll()

        Catch ex As Exception

        End Try
    End Sub
    'Public Sub GetAssignedSubjects_ToClass(ByVal ClassId As Integer)
    '    Dim obj As New clsCommon()
    '    Dim QueryString As String
    '    Dim YrId As Integer
    '    YrId = obj.GetActiveAcadmicYear
    '    QueryString = "SELECT Subjects.SLNO, Subjects.SubjectName,SubjectRelateClass.Yrid,SubjectRelateClass.SubjectId,SubjectRelateClass.ClassId FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where SubjectRelateClass.ClassId=" & ClassId & " and SubjectRelateClass.Yrid =" & YrId & " order by Subjects.SubjectName"

    '    obj.GetDataInDropDown(LstSubject, QueryString, "SubjectName", "SubjectId")
    '    obj.CloseConnection()
    '    obj = Nothing
    'End Sub
    Public Sub GetAssignedSubjects(ByVal TeacherId As Integer, ByVal ClassId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            'obj.GetDataInDropDown(LstSubject, "Select distinct SubjectName,SubjectId FROM TeacherClass where Yrid=" & YrId & " and TeacherId=" & TeacherId & " and ClassId=" & ClassId, "SubjectName", "SubjectId")
            obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName as SubjectName ,Subject_Class_Teacher_Relation.SubjectId as SubjectId  FROM Subject_Class_Teacher_Relation INNER JOIN Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId where  ClassId=" & ClassId & "and TeacherId = " & TeacherId & "", "SubjectName", "SubjectId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Try

            Dim YrId As Integer
            Dim objBlogCodes As New clsCommon()
            Dim strDelete As String
            Dim Marks As String
            If LstExam.SelectedIndex > 0 Then
                YrId = objBlogCodes.GetActiveAcadmicYear
                'Try
                strDelete = "Delete from marks where ExamId=" & LstExam.SelectedValue
                objBlogCodes.FireQuery(strDelete)
                If TxtDate.Text <> "" Then
                    strDelete = "update exam set ExamDt='" & TxtDate.Text & "' where examid =" & LstExam.SelectedValue & " and YrId=" & YrId
                    objBlogCodes.FireQuery(strDelete)
                End If
                For Each ctr As Control In Repeater2.Items
                    If CType(ctr.FindControl("TxtMarks"), TextBox).Text <> "" Then
                        Marks = objBlogCodes.RemoveUpperQMark(CType(ctr.FindControl("TxtMarks"), TextBox).Text)
                    Else
                        Marks = "0"
                    End If
                    saveToTable(Val(CType(ctr.FindControl("LlbStId"), Label).Text), Marks)

                Next
            End If
            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing
            ' Response.Redirect("MarksEntry.aspx")

            'Catch ex As Exception
            '    LblMsg.Text = ex.ToString & " <br><br><br>" & strDelete
            ' End Try

        Catch ex As Exception

        End Try
    End Sub
    Public Sub saveToTable(ByVal StId As Integer, ByVal Marks As String)
        Try

            Dim StrInsert As String
            Dim Aid As Integer
            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            StrInsert = "insert into marks(YrId,STID,ExamId,Mark) values(" & YrId & "," & StId & "," & LstExam.SelectedValue & ",'" & Marks & "')"
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing

            'Catch ex As Exception
            '    LblMsg.Text = ex.ToString & " <br><br><br>" & StrInsert
            'End Try
            Try
                obj.CloseConnection()
                obj = Nothing
            Catch ex As Exception

            End Try

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub LstSubject_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstSubject.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                GetAssignedExamsToClassAndSubject(LstClass.SelectedValue)
            Else
                LstExam.Items.Clear()
            End If
            Repeater2.DataSource = Nothing
            Repeater2.DataBind()
            clearAll()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedExamsToClassAndSubject(ByVal ClassId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim QueryString As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            QueryString = "SELECT * from Exam where ClassId=" & ClassId & " and Yrid =" & YrId & " and SubjectId=" & LstSubject.SelectedValue & " order by GroupNo"
            obj.GetDataInDropDown(LstExam, QueryString, "ExamName", "ExamId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try

            If LstExam.SelectedIndex > 0 Then
                Dim objBlogCodes As New clsCommon()
                LBLExamActive.Text = Val(objBlogCodes.GetExamActiveUnactive(LstExam.SelectedValue))
                GetDataInRepeater2(Val(LstClass.SelectedValue))
                GetMaxAndMin()
                objBlogCodes.CloseConnection()
                objBlogCodes = Nothing
            End If
            LblMsg.Text = " "

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater2(ByVal classid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetStudentsAndMarks(LstExam.SelectedValue, LstClass.SelectedValue)
            EntryType = 1
            If IDSett.Tables(0).Rows.Count <= 0 Then
                IDSett = objBlogCodes.GetStudentsOfclass(YrId, classid)
                EntryType = 2
            End If
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            Repeater2.DataSource = PDSource
            Repeater2.DataBind()

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub Repeater2_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater2.ItemDataBound
        Try

            Dim Marks As TextBox = DirectCast(e.Item.FindControl("TxtMarks"), TextBox)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            If EntryType = 1 Then
                Marks.Text = rv.Row("Mark").ToString
            End If

            If Val(LBLExamActive.Text) = 1 Then
                Marks.Enabled = True
                Marks.BackColor = Drawing.Color.White

            Else
                Marks.Enabled = False
                Marks.BackColor = Drawing.Color.WhiteSmoke
            End If

        Catch ex As Exception

        End Try

    End Sub
    Public Sub GetMaxAndMin()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from Exam Where ExamId=" & Val(LstExam.SelectedValue))

            While Dreader.Read()
                If IsDBNull(Dreader("MaxMarks")) = False Then
                    LblMM.Text = Dreader("MaxMarks")
                    txtMM.Text = Dreader("MaxMarks")
                    LblPM.Text = Dreader("PassMarks")
                    TxtDate.Text = IIf(IsDBNull(Dreader("ExamDt")), "", Dreader("ExamDt"))
                End If
            End While

        Catch ex As Exception

        End Try

    End Sub




    Protected Sub LstExam_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstExam.SelectedIndexChanged
        clearAll()
    End Sub
    Public Sub clearAll()
        Repeater2.DataSource = Nothing
        Repeater2.DataBind()
        LblMsg.Text = " "
    End Sub

    Protected Sub SaveButton0_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton0.Click
        Try

            Dim objBlogCodes As New clsCommon()
            Dim strDelete As String
            If LstExam.SelectedIndex > 0 Then
                Try
                    strDelete = "delete from marks where ExamId=" & LstExam.SelectedValue
                    objBlogCodes.FireQuery(strDelete)
                    LblMsg.Text = "Marks are Deleted" & strDelete
                Catch ex As Exception
                    LblMsg.Text = ex.ToString
                End Try
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
