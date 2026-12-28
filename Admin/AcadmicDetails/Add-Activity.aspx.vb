Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_AcadmicDetails_Add_Activity
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        Dim YrId As Integer
        If IsPostBack <> True Then
            Application("Mode") = 0
            Yrid = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstTitles, "Select * from ActivityMst where Yrid=" & YrId, "ActivityTitle", "MstId")
            If Not Request.QueryString("Edite") = "" Then ' normal mode
                Application("Mode") = 1
                GetTitleDetails(Request.QueryString("Edite"))
            End If
            If Not Request.QueryString("Delete") = "" Then
                obj.FireQuery("Delete from Activity where AcadID=" & Request.QueryString("Delete"))
            End If
            GetDataInRepeater()
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetTitleDetails(ByVal Id As String)
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
        Dreader = obj.FatchDataFromTable("Select * from Activity Where AcadID=" & Id)
        Lblid.Text = ""
        While Dreader.Read()
            If IsDBNull(Dreader("AcadID")) = False Then
                Lblid.Text = Dreader("AcadID")
            End If
            If IsDBNull(Dreader("Date")) = False Then
                TxtDate.Text = Dreader("Date")
            End If
            If IsDBNull(Dreader("Event")) = False Then
                TxtEvent.Text = Dreader("Event")
            End If
            If IsDBNull(Dreader("DayType")) = False Then
                If Dreader("DayType") = 1 Then
                    RDBWork.Checked = True
                ElseIf Dreader("DayType") = 0 Then
                    RDBHoli.Checked = True
                End If
            End If
            LstTitles.SelectedValue = Dreader("MstId")
        End While
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetDataInRepeater()

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 50
        Dim NoOfCounter As Integer = 6
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear

        IDSett = objBlogCodes.GetActivitis(YrId)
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

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()

        Dim obj As New clsCommon()
        Dim StrInsert As String
        Dim DayType As Integer
        Dim Aid As Integer
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        If RDBWork.Checked = True Then
            DayType = 1
        ElseIf RDBHoli.Checked = True Then
            DayType = 0
        End If
        If Application("Mode") = 0 Then
            LblMsg.Text = ""
            Aid = obj.GetMaxID("Activity", "AcadID")
            Lblid.Text = Aid
            StrInsert = "insert into Activity(MstId, AcadID, Date, Event, DayType)" & _
           " Values(" & LstTitles.SelectedValue & "," & Aid & ",'" & obj.ClearUpperQMark(TxtDate.Text) & "','" & obj.ClearUpperQMark(TxtEvent.Text) & "'," & DayType & ")"
        ElseIf Application("Mode") = 1 Then
            If Lblid.Text = "" Then
                LblMsg.Text = "Nothing to Change"
                Exit Sub
            End If
            StrInsert = "update Activity set Date='" & obj.ClearUpperQMark(TxtDate.Text) & "', Event='" & obj.ClearUpperQMark(TxtEvent.Text) & "',DayType=" & DayType & ",MstId=" & LstTitles.SelectedValue
            StrInsert = StrInsert + " Where AcadID=" & Val(Lblid.Text)
        End If
        Try
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing
            ' LblMsg.Text = StrInsert
            Response.Redirect("Add-Activity.aspx")
        Catch ex As Exception
            LblMsg.Text = StrInsert  'ex.ToString '
        End Try

    End Sub


End Class
