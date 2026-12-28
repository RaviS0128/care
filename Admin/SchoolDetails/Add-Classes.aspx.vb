Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_SchoolDetails_Add_Classes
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
            Dim NoOFRows As Integer = 20
            Dim NoOfCounter As Integer = 3

            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetClass(YrId)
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
                GetAllWings()
                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then
                    If obj.Validate_DeleteClass(Request.QueryString("Delete")) = True Then
                        obj.FireQuery("Delete from Class where CLassID=" & Request.QueryString("Delete"))
                    Else
                        LblMsg.Text = "Class is being used in Student Details"
                    End If
                End If
                GetDataInRepeater()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllWings()
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown(LstWing, "Select * from WingMst  where Active=1", "Title", "WingId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from class Where CLassID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("Class_Name")) = False Then
                    TXTClass.Text = Dreader("Class_Name")
                End If
                If IsDBNull(Dreader("CLassID")) = False Then
                    Lblid.Text = Dreader("CLassID")
                End If
                If IsDBNull(Dreader("Section")) = False Then
                    TxtSection.Text = Dreader("Section")
                End If
                If IsDBNull(Dreader("WingId")) = False Then
                    LstWing.SelectedValue = Dreader("WingId")
                End If
                If IsDBNull(Dreader("SLno")) = False Then
                    TXTSLno.Text = Dreader("slno")
                End If
                If IsDBNull(Dreader("No_periods")) = False Then
                    TXTTp.Text = Dreader("No_periods")
                End If
                If IsDBNull(Dreader("RecessPeriod")) = False Then
                    TXTRp.Text = Dreader("RecessPeriod")
                End If
                If IsDBNull(Dreader("Class_Std")) = False Then
                    TXTClassStd.Text = Dreader("Class_Std")
                End If
            End While
            obj.CloseConnection()
            obj = Nothing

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

            Dim Aid As Integer
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("Class", "CLassID")
                Lblid.Text = Aid
                StrInsert = "insert into Class(YrId, CLassID, Class_Name, Section,WingId,Slno,No_periods,RecessPeriod,Class_Std)" & _
               " Values(" & YrId & "," & Aid & ",'" & obj.ClearUpperQMark(TXTClass.Text) & "','" & obj.ClearUpperQMark(TxtSection.Text) & "'," & LstWing.SelectedValue & "," & Val(TXTSLno.Text) & "," & Val(TXTTp.Text) & "," & Val(TXTRp.Text) & "," & Val(TXTClassStd.Text) & ")"
            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update Class set Class_Name='" & obj.ClearUpperQMark(TXTClass.Text) & "',Section='" & obj.ClearUpperQMark(TxtSection.Text) & "', WingId=" & LstWing.SelectedValue & ", slno=" & Val(TXTSLno.Text) & ", No_periods=" & Val(TXTTp.Text) & ", RecessPeriod=" & Val(TXTRp.Text) & ", Class_Std=" & Val(TXTClassStd.Text)
                StrInsert = StrInsert + " Where CLassID=" & Val(Lblid.Text)
            End If

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing
                Response.Redirect("Add-Classes.aspx")
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub
End Class
