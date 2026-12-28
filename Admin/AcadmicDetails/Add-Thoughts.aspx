<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Thoughts.aspx.vb" Inherits="Admin_AcadmicDetails_Add_Thoughts" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Add  Thoughts
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Thought of the day</h3>
  <div class="osr-form">
    <div class="osr-f full">
      <label>Thought</label>
      <div class="osr-editor"><cc1:Editor ID="txtThought" runat="server" Width="100%" Height="200px" /></div>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Entered By</label>
      <asp:TextBox ID="txtThoughtBY" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Status</label>
      <div class="osr-chk"><asp:CheckBox ID="Chkactive" runat="server" Text="Active" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw osr-scroll" id="DivST" style="max-height:500px">
<table class="table">
                    <thead class="thead-inverse">
                        <tr>
                            <th>
                                <asp:CheckBox ID="ChkSelectAllclass" runat="server" onclick="ColorAll(this);" /></th>
                            <th>Thought </th>
                            <th>Entered By </th>
                            <th>Is Active</th>
                            <th>Edit</th>
                            <th>Delete</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="RPTCLass" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="Chkclass" runat="server" onclick="highlightRow('Tblclass');"></asp:CheckBox>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ThoughtTxt")%>'
                                            Visible="true"> </asp:Label>
                                        <asp:Label ID="LBLThoughtID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "thoughtId")%>'
                                            Visible="False"> </asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Entered_by")%>'
                                            Visible="true"> </asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:CheckBox ID="CheckBox1" runat="server" Enabled="false" Checked='<%#DataBinder.Eval(Container.DataItem, "active")%>' />
                                    </td>
                                    <td align="center">
                                        <a href="Add-Thoughts.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "thoughtId")%>&Page=<%#PageNo %>">
                                            <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                    </td>
                                    <td align="center">
                                        <a href="Add-Thoughts.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "thoughtId")%>&Page=<%#PageNo %>"
                                            onclick="return confirm('Are you sure you want to delete this record?')">
                                            <span class="osr-ico osr-d" title="Delete">🗑️</span></a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="BtnActivate" runat="server" CssClass="btn btn-primary" Text="Activate all selected" ToolTip="Slected Thoughts will be Activated" />
  <asp:Button ID="btnDactivate" runat="server" CssClass="btn btn-default" Text="Deactivate all selected" ToolTip="Slected Thoughts will be deactivated" />
</div>
</div>
</asp:Content>
