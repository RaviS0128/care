Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_Attandence_Absenty_List
    Inherits System.Web.UI.Page
    Public Shared date1 As String = ""
    Public Shared date2 As String = ""
    Public Shared sqlquery As String = ""
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim DTFRom, DateTo As Date
            Dim QueryString As String
            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                If sqlquery <> "" Then

                    GetDataInRepeater(sqlquery)
                    TXTDATE.Text = date1
                Else
                    TXTDATE.Text = obj.GetIndianDateTime.ToString("MM/dd/yyyy")
                    DateTo = obj.GetIndianDateTime.ToString("MM/dd/yyyy")
                    DTFRom = DateTo.AddDays(-(Val(TxtDay.Text) - 1))
                    QueryString = "SELECT StId,Class,StName,FatherName,ContactMob, count(*) as Days_Absent,StClass FROM AttandenceView where (Date > ='" & DTFRom & "' and Date < ='" & DateTo & "' ) and  Attandence=2 GROUP BY StId,Class,StName,FatherName,ContactMob,StClass having count(*)> =" & Val(TxtDay.Text) & " order by StClass,StName"
                    GetDataInRepeater(QueryString)
                    ' LblMsg.Text = QueryString
                End If
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Try

            Dim DTFRom, DateTo As Date
            Dim QueryString As String
            DateTo = CDate(TXTDATE.Text)
            DTFRom = DateTo.AddDays(-(Val(TxtDay.Text) - 1))
            date1 = DateTo
            QueryString = "SELECT StId,Class,StName,FatherName,ContactMob, count(*) as Days_Absent,StClass FROM AttandenceView where (Date > ='" & DTFRom & "' and Date < ='" & DateTo & "' ) and  Attandence=2 GROUP BY StId,Class,StName,FatherName,ContactMob,StClass having count(*)> =" & Val(TxtDay.Text) & " order by StClass,StName"
            GetDataInRepeater(QueryString)
            ' LblMsg.Text = QueryString

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater(ByVal sqlstring As String)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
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

        Catch ex As Exception

        End Try
    End Sub


End Class
