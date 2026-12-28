Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MarksDetails_Exam_Define
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Sub GetDataInRepeater2(ByVal ClassId As Integer)
        Try
            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetAssignedSubjects(ClassId, YrId)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            objBlogCodes.CloseConnection()
            Repeater2.DataSource = PDSource
            Repeater2.DataBind()

        Catch ex As Exception

        End Try

    End Sub
    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by Slno", "ClassName", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                Application("Mode") = 0
                If Not Request.QueryString("Delete") = "" Then
                    obj.FireQuery("Delete from Marks where EXAMID=" & Request.QueryString("Delete"))
                    obj.FireQuery("Delete from EXAM where EXAMID=" & Request.QueryString("Delete"))

                End If
                GetAllClasses()
                GetDataInRepeater()
                If Not Request.QueryString("Edite") = "" Then
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If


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

            Dreader = obj.FatchDataFromTable("Select * from exam Where examId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()


                If IsDBNull(Dreader("examId")) = False Then
                    Lblid.Text = Dreader("examId")
                End If

                If IsDBNull(Dreader("GroupNo")) = False Then
                    TxtGroupNo.Text = Dreader("GroupNo")
                End If

                If IsDBNull(Dreader("ExamName")) = False Then
                    TxtExamName.Text = Dreader("ExamName")
                End If

                If IsDBNull(Dreader("MaxMarks")) = False Then
                    TxtMaxMarks.Text = Dreader("MaxMarks")
                End If

                If IsDBNull(Dreader("PassMarks")) = False Then
                    TxtMinMarks.Text = Dreader("PassMarks")
                End If
                If IsDBNull(Dreader("ClassId")) = False Then
                    LstClass.SelectedValue = Dreader("ClassId")
                    GetDataInRepeater2(LstClass.SelectedValue)
                End If
                If IsDBNull(Dreader("SubjectId")) = False Then
                    For Each ctr As Control In Repeater2.Items

                        If CType(ctr.FindControl("LlbId"), Label).Text = Dreader("SubjectId") Then
                            CType(ctr.FindControl("chkselect"), CheckBox).Checked = True
                            Exit For
                        End If
                    Next
                End If
                If IsDBNull(Dreader("aCTIVE")) = False Then
                    ChkActive.Checked = Dreader("ACTIVE")
                End If
                If IsDBNull(Dreader("show")) = False Then
                    Chkshow.Checked = Dreader("show")
                End If
                If IsDBNull(Dreader("ExamDt")) = False Then
                    TxtDate.Text = CDate(Dreader("ExamDt")).ToString("dd-MMM-yyyy")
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
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            Dim NoOFRows As Integer = 50
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetAllExams(YrId)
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
    Public Sub SaveToTable(ByVal subid As String, ByVal Yrid As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, Pnull As String

            Dim Aid As Integer
            LblMsg.Text = ""
            Pnull = "NULL"
            Dim active, show As Integer
            If ChkActive.Checked = True Then
                active = 1
            Else
                active = 0
            End If
            If Chkshow.Checked = True Then
                show = 1
            Else
                show = 0
            End If
            Aid = obj.GetMaxID("Exam", "ExamId")

            If Application("Mode") = 0 Then
                Lblid.Text = Aid
                StrInsert = "insert into Exam(Yrid,ClassId, SubjectId, ExamId,GroupNo,ExamName,MaxMarks,PassMarks,Active,Show,ExamDt)" & _
                           " Values(" & Yrid & "," & LstClass.SelectedValue & "," & Val(subid) & "," & Aid & "," & TxtGroupNo.Text & ",'" & TxtExamName.Text & "'," & Val(TxtMaxMarks.Text) & "," & Val(TxtMinMarks.Text) & "," & active & "," & show & "," & IIf(TxtDate.Text = "", "NULL", "'" & TxtDate.Text & "'") & ")"
            Else
                StrInsert = "update Exam set ClassId=" & LstClass.SelectedValue & ", SubjectId=" & Val(subid) & ",GroupNo=" & TxtGroupNo.Text & ",ExamName='" & TxtExamName.Text & "',MaxMarks=" & Val(TxtMaxMarks.Text) & ",PassMarks=" & Val(TxtMinMarks.Text) & ",ACTIVE=" & active & ",SHOW=" & show & ",ExamDt=" & IIf(TxtDate.Text = "", "NULL", "'" & TxtDate.Text & "'") & "  where examid=" & Val(Lblid.Text)

            End If
            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                ' LblMsg.Text = Lblid.Text
            Catch ex As Exception
                LblMsg.Text = ex.ToString & " <BR><BR>" & StrInsert
            End Try
            Try
                obj.CloseConnection()
                obj = Nothing
            Catch ex As Exception

            End Try

        Catch ex As Exception

        End Try
    End Sub



    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try

            Dim obj As New clsCommon()
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            For Each ctr As Control In Repeater2.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text, YrId)
                End If
            Next
            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing
            Response.Redirect("Exam-Define.aspx")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        If LstClass.SelectedIndex > 0 Then
            GetDataInRepeater2(LstClass.SelectedValue)
        End If
    End Sub
End Class

