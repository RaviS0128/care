
Imports System
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports Newtonsoft.Json.Linq

Partial Class Admin_NotificationHistory
    Inherits System.Web.UI.Page

    Private ReadOnly Property ConnString As String
        Get
            Return ConfigurationManager.ConnectionStrings("netcare").ConnectionString
        End Get
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Not IsPostBack Then
            BindSummary()
            BindNotifications()
        End If

    End Sub

    '=========================================
    ' SUMMARY CARDS
    '=========================================
    Private Sub BindSummary()

        Using con As New SqlConnection(ConnString)

            Dim sql As String =
            "SELECT " &
            "COUNT(*) AS TotalNotifications, " &
            "ISNULL(SUM(SuccessCount), 0) AS TotalSent, " &
            "ISNULL(SUM(FailedCount), 0) AS TotalFailed, " &
            "ISNULL(SUM(TotalRecipients), 0) AS TotalRecipients " &
            "FROM dbo.NotificationMaster"

            Using cmd As New SqlCommand(sql, con)

                con.Open()

                Using dr As SqlDataReader = cmd.ExecuteReader()

                    If dr.Read() Then
                        lblTotal.Text = Convert.ToString(dr("TotalNotifications"))
                        lblSent.Text = Convert.ToString(dr("TotalSent"))
                        lblFailed.Text = Convert.ToString(dr("TotalFailed"))
                        lblRecipients.Text = Convert.ToString(dr("TotalRecipients"))
                    End If

                End Using

            End Using

        End Using

    End Sub

    '=========================================
    ' NOTIFICATION MASTER GRID
    '=========================================
    Private Sub BindNotifications()

        Dim dt As New DataTable()

        Using con As New SqlConnection(ConnString)

            Dim sql As String =
            "SELECT " &
            "NotificationID, Title, NotificationType, RecipientType, " &
            "TotalRecipients, SuccessCount, FailedCount, CreatedBy, CreatedAt " &
            "FROM dbo.NotificationMaster " &
            "WHERE 1 = 1 "

            Using cmd As New SqlCommand()

                cmd.Connection = con

                ' Search
                If txtSearch.Text.Trim() <> "" Then

                    sql &= " AND (Title LIKE @Search " &
                       "OR CONVERT(NVARCHAR(50), RecordID) LIKE @Search " &
                       "OR CreatedBy LIKE @Search) "

                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 250).Value =
                    "%" & txtSearch.Text.Trim() & "%"

                End If

                ' Notification Type
                If ddlType.SelectedValue <> "" Then

                    sql &= " AND NotificationType = @NotificationType "

                    cmd.Parameters.Add("@NotificationType", SqlDbType.VarChar, 50).Value =
                    ddlType.SelectedValue

                End If

                ' From Date
                If txtFromDate.Text.Trim() <> "" Then

                    Dim fromDate As DateTime

                    If Not DateTime.TryParseExact(
                    txtFromDate.Text.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    fromDate) Then

                        lblMessage.Text = "Invalid From Date."
                        lblMessage.CssClass = "text-danger d-block mt-3"
                        Return

                    End If

                    sql &= " AND CreatedAt >= @FromDate "

                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value =
                    fromDate.Date

                End If

                ' To Date
                If txtToDate.Text.Trim() <> "" Then

                    Dim toDate As DateTime

                    If Not DateTime.TryParseExact(
                    txtToDate.Text.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    toDate) Then

                        lblMessage.Text = "Invalid To Date."
                        lblMessage.CssClass = "text-danger d-block mt-3"
                        Return

                    End If

                    If txtFromDate.Text.Trim() <> "" Then

                        Dim fromDate As DateTime

                        DateTime.TryParseExact(
                        txtFromDate.Text.Trim(),
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        fromDate)

                        If toDate.Date < fromDate.Date Then

                            lblMessage.Text =
                            "To Date cannot be earlier than From Date."

                            lblMessage.CssClass = "text-danger d-block mt-3"
                            Return

                        End If

                    End If

                    sql &= " AND CreatedAt < @ToDate "

                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value =
                    toDate.Date.AddDays(1)

                End If

                ' Success / Failed Filter
                If ddlStatus.SelectedValue = "Success" Then

                    sql &= " AND EXISTS (" &
                       "SELECT 1 FROM dbo.NotificationDelivery d " &
                       "WHERE d.NotificationID = NotificationMaster.NotificationID " &
                       "AND d.Status = 'Success') "

                ElseIf ddlStatus.SelectedValue = "Failed" Then

                    sql &= " AND EXISTS (" &
                       "SELECT 1 FROM dbo.NotificationDelivery d " &
                       "WHERE d.NotificationID = NotificationMaster.NotificationID " &
                       "AND d.Status = 'Failed') "

                End If

                ' Order By
                sql &= " ORDER BY CreatedAt DESC, NotificationID DESC"

                cmd.CommandText = sql

                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

            End Using

        End Using

        gvNotifications.DataSource = dt
        gvNotifications.DataBind()

        lblMessage.Text = ""

    End Sub

    '=========================================
    ' VIEW PARENT-WISE DELIVERY
    '=========================================
    Private Sub BindDelivery(ByVal notificationID As Long)

        Dim dt As New DataTable()

        Using con As New SqlConnection(ConnString)

            Dim sql As String =
            "SELECT DeliveryID, ParentUser, Status, " &
            "FirebaseMessageID, ErrorMessage, SentAt " &
            "FROM dbo.NotificationDelivery " &
            "WHERE NotificationID = @NotificationID " &
            "ORDER BY CASE WHEN Status = 'Failed' THEN 0 ELSE 1 END, " &
            "DeliveryID DESC"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.Add("@NotificationID", SqlDbType.BigInt).Value =
                notificationID

                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

            End Using

        End Using

        gvDelivery.DataSource = dt
        gvDelivery.DataBind()

        lblSelectedNotification.Text =
        "Notification ID: " & notificationID.ToString() &
        " | Total Delivery Records: " & dt.Rows.Count.ToString()

    End Sub

    '=========================================
    ' VIEW DELIVERY BUTTON
    '=========================================
    'Protected Sub gvNotifications_RowCommand(
    '    ByVal sender As Object,
    '    ByVal e As GridViewCommandEventArgs)

    '    If e.CommandName = "ViewDelivery" Then

    '        Dim notificationID As Long

    '        If Long.TryParse(Convert.ToString(e.CommandArgument), notificationID) Then
    '            BindDelivery(notificationID)
    '        End If

    '    End If

    'End Sub
    Protected Sub gvNotifications_RowCommand(
    ByVal sender As Object,
    ByVal e As GridViewCommandEventArgs)

        If e.CommandName = "ViewDelivery" Then

            Dim notificationID As Long

            If Long.TryParse(Convert.ToString(e.CommandArgument), notificationID) Then

                ViewState("SelectedNotificationID") = notificationID

                BindDelivery(notificationID)

            End If

        End If

    End Sub
    Protected Sub btnRetryFailed_Click(
    ByVal sender As Object,
    ByVal e As EventArgs)

        Try

            If ViewState("SelectedNotificationID") Is Nothing Then

                lblMessage.Text = "पहले कोई Notification select कीजिए।"
                lblMessage.CssClass = "text-danger d-block mt-3"
                Return

            End If

            Dim notificationID As Long =
            Convert.ToInt64(ViewState("SelectedNotificationID"))

            'Call Retry API
            Dim apiResponse As String =
            NotificationHelper.RetryFailedNotifications(notificationID)

            'Read API JSON response
            Dim result As JObject = JObject.Parse(apiResponse)

            Dim totalRetried As Integer =
            Convert.ToInt32(result("TotalRetried"))

            Dim sentSuccessfully As Integer =
            Convert.ToInt32(result("SentSuccessfully"))

            Dim failedAgain As Integer =
            Convert.ToInt32(result("FailedAgain"))

            lblMessage.Text =
            "Retry Completed! Total: " & totalRetried.ToString() &
            " | Successfully Sent: " & sentSuccessfully.ToString() &
            " | Failed Again: " & failedAgain.ToString()

            lblMessage.CssClass = "text-success fw-bold d-block mt-3"

            'Refresh all data
            BindSummary()
            BindNotifications()
            BindDelivery(notificationID)

        Catch ex As Exception

            lblMessage.Text = Server.HtmlEncode(ex.Message)
            lblMessage.CssClass = "text-danger d-block mt-3"

        End Try

    End Sub
    '=========================================
    ' GRID PAGING
    '=========================================
    Protected Sub gvNotifications_PageIndexChanging(
        ByVal sender As Object,
        ByVal e As GridViewPageEventArgs)

        gvNotifications.PageIndex = e.NewPageIndex
        BindNotifications()

    End Sub

    '=========================================
    ' SEARCH BUTTON
    '=========================================
    Protected Sub btnSearch_Click(
        ByVal sender As Object,
        ByVal e As EventArgs) Handles btnSearch.Click

        gvNotifications.PageIndex = 0
        BindNotifications()

    End Sub

    '=========================================
    ' REFRESH BUTTON
    '=========================================
    Protected Sub btnRefresh_Click(
        ByVal sender As Object,
        ByVal e As EventArgs) Handles btnRefresh.Click

        txtSearch.Text = ""
        txtFromDate.Text = ""
        txtToDate.Text = ""
        ddlStatus.SelectedIndex = 0
        ddlType.SelectedIndex = 0

        gvNotifications.PageIndex = 0

        BindSummary()
        BindNotifications()

        gvDelivery.DataSource = Nothing
        gvDelivery.DataBind()

        lblSelectedNotification.Text =
            "Select a notification to view delivery details."

        lblMessage.Text = ""

    End Sub

End Class
