<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Verify_Questions.aspx.vb" Inherits="Admin_StudentDetails_Verify_Questions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      <asp:Label ID="LBLType" runat="server" Text=""></asp:Label> Questions
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw osr-scroll" id="DivST" style="max-height:520px">
<table class="table">
  <thead><tr><th><asp:CheckBox ID="ChkSelectAllclass" runat="server"   onclick="ColorAll(this);"  /> S.No.</th><th>Question</th><th>Is Active</th></tr></thead>
  <tbody>
<asp:Repeater ID="RPTCLass" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td valign="top" align="left">
                                    <asp:CheckBox ID="Chkclass" runat="server" onclick="highlightRow('Tblclass');"></asp:CheckBox>
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Rowno")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td valign="top" align="left">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Question")%>'
                                        Visible="true"> </asp:Label>
                                    <asp:Label ID="LBLThoughtID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Qid")%>'
                                        Visible="False"> </asp:Label>
                                </td>
                                <td valign="top" align="left">
                                    <asp:CheckBox ID="CheckBox1" runat="server" Enabled="false" Checked='<%#DataBinder.Eval(Container.DataItem, "Varified")%>' />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="BtnActivate" runat="server" Text="Activate all selected" ToolTip="Slected Thoughts will be Activated"  CssClass="btn btn-primary"/>
  <asp:Button ID="btnDactivate" runat="server" Text="Deactivate all selected" ToolTip="Slected Thoughts will be deactivated" CssClass="btn btn-default" />
  <asp:Button ID="btnDelete" runat="server" Text="Delete all selected" ToolTip="Slected Thoughts will be deactivated" OnClientClick="return confirm('Are you sure you want to delete this question with all answers?')"  CssClass="btn btn-danger"/>
</div>
</div>
</asp:Content>
