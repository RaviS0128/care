Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_TransportDetails_Assign_Transport_Students
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then

                Application("Mode") = 0
                GetAllRoutes()
                GetAllClasses()
                If Not Request.QueryString("Delete") = "" Then
                    obj.FireQuery("Delete from Rute_Relation where ID=" & Request.QueryString("Delete"))
                End If
                GetDataInRepeater(0)
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllRoutes()
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown(LstRoute, "Select *  from BusrouteMst Order by BusRouteNO", "BusRouteNO", "BusrouteID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllStops(ByVal RouteId As Integer)
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown(LstStopNo, "Select *  from BusrouteDtl where BusrouteID=" & RouteId & " Order by BusstopNo", "BusStopName", "Id")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by slno", "ClassName", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub LstRoute_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstRoute.SelectedIndexChanged
        Try

            If LstRoute.SelectedIndex > 0 Then
                GetAllStops(LstRoute.SelectedValue)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetDataInRepeater2(ByVal classid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetStudentsOfclass_UsingTransport(YrId, classid)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            objBlogCodes.CloseConnection()
            Repeater2.DataSource = PDSource
            Repeater2.DataBind()

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                GetDataInRepeater2(Val(LstClass.SelectedValue))
                GetDataInRepeater(LstClass.SelectedValue)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetDataInRepeater(ByVal classid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 50
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetAssignedRoutes(classid)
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
        Try

            For Each ctr As Control In Repeater2.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text)
                End If
            Next
            Response.Redirect("Assign-Transport-Students.aspx")

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal StId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String

            Dim Aid As Integer

            Try
                obj.FireQuery("Delete from Rute_Relation where StID=" & StId)

            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

            LblMsg.Text = ""
            Aid = obj.GetMaxID("Rute_Relation", "ID")

            StrInsert = "insert into Rute_Relation(Id, StID, BusStopId) "
            StrInsert = StrInsert + " Values(" & Aid & "," & StId & "," & LstStopNo.SelectedValue & ")"

            Try
                obj.FireQuery(StrInsert)

            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub
End Class
