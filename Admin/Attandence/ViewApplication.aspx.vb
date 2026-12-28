Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_Attandence_ViewApplication
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public td As Integer = 1
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        Dim YrId As Integer
        If IsPostBack <> True Then

            If Application("query") <> "" Then
                GetDataInRepeater(Application("query"))
            End If
            ' LBLMsg.Text = Application("query")
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetDataInRepeater(ByVal Query As String)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 1000
        Dim NoOfCounter As Integer = 6
        Dim YrId As Integer
        IDSett = objBlogCodes.GetLeaveApplicationsToprint(Query)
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
        '  lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()
    End Sub

    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Dim obj As New clsCommon

        Dim frm As Label = DirectCast(e.Item.FindControl("LBLFromDate"), Label)
        Dim Todt As Label = DirectCast(e.Item.FindControl("LBLtoDate"), Label)
        Dim Dt As Label = DirectCast(e.Item.FindControl("LBLDate"), Label)
        Dim CLassTeacher As Label = DirectCast(e.Item.FindControl("LBLClassTeacher"), Label)

        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        frm.Text = CDate(rv.Row("DateFrom")).ToString("dd-MMM-yyyy")
        Todt.Text = CDate(rv.Row("DateTo")).ToString("dd-MMM-yyyy")
        Dt.Text = CDate(rv.Row("ApDate")).ToString("dd-MMM-yyyy")
        CLassTeacher.Text = obj.GetClassTeacherName(rv.Row("CLassId").ToString())
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Ans, dt As Integer
        If RdoAnswered.Checked = True Then

            Application("query") = "Select * from LeaveApplication where IsAnswered=1"
        Else
            Application("query") = "Select * from LeaveApplication where IsAnswered=0"
        End If
        If RdoStName.Checked = True Then
            Application("query") += " and StudentName like('" & Txtsearch.Text & "%')"
        Else
            If IsDate(Txtsearch.Text) = True Then
                Application("query") += " and CONVERT(VARCHAR(10), apdate, 101)  = CONVERT(VARCHAR(10), '" & Txtsearch.Text & "', 101) "
            Else
                LBLMsg.Text = "Wrong Date"
            End If
        End If
        ' LBLMsg.Text = Application("query")
        GetDataInRepeater(Application("query"))
        'LBLMsg.Text = Application("query")
    End Sub
End Class
