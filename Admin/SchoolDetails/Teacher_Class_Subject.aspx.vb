Imports System.Data
Imports System.Data.SqlClient
Partial Class main_Admin_School_Teacher_Class_Subject
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Sub GetAllClasses()

        Dim obj As New EventsDAO()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstClass, "Select Class_Name + '-' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " ORDER BY CLassID", "ClassName", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New EventsDAO()
        If IsPostBack <> True Then

            Application("Mode") = 0


            If Not Request.QueryString("DL") = "" Then

                obj.FireQuery("Delete from Subject_Class_Teacher_Relation where RelationID=" & Request.QueryString("DL"))

            End If

            GetAllClasses()
            GetAllSender()
            GetDataInRepeater(1)


        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub



    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click


        For Each ctr As Control In Repeater2.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text)
            End If
        Next
        GetDataInRepeater(2)
    End Sub
    Public Sub GetDataInRepeater(ByVal T As Integer)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New EventsDAO()
        Dim NoOFRows As Integer = 20
        Dim NoOfCounter As Integer = 3
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear
        If T = 1 Then
            IDSett = objBlogCodes.GetRelatedSubjects_T_Class1(YrId)
        ElseIf T = 2 Then
            IDSett = objBlogCodes.GetRelatedSubjects_T_Class2(YrId, Val(LstTeacher.SelectedValue))
        ElseIf T = 3 Then
            IDSett = objBlogCodes.GetRelatedSubjects_T_Class3(YrId, Val(LstTeacher.SelectedValue), Val(LstClass.SelectedValue))

        End If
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
        TotalRec.Text = " (<i>Total Records: " & IDSett.Tables(0).Rows.Count & ")</i>"
        lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()

    End Sub

    Public Sub GetDataInRepeater2()
        Dim IDSett As New DataSet
        Dim objBlogCodes As New EventsDAO()

        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear
        IDSett = objBlogCodes.GetAssignedSubjects(LstClass.SelectedValue, YrId)

        '  cnt = IDSett.Tables(0).Rows.Count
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


    End Sub
    Public Sub SaveToTable(ByVal subid As String)

        Dim obj As New EventsDAO()
        Dim StrInsert As String
        Dim Aid As Integer

        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        Try
            obj.FireQuery("delete from Subject_Class_Teacher_Relation where Yrid=" & YrId & " and SubjectId=" & subid & " and TeacherId=" & LstTeacher.SelectedValue)
        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try

        LblMsg.Text = ""
        Aid = obj.GetMaxID("Subject_Class_Teacher_Relation", "RelationID")
        Lblid.Text = Aid
        StrInsert = "insert into Subject_Class_Teacher_Relation( Yrid, RelationID, SubjectId, ClassId, TeacherId )" & _
                   " Values(" & YrId & "," & Aid & "," & Val(subid) & "," & LstClass.SelectedValue & "," & LstTeacher.SelectedValue & ")"

        Try
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing
        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try
        'obj.CloseConnection()
        'obj = Nothing
    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetDataInRepeater2()
            GetDataInRepeater(3)
        End If
    End Sub
    Public Sub GetAllSender()
        Dim obj As New EventsDAO()
        obj.GetDataInDropDown(LstTeacher, "Select * FROM Teachers order by Slno", "Name", "SId")
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub LstTeacher_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstTeacher.SelectedIndexChanged
        If LstTeacher.SelectedValue > 0 Then
            GetDataInRepeater(2)
        End If
    End Sub
End Class
