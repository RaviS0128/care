Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MarksDetails_Subject_Assing_To_Students
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then

                Application("Mode") = 0

                GetAllClasses()
                If Not Request.QueryString("Delete") = "" Then
                    obj.FireQuery("Delete from Rute_Relation where ID=" & Request.QueryString("Delete"))
                End If

            End If
            obj.CloseConnection()
            obj = Nothing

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



    Public Sub GetDataInRPTCLass(ByVal classid As Integer)
        Try

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear

        IDSett = objBlogCodes.GetStudentsOfclass(YrId, classid)
        '  cnt = IDSett.Tables(0).Rows.Count
        Dim DView As DataView
        DView = New DataView(IDSett.Tables(0))
        Dim PDSource As New PagedDataSource()
        PDSource.DataSource = DView
        PDSource.AllowPaging = True
        PDSource.PageSize = 100
        'PDSource.CurrentPageIndex = Pg
        objBlogCodes.CloseConnection()
        RPTCLass.DataSource = PDSource
            RPTCLass.DataBind()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetDataInRepeater(ByVal classid As Integer)
        Try
            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetAssignedSubjects(classid, YrId)

            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100

            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub


    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex >= 0 Then
            GetDataInRPTCLass((LstClass.SelectedValue))
            GetDataInRepeater((LstClass.SelectedValue))

        End If
    End Sub




    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try

            Dim SubId, StId As Integer

            For Each ctr As Control In RPTCLass.Items
                If CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True Then 'Student
                    Delete_Previous(CType(ctr.FindControl("LlbId"), Label).Text)
                    For Each ctr1 As Control In Repeater1.Items
                        If CType(ctr1.FindControl("chkselect"), CheckBox).Checked = True Then 'Subject
                            SubId = CType(ctr1.FindControl("LlbId"), Label).Text
                            StId = CType(ctr.FindControl("LlbId"), Label).Text
                            SaveToTable(SubId, StId)
                        End If
                    Next
                End If
            Next

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal SubId As Integer, ByVal StId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Dim Aid As Integer
            LblMsg.Text = ""
            'Aid = obj.GetMaxID("SubjectsAssignedStudent", "ID")
            StrInsert = "insert into SubjectsAssignedStudent(Yrid, StID, SubjectID) "
            StrInsert = StrInsert + " Values(" & YrId & "," & StId & "," & SubId & ")"
            Try
                obj.FireQuery(StrInsert)
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub
    Public Sub Delete_Previous(ByVal StId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Try
                obj.FireQuery("Delete from SubjectsAssignedStudent where StID=" & StId & " and Yrid=" & YrId)
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsaveshow_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsaveshow.Click
        Try

            Dim SubId, StId As Integer

            For Each ctr As Control In RPTCLass.Items
                If CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True Then 'Student
                    LBlTitle.Text = CType(ctr.FindControl("Label1"), Label).Text
                    GetDataInRepeaterStudent(CType(ctr.FindControl("LlbId"), Label).Text)
                End If
            Next

        Catch ex As Exception

        End Try
    End Sub


    Public Sub GetDataInRepeaterStudent(ByVal StudentID As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            Dim NoOFRows As Integer = 50
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetAssignedSubjectsToStudent(LstClass.SelectedValue, YrId, StudentID)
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
            Repeater2.DataSource = PDSource
            Repeater2.DataBind()

        Catch ex As Exception

        End Try

    End Sub
End Class

