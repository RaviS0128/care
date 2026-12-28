Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_AcadmicDetails_Activities_Assign_Class
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Sub GetDataInRepeater2()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetClass(YrId)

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
    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstActivity, "Select * from ActivityMst where Yrid=" & YrId, "ActivityTitle", "MstId")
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
                GetAllClasses()
                GetDataInRepeater2()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear


        obj = Nothing

        For Each ctr As Control In RPTCLass.Items
            If CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True Then
                SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text, YrId)
            End If
        Next
        GetDataInRepeater()
    End Sub


    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            Dim NoOFRows As Integer = 50
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetAssignedActivities(LstActivity.SelectedValue, YrId)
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
    Public Sub SaveToTable(ByVal ClassID As String, ByVal Yrid As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String

            Dim Aid As Integer
            LblMsg.Text = ""
            obj.FireQuery("Delete from RelateClass_activity where ClassId=" & ClassID & " and Yrid=" & Yrid)

            Aid = obj.GetMaxID("RelateClass_activity", "RID")
            Lblid.Text = Aid
            StrInsert = "insert into RelateClass_activity(RID, Yrid, MstId, ClassId )" & _
                       " Values(" & Aid & "," & Yrid & "," & LstActivity.SelectedValue & "," & ClassID & ")"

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


    Protected Sub LstActivity_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstActivity.SelectedIndexChanged
        If LstActivity.SelectedIndex > 0 Then
            GetDataInRepeater()
        End If
    End Sub
End Class
