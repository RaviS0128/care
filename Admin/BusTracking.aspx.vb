Imports System
Imports System.Data
Imports System.Web.UI.WebControls

' Admin page for live bus tracking: add buses, give each bus phone a token, see every bus on a map.
Partial Class Admin_BusTracking
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindRoutes()
            BindBuses()
        End If
    End Sub

    Private Sub BindRoutes()
        ddlRoute.DataSource = BusUtil.RunProc("dbo.usp_Bus_RouteList")
        ddlRoute.DataTextField = "Title"
        ddlRoute.DataValueField = "BusRouteNO"
        ddlRoute.DataBind()
    End Sub

    Private Sub BindBuses()
        gvBuses.DataSource = BusUtil.RunProc("dbo.usp_Bus_ListVehicles")
        gvBuses.DataBind()
    End Sub

    Protected Sub btnAddBus_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddBus.Click
        lblMsg.Text = ""
        Dim reg As String = txtRegNo.Text.Trim().ToUpper()
        If reg = "" Then
            lblMsg.Text = "Enter the registration number."
            Return
        End If
        If ddlRoute.Items.Count = 0 Then
            lblMsg.Text = "No bus route found. Add a route first."
            Return
        End If
        Try
            Dim dt As DataTable = BusUtil.RunProc("dbo.usp_Bus_AddVehicle", _
                BusUtil.P("@RegNo", reg), BusUtil.P("@RouteNo", ddlRoute.SelectedValue), _
                BusUtil.P("@DriverName", txtDriver.Text.Trim()), BusUtil.P("@DriverMobile", txtDriverMob.Text.Trim()))
            lblMsg.Text = Convert.ToString(dt.Rows(0)("Msg"))
            If Convert.ToInt32(dt.Rows(0)("Code")) = 0 Then
                txtRegNo.Text = ""
                txtDriver.Text = ""
                txtDriverMob.Text = ""
            End If
            BindBuses()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("BusTracking add: " & ex.ToString())
            lblMsg.Text = "Could not save. Please try again."
        End Try
    End Sub

    Protected Sub gvBuses_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs) Handles gvBuses.RowCommand
        If e.CommandName <> "Token" Then Return
        Dim busId As Integer
        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), busId) Then Return
        Try
            Dim token As String = BusUtil.NewToken()
            Dim dt As DataTable = BusUtil.RunProc("dbo.usp_Bus_AddDevice", _
                BusUtil.P("@BusId", busId), BusUtil.P("@DeviceType", "PHONE"), BusUtil.PHash(BusUtil.HashToken(token)))
            If Convert.ToInt32(dt.Rows(0)("Code")) = 0 Then
                lblTokenBus.Text = Convert.ToString(dt.Rows(0)("RegNo"))
                txtToken.Text = token
                pnlToken.Visible = True
            Else
                lblMsg.Text = Convert.ToString(dt.Rows(0)("Msg"))
            End If
            BindBuses()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("BusTracking token: " & ex.ToString())
            lblMsg.Text = "Could not create the token. Please try again."
        End Try
    End Sub

End Class
