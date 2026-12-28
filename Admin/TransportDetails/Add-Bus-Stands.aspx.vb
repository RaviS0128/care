Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_TransportDetails_Add_Bus_Stands
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

        
        Dim obj As New clsCommon()
        If IsPostBack <> True Then

            Application("Mode") = 0
            GetAllRoutes()
            If Not Request.QueryString("Edite") = "" Then ' normal mode
                Application("Mode") = 1
                GetTitleDetails(Request.QueryString("Edite"))
                lbLocationMap.Visible = True
            End If

            If Not Request.QueryString("Delete") = "" Then
                If obj.Validate_DeleteRoute_stand(Request.QueryString("Delete")) = True Then

                    obj.FireQuery("Delete from BusrouteDtl where ID=" & Request.QueryString("Delete"))
                Else
                    LblMsg.Text = "this stand is assigned to student"
                End If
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
    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from BusrouteDtl Where ID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("BusrouteID")) = False Then
                    LstRoute.SelectedValue = Dreader("BusrouteID")

                End If
                If IsDBNull(Dreader("ID")) = False Then
                    Lblid.Text = Dreader("ID")
                End If
                If IsDBNull(Dreader("BusstopNo")) = False Then
                    TXTbusStopNo.Text = Dreader("BusstopNo")
                End If
                If IsDBNull(Dreader("BusStopName")) = False Then
                    TXTStopName.Text = Dreader("BusStopName")
                End If
                If IsDBNull(Dreader("arrivalTimeMorning")) = False Then
                    TxtarriveM.Text = Dreader("arrivalTimeMorning")
                End If
                If IsDBNull(Dreader("arrivalTimeAfterNoon")) = False Then
                    TxtarriveE.Text = Dreader("arrivalTimeAfterNoon")
                End If

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater(ByVal ID As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 30
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetRoute_andStops(ID)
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
    Protected Sub lbLocationMap_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbLocationMap.Click
        FrameMap.Attributes("src") = "map.aspx?Id=" & Val(Lblid.Text)
        MPDirections.Show()
    End Sub
    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String

            Dim Aid As Integer



            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("BusrouteDtl", "Id")
                Lblid.Text = Aid
                StrInsert = "insert into BusrouteDtl( Id, BusrouteID, BusstopNo, BusStopName, arrivalTimeMorning, arrivalTimeAfterNoon"
                StrInsert = StrInsert + ")"
                StrInsert = StrInsert + " Values(" & Aid & "," & Val(LstRoute.SelectedValue) & ",'" & obj.ClearUpperQMark(TXTbusStopNo.Text) & "','" & obj.ClearUpperQMark(TXTStopName.Text) & "','" & obj.ClearUpperQMark(TxtarriveM.Text) & "','" & obj.ClearUpperQMark(TxtarriveE.Text) & "')"

            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update BusrouteDtl set BusstopNo=" & Val(TXTbusStopNo.Text) & ", BusStopName='" & obj.ClearUpperQMark(TXTStopName.Text) & "', arrivalTimeMorning='" & obj.ClearUpperQMark(TxtarriveM.Text) & "', arrivalTimeAfterNoon='" & obj.ClearUpperQMark(TxtarriveE.Text) & "', BusrouteID=" & LstRoute.SelectedValue
                StrInsert = StrInsert + " Where Id=" & Val(Lblid.Text)



            End If

            Try
                obj.FireQuery(StrInsert)
                lbLocationMap.Visible = True
                '  
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub SaveButton0_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton0.Click
        Response.Redirect("Add-bus-Stands.aspx")
    End Sub
End Class
