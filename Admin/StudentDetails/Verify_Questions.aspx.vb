Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_StudentDetails_Verify_Questions
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Request.QueryString("Type") <> "" Then
            Application("tp") = Request.QueryString("Type")
        End If
        If IsPostBack <> True Then
            GetDataInRepeater(Application("tp"))
        End If
        If Application("tp") = 0 Then
            LBLType.Text = "New "
        ElseIf Application("tp") = 1 Then
            LBLType.Text = "Old "
        End If
    End Sub

    Public Sub GetDataInRepeater(ByVal Type As Integer)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 20
        Dim NoOfCounter As Integer = 6
        IDSett = objBlogCodes.GetAllQuestions(Type)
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
        TotalRec.Text = " <i>Total Questions: " & IDSett.Tables(0).Rows.Count & "</i>"
        lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        RPTCLass.DataSource = PDSource
        RPTCLass.DataBind()
    End Sub



    Protected Sub BtnActivate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnActivate.Click
        TakeAction(1)
        GetDataInRepeater(Application("tp"))
        ChkSelectAllclass.Checked = False
    End Sub
    Public Sub TakeAction(ByVal act As Integer)
        For Each ctr As Control In RPTCLass.Items
            If CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True Then
                ActivateMe(CType(ctr.FindControl("LBLThoughtID"), Label).Text, act)
            End If
        Next
    End Sub

    Public Sub ActivateMe(ByVal ID As Integer, ByVal act As Integer)
        Dim obj As New clsCommon()
        Dim StrInsert As String
        If act = 1 Or act = 0 Then
            StrInsert = "update QuestionnaireMst set Varified=" & act & " where qId=" & ID
        ElseIf act = 3 Then
            StrInsert = "delete from QuestionnaireMst where QId=" & ID
            obj.FireQuery(StrInsert)
            StrInsert = "delete from QuestionnaireDtl where QId=" & ID
            obj.FireQuery(StrInsert)

        End If
        obj.FireQuery(StrInsert)
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Protected Sub btnDactivate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDactivate.Click
        TakeAction(0)
        GetDataInRepeater(Application("tp"))
        ChkSelectAllclass.Checked = False
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        TakeAction(3)
        GetDataInRepeater(Application("tp"))
        ChkSelectAllclass.Checked = False
    End Sub
End Class
