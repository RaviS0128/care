Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_AcadmicDetails_Add_Thoughts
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

                    obj.FireQuery("Delete from thought where thoughtId=" & Request.QueryString("Delete"))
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

            Dreader = obj.FatchDataFromTable("Select * from thought Where thoughtId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()
                If IsDBNull(Dreader("thoughtId")) = False Then
                    Lblid.Text = Dreader("thoughtId")
                End If
                If IsDBNull(Dreader("Thoughttxt")) = False Then
                    txtThought.Content = Dreader("Thoughttxt")
                End If
                If IsDBNull(Dreader("Entered_by")) = False Then
                    txtThoughtBY.Text = Dreader("Entered_by")
                End If
                If IsDBNull(Dreader("active")) = False Then
                    If Val(Dreader("active")) = 1 Then
                        Chkactive.Checked = True
                    Else
                        Chkactive.Checked = False
                    End If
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
            Dim NoOFRows As Integer = 20
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetThoughts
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
            RPTCLass.DataSource = PDSource
            RPTCLass.DataBind()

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
            Dim Active As Integer
            Dim Aid As Integer
            If Chkactive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If
            If Application("Mode") = 0 Then
                LblMsg.Text = ""
                Aid = obj.GetMaxID("thought", "thoughtId")
                Lblid.Text = Aid
                StrInsert = "insert into thought( thoughtId, ThoughtTxt, Entered_by, Active )" & _
               " Values(" & Aid & ",'" & obj.ClearUpperQMark(txtThought.Content) & "','" & obj.ClearUpperQMark(txtThoughtBY.Text) & "'," & Active & ")"
            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update thought set ThoughtTxt='" & obj.ClearUpperQMark(txtThought.Content) & "',Entered_by='" & obj.ClearUpperQMark(txtThoughtBY.Text) & "',Active=" & Active
                StrInsert = StrInsert + " Where thoughtId=" & Val(Lblid.Text)
            End If
            Try
                obj.FireQuery(StrInsert)
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try
            Response.Redirect("Add-Thoughts.aspx")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub BtnActivate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnActivate.Click
        TakeAction(1)
        GetDataInRepeater()
        ChkSelectAllclass.Checked = False
    End Sub
    Public Sub TakeAction(ByVal act As Integer)
        For Each ctr As Control In RPTCLass.Items
            If CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True Then
                ActivateMe(CType(ctr.FindControl("LBLThoughtID"), Label).Text, act)
            End If
        Next
    End Sub

    Public Sub ActivateMe(ByVal ThoughtID As Integer, ByVal act As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            StrInsert = "update thought set active=" & act & " where thoughtId=" & ThoughtID
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub btnDactivate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDactivate.Click
        TakeAction(0)
        GetDataInRepeater()
        ChkSelectAllclass.Checked = False
    End Sub
End Class
