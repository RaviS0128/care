<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Leave-Application-List.aspx.vb" Inherits="Admin_Attandence_Leave_Application_List" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Leave Application List
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-bar"><asp:Label ID="LBLMsg" runat="server" Text="" CssClass="osr-msg"></asp:Label></div>
<div class="osr-card osr-tw osr-scroll" style="max-height:520px">
<table class="table" id="TblReceivers">
  <thead>
    <tr>
      <th><asp:CheckBox ID="ChkSelectAll" runat="server" onclick="ColorAll1(this);" /> App. No</th>
      <th>Date</th><th>Class</th><th>Name</th><th>For-Days</th><th>Approve</th><th>Answered</th><th>Mobile</th>
    </tr>
  </thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr runat="server" id="TR1">
                                <td align="left">
                                    <asp:CheckBox ID="chkselect" runat="server" onclick="highlightRow1('TblReceivers');" />
                                    <asp:Label ID="Daytype" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "AplicationID")%>'
                                        Visible="true"> </asp:Label>
                                         <asp:Label ID="LBLUser" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "UserId")%>'
                                        Visible="False"> </asp:Label>
                                         <asp:Label ID="LBLUserName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LeaveSubmitedBy")%>'
                                        Visible="False"> </asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ApDate")%>'
                                        Visible="true"> </asp:Label>
                                         <asp:Label ID="LBLFromDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DateFrom")%>'
                                        Visible="false"> </asp:Label>
                                         <asp:Label ID="LBLTodate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DateTo")%>'
                                        Visible="false" > </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CLassName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="LBLStudentName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StudentName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="LBLTotalDays" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "TotalDays")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:CheckBox ID="Chkaproved" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "IsAproved")%>' />
                                </td>
                                <td align="left">
                                    <asp:CheckBox ID="CheckBox2" runat="server" Enabled="false" Checked='<%#DataBinder.Eval(Container.DataItem, "IsaNSWERED")%>' />
                                </td>
                                 <td align="left">
                                    <asp:Label ID="LBLMobNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ContactMob")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="Button1" runat="server" Text="Answer All" CssClass="btn btn-primary" />
  <asp:Button ID="Button2" runat="server" Text="Show Printable" CssClass="btn btn-default" />
  <asp:Button ID="Button3" runat="server" Text="Send SMS" CssClass="btn btn-primary" />
  <asp:Button ID="Button4" runat="server" Text="Make Un-answered" CssClass="btn btn-default" />
</div>
</div>
</asp:Content>
