Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_AcadmicDetails_Activity_Master
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                Application("Mode") = 0

                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If
                If Not Request.QueryString("Delete") = "" Then
                    obj.FireQuery("Delete from ActivityMst where MstId=" & Request.QueryString("Delete"))
                End If
                GetDataInRepeater()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from ActivityMst Where MstId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()
                If IsDBNull(Dreader("MstId")) = False Then
                    Lblid.Text = Dreader("MstId")
                End If

                If IsDBNull(Dreader("ActivityTitle")) = False Then
                    TxtTitle.Text = Dreader("ActivityTitle")
                End If
            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetActivitisMst(YrId)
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

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        SaveToTable()
    End Sub
    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim DayType As Integer
            Dim Aid As Integer
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            If Application("Mode") = 0 Then
                LblMsg.Text = ""
                Aid = obj.GetMaxID("ActivityMst", "MstId")
                Lblid.Text = Aid
                StrInsert = "insert into ActivityMst(YrId, MstId, ActivityTitle)" & _
               " Values(" & YrId & "," & Aid & ",'" & obj.ClearUpperQMark(TxtTitle.Text) & "')"
            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update ActivityMst set ActivityTitle='" & obj.ClearUpperQMark(TxtTitle.Text) & "'"
                StrInsert = StrInsert + " Where MstId=" & Val(Lblid.Text)
            End If
            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                ' LblMsg.Text = StrInsert
                Response.Redirect("Activity-Master.aspx")
            Catch ex As Exception
                LblMsg.Text = StrInsert  'ex.ToString '
            End Try

        Catch ex As Exception

        End Try
    End Sub
End Class
