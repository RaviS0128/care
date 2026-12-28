Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MarksDetails_Define_GI
    Inherits System.Web.UI.Page
    Private counter1 As Integer = 0
    Public pageNo As Integer
    Public Function GetRowColorUpper() As String
        counter1 = counter1 + 1
        If counter1 Mod 2 = 0 Then
            Return "#CCCCCC"
        Else
            Return "#FFFFCC"
        End If

    End Function
    Public Sub GetDataInRepeater()
        Try

      
        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()

        Dim NoOFRows As Integer = 10
        Dim NoOfCounter As Integer = 6
        IDSett = objBlogCodes.GetGradesImp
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

                    obj.FireQuery("Delete from GenImpressionMst where Gid=" & Request.QueryString("Delete"))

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

            Dreader = obj.FatchDataFromTable("Select * from GenImpressionMst Where gID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("SLNO")) = False Then
                    TXTSLNO.Text = Dreader("SLNO")
                End If
                If IsDBNull(Dreader("GenImpression")) = False Then
                    TXTGName.Text = Dreader("GenImpression")
                End If

                If IsDBNull(Dreader("GID")) = False Then
                    Lblid.Text = Dreader("GID")
                End If


            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try

            SaveToTable()

        Catch ex As Exception

        End Try
    End Sub

    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, Username As String
            Dim Active As Integer
            Dim Aid As Integer


            If Application("Mode") = 0 Then
                Username = User.Identity.Name
                LblMsg.Text = ""
                Aid = obj.GetMaxID("GenImpressionMst", "gID")
                Lblid.Text = Aid
                StrInsert = "insert into GenImpressionMst(GID,SLNO, GenImpression)" & _
               " Values(" & Aid & "," & Val(TXTSLNO.Text) & ",'" & obj.ClearUpperQMark(TXTGName.Text) & "')"


            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If


                StrInsert = "update GenImpressionMst set SLNO=" & Val(TXTSLNO.Text) & ",GenImpression='" & obj.ClearUpperQMark(TXTGName.Text) & "'"
                StrInsert = StrInsert + " Where gID=" & Val(Lblid.Text)


            End If

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                Response.Redirect("Define-GI.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub
End Class

