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
Partial Class Admin_StudentDetails_New_Request
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Private counter1 As Integer = 0
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Sub GetDataInRepeater(ByVal Ans As Integer)
        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear

        Dim NoOFRows As Integer = 50
        Dim NoOfCounter As Integer = 6
        IDSett = objBlogCodes.GetStudentsToModify(Ans)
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

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Request.QueryString("Type") <> "" Then
            Application("tp") = Request.QueryString("Type")
        End If
        If IsPostBack <> True Then
            GetDataInRepeater(Application("tp"))
        End If
    End Sub
End Class
