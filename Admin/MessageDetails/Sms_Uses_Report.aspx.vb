Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MessageDetails_Sms_Uses_Report
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Shared date1 As String = ""
    Public Shared date2 As String = ""
    Public Shared sqlquery As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon
        If IsPostBack <> True Then
            txtdatefrom.Text = date1
            txtdateTo.Text = date2
            If sqlquery <> "" Then
                GetDataInRepeater(sqlquery)
                'LBLMsg.Text = sqlquery
            Else
                GetDataInRepeater("select fromName,fromid,count(*) as attempts , sum(totalReceivers) as SemsSent, ROW_NUMBER() OVER (ORDER BY fromName) AS rowNo from SMS_Uses group by fromName,fromid")
                'LBLMsg.Text = "NEW"
            End If
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetDataInRepeater(ByVal sqlstring As String)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon
        Dim NoOFRows As Integer = 100
        Dim NoOfCounter As Integer = 6
        IDSett = objBlogCodes.GetMessageLog(sqlstring)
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
        TotalRec.Text = " <i>Total Messages: " & IDSett.Tables(0).Rows.Count & "</i>"
        lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()
    End Sub

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        If txtdatefrom.Text <> "" And txtdateTo.Text <> "" Then
            sqlquery = "select fromName,fromid,count(*) as attempts , sum(totalReceivers) as SemsSent, ROW_NUMBER() OVER (ORDER BY fromName) AS rowNo from SMS_Uses where CONVERT(VARCHAR(10), DdateTime, 101)  >= CONVERT(VARCHAR(10), '" & txtdatefrom.Text & "', 101) and CONVERT(VARCHAR(10), DdateTime, 101)  <= CONVERT(VARCHAR(10), '" & txtdateTo.Text & "', 101) group by fromName,fromid"
        Else
            sqlquery = "select fromName,fromid,count(*) as attempts , sum(totalReceivers) as SemsSent, ROW_NUMBER() OVER (ORDER BY fromName) AS rowNo from SMS_Uses  group by fromName,fromid"
        End If
        date1 = txtdatefrom.Text
        date2 = txtdateTo.Text
        Response.Redirect("SMS_Uses_Report.aspx")
    End Sub
End Class
