Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_SchoolDetails_Acadmic_Year
    Inherits System.Web.UI.Page
    Private counter1 As Integer = 0
    Public pageNo As Integer

    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetTerm(YrId)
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
        Dim YrId As Integer
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                Yrid = obj.GetActiveAcadmicYear
                Application("Mode") = 0

                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then
                    If obj.Validate_DeleteAcadmicYear(Request.QueryString("Delete")) = True Then
                        obj.FireQuery("Delete from TermMst where tid=" & Request.QueryString("Delete"))
                    Else
                        LblMsg.Text = "Term is being used in Syllabus Details"
                    End If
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

            Dreader = obj.FatchDataFromTable("Select * from TermMst Where tid=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("term")) = False Then
                    TXTAcadYear.Text = Dreader("term")
                End If
                If IsDBNull(Dreader("tid")) = False Then
                    Lblid.Text = Dreader("tid")
                End If
               

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        SaveToTable()
    End Sub

    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim Aid As Integer
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear


            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("TermMst", "tid")
                Lblid.Text = Aid
                StrInsert = "insert into TermMst(tid,term,Yrid)" & _
               " Values(" & Aid & ",'" & obj.ClearUpperQMark(TXTAcadYear.Text) & "'," & YrId & ")"


            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If


                StrInsert = "update TermMst set term='" & obj.ClearUpperQMark(TXTAcadYear.Text) & "'"
                StrInsert = StrInsert + " Where tid=" & Val(Lblid.Text)


            End If

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                Response.Redirect("TermMst.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try
        Catch ex As Exception

        End Try
    End Sub

End Class

