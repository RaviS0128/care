<%@ Page Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false"
    Title="NewSaveNotices" CodeFile="NewSaveNotices.aspx.vb" Inherits="admin_notices"
     %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="header" runat="Server">
   Notices
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" runat="Server">
<div class="osr-page">
<div><asp:Label CssClass="osr-msg" ID="lblWarning" runat="server" Text=""></asp:Label></div>
<div class="osr-card">
  <h3 class="osr-h">Notice</h3>
  <div class="osr-form">
    <div class="osr-f full">
      <label>News Heading</label>
      <asp:TextBox ID="txtnewsheading" runat="server"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Date</label>
      <asp:TextBox ID="txtdate" runat="server" Visible="true"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CExtender1" runat="server" TargetControlID="txtdate" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Active</label>
      <div class="osr-chk"><asp:CheckBox ID="chkactive" runat="server" /></div>
    </div>
    <div class="osr-f full">
      <label>News / Notice</label>
      <div class="osr-editor"><cc1:Editor ID="txtediter" runat="server" Height="300px" /></div>
    </div>
    <div class="osr-f">
      <label>Select file</label>
      <asp:FileUpload ID="fileDownload" runat="server"  />
      <asp:Label ID="lblpath" runat="server" Text=""></asp:Label>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="save_btn" CssClass="btn btn-primary" runat="server" Text="Save" />
    <asp:Button ID="cancel_btn" CssClass="btn btn-default" runat="server" Text="Cancel" />
  </div>
</div>
<h3 class="osr-h" style="margin:0 0 8px">Total records found</h3>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>ID</th><th>Heading</th><th>Active</th><th>Edit</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server" >
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <%#DataBinder.Eval(Container.DataItem, "News_Id")%>
                                </td>
                                <td align="left">
                                    <%#DataBinder.Eval(Container.DataItem, "NHeading")%>
                                </td>
                                 <td align="left">
                                       <asp:CheckBox ID="chkactive" Checked='<%#DataBinder.Eval(Container.DataItem, "action")%>' runat="server" />
                                </td>
                                <td align="left">
                                    <a class="osr-btn-sm" href="NewSaveNotices.aspx?Edite=<%#DataBinder.Eval(Container.DataItem, "News_Id")%>">
                                        Edit</a>
                                </td>
                                <td align="left">
                                    <a class="osr-btn-sm" href="NewSaveNotices.aspx?Delete=<%#DataBinder.Eval(Container.DataItem, "News_Id")%>"
                                        onclick="return confirm('Are you sure you want to delete this record?')">Delete</a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
</div>
</asp:Content>
