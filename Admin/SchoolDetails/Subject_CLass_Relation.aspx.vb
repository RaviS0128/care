Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_SchoolDetails_Subject_CLass_Relation
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Sub GetDataInRepeater2()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()

            IDSett = objBlogCodes.GetSubjects()

            '  cnt = IDSett.Tables(0).Rows.Count
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 1000
            'PDSource.CurrentPageIndex = Pg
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
        Dim obj As New clsCommon()
        If IsPostBack <> True Then

            Application("Mode") = 0

            GetAllClasses()
            GetDataInRepeater2()
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub


    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            obj.FireQuery("Delete from SubjectRelateClass where ClassId=" & LstClass.SelectedValue & " and Yrid=" & YrId)
            obj.CloseConnection()
            obj = Nothing

            For Each ctr As Control In Repeater2.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text, YrId)
                End If
            Next
            GetDataInRepeater()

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
            IDSett = objBlogCodes.GetAssignedSubjects(LstClass.SelectedValue, YrId)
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
            Dim StrInsert As String

            Dim Aid As Integer
            LblMsg.Text = ""
            Aid = obj.GetMaxID("Subjects", "SubjectId")
            Lblid.Text = Aid
            StrInsert = "insert into SubjectRelateClass( Yrid, SubjectId, ClassId )" & _
                       " Values(" & Yrid & "," & Val(subid) & "," & LstClass.SelectedValue & ")"

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing

            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try
            Try
                obj.CloseConnection()
                obj = Nothing
            Catch ex As Exception

            End Try

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetDataInRepeater()
        End If
    End Sub

    Protected Sub btnaddsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnaddsave.Click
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
            GetDataInRepeater()
        Catch ex As Exception

        End Try
    End Sub
End Class
