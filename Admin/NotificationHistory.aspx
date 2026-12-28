<%@ Page Title="Notification History" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="NotificationHistory.aspx.vb" Inherits="Admin_NotificationHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Notification History
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<style>
    .status-success,.status-failed{display:inline-block;padding:4px 12px;border-radius:99px;font-size:12px;font-weight:700}
    .status-success{background:rgba(45,212,167,.16);color:#2dd4a7}
    .status-failed{background:rgba(248,113,113,.16);color:#f87171}
    .message-cell{max-width:280px;overflow-wrap:anywhere}
    .osr-grid{overflow:auto;padding:0}
    .osr-grid table{width:100%;margin:0;border-collapse:collapse;border:0}
    .osr-grid th{padding:12px 14px;background:var(--card2);font-weight:600;white-space:nowrap;border-bottom:1px solid var(--line)!important}
    .osr-grid td{padding:11px 14px;border-top:1px solid var(--line)!important;vertical-align:middle}
    .osr-grid tr:hover>td{background:rgba(255,255,255,.04)}
    .pagination-ys td{text-align:center}
    .pagination-ys table{width:auto;margin:6px auto}
    .pagination-ys td td{padding:2px!important;border:0!important}
    .pagination-ys a,.pagination-ys span{display:inline-block;min-width:30px;padding:3px 9px;border:1px solid var(--line);border-radius:7px;text-align:center;text-decoration:none}
    .pagination-ys a{color:var(--text)!important}
    .pagination-ys span{background:var(--accent);border-color:var(--accent);color:#06251d;font-weight:700}
    .btn-outline-primary{background:transparent;border:1px solid var(--accent);color:var(--accent)}
    .btn-outline-primary:hover{background:rgba(45,212,167,.15);color:var(--accent)}
    .osr-card input[type=date]{color-scheme:dark}
</style>
<div class="osr-page">
<div class="osr-bar">
  <div class="osr-hint">Firebase Push Notification Delivery Report</div>
  <div><asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-primary" CausesValidation="false" /></div>
</div>
<div class="d-grid d-kpis">
  <div class="d-card d-kpi"><div class="d-ic">🔔</div><div><small>Total Notifications</small><strong><asp:Label ID="lblTotal" runat="server" Text="0" /></strong></div></div>
  <div class="d-card d-kpi"><div class="d-ic">✅</div><div><small>Successfully Sent</small><strong><asp:Label ID="lblSent" runat="server" Text="0" /></strong></div></div>
  <div class="d-card d-kpi"><div class="d-ic">⚠️</div><div><small>Failed Deliveries</small><strong><asp:Label ID="lblFailed" runat="server" Text="0" /></strong></div></div>
  <div class="d-card d-kpi"><div class="d-ic">👪</div><div><small>Total Parent Deliveries</small><strong><asp:Label ID="lblRecipients" runat="server" Text="0" /></strong></div></div>
</div>
<div class="osr-card">
  <h3 class="osr-h">Search notification</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Search</label>
      <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Title / Record ID / Created By" />
    </div>
    <div class="osr-f">
      <label>Status</label>
      <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control"> <asp:ListItem Text="All Status" Value="" /> <asp:ListItem Text="Sent" Value="Success" /> <asp:ListItem Text="Failed" Value="Failed" /> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Notification Type</label>
      <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control"> <asp:ListItem Text="All Types" Value="" /> <asp:ListItem Text="Assignment" Value="Assignment" /> <asp:ListItem Text="Circular" Value="Circular" /> <asp:ListItem Text="Attendance" Value="Attendance" /> <asp:ListItem Text="Result" Value="Result" /> <asp:ListItem Text="Other" Value="Other" /> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>From Date</label>
      <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control" />
    </div>
    <div class="osr-f">
      <label>To Date</label>
      <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control" />
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" CausesValidation="false" />
  </div>
</div>
<h3 class="osr-h" style="margin:0 0 8px">Notification records</h3>
<div class="osr-card osr-grid">
<asp:GridView ID="gvNotifications" runat="server" AutoGenerateColumns="False" DataKeyNames="NotificationID" CssClass="table table-hover" GridLines="None" AllowPaging="True" PageSize="10" EmptyDataText="No notification history found." OnRowCommand="gvNotifications_RowCommand" OnPageIndexChanging="gvNotifications_PageIndexChanging"> <Columns> <asp:BoundField DataField="NotificationID" HeaderText="ID" /> <asp:BoundField DataField="Title" HeaderText="Title" /> <asp:BoundField DataField="NotificationType" HeaderText="Type" /> <asp:BoundField DataField="RecipientType" HeaderText="Recipient" /> <asp:BoundField DataField="TotalRecipients" HeaderText="Total" /> <asp:BoundField DataField="SuccessCount" HeaderText="Sent" /> <asp:BoundField DataField="FailedCount" HeaderText="Failed" /> <asp:BoundField DataField="CreatedBy" HeaderText="Created By" /> <asp:BoundField DataField="CreatedAt" HeaderText="Created At" DataFormatString="{0:dd-MMM-yyyy hh:mm tt}" /> <asp:TemplateField HeaderText="Details"> <ItemTemplate> <asp:LinkButton ID="lnkDetails" runat="server" Text="View Delivery" CssClass="btn btn-sm btn-outline-primary" CommandName="ViewDelivery" CommandArgument='<%# Eval("NotificationID") %>' CausesValidation="false" /> </ItemTemplate> </asp:TemplateField> </Columns> <PagerStyle CssClass="pagination-ys" /> </asp:GridView>
</div>
<div class="osr-bar" style="margin-top:18px"><div><h3 class="osr-h" style="margin:0">Parent-wise delivery status</h3><asp:Label ID="lblSelectedNotification" runat="server" CssClass="osr-hint" Text="Select a notification to view delivery details." /></div><div><asp:Button ID="btnRetryFailed" runat="server" Text="Retry Failed" CssClass="btn btn-danger" OnClick="btnRetryFailed_Click" OnClientClick="return confirm('क्या आप सभी Failed Parents को दोबारा Notification भेजना चाहते हैं?');" CausesValidation="false" /></div></div>
<div class="osr-card osr-grid">
<asp:GridView ID="gvDelivery" runat="server" AutoGenerateColumns="False" CssClass="table table-hover" GridLines="None" EmptyDataText="Select a notification to view parent-wise delivery status."> <Columns> <asp:BoundField DataField="DeliveryID" HeaderText="Delivery ID" /> <asp:BoundField DataField="ParentUser" HeaderText="Parent User" /> <asp:TemplateField HeaderText="Delivery Status"> <ItemTemplate> <asp:Label ID="lblDeliveryStatus" runat="server" Text='<%# Eval("Status") %>' CssClass='<%# If(Convert.ToString(Eval("Status")).ToLower() = "success", "status-success", "status-failed") %>' /> </ItemTemplate> </asp:TemplateField> <asp:BoundField DataField="FirebaseMessageID" HeaderText="Firebase Message ID" /> <asp:BoundField DataField="ErrorMessage" HeaderText="Error Message"> <ItemStyle CssClass="message-cell" /> </asp:BoundField> <asp:BoundField DataField="SentAt" HeaderText="Sent At" DataFormatString="{0:dd-MMM-yyyy hh:mm tt}" /> </Columns> </asp:GridView>
</div>
<div><asp:Label ID="lblMessage" runat="server" CssClass="osr-msg" /></div>
</div>
</asp:Content>
