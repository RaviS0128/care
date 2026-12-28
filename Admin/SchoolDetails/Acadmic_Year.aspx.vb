Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_SchoolDetails_Acadmic_Year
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
            IDSett = objBlogCodes.GetAllAcadmicYear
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
                    If obj.Validate_DeleteAcadmicYear(Request.QueryString("Delete")) = True Then
                        obj.FireQuery("Delete from AcadmicYear where yrid=" & Request.QueryString("Delete"))
                    Else
                        LblMsg.Text = "Acadmic Year is being used in Student Details"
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

            Dreader = obj.FatchDataFromTable("Select * from AcadmicYear Where YrID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("Academic_Year")) = False Then
                    TXTAcadYear.Text = Dreader("Academic_Year")
                End If
                If IsDBNull(Dreader("YrID")) = False Then
                    Lblid.Text = Dreader("YrID")
                End If
                If IsDBNull(Dreader("IsCur")) = False Then
                    ChActive.Checked = Dreader("IsCur")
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
            Dim Active As Integer
            Dim Aid As Integer
            If ChActive.Checked = True Then
                Active = 1

                StrInsert = "update AcadmicYear set IsCur=0"

                Try
                    obj.FireQuery(StrInsert)
                Catch ex As Exception
                    LblMsg.Text = ex.ToString
                End Try
            Else
                Active = 0
            End If

            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("AcadmicYear", "YrID")
                Lblid.Text = Aid
                StrInsert = "insert into AcadmicYear(YrID,Academic_Year, IsCur,YearPacked )" & _
               " Values(" & Aid & ",'" & obj.ClearUpperQMark(TXTAcadYear.Text) & "'," & Active & ",0)"


            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If


                StrInsert = "update AcadmicYear set Academic_Year='" & obj.ClearUpperQMark(TXTAcadYear.Text) & "',IsCur=" & Active & ""
                StrInsert = StrInsert + " Where YrID=" & Val(Lblid.Text)


            End If

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                Response.Redirect("Acadmic_Year.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try
        Catch ex As Exception

        End Try
    End Sub

End Class

