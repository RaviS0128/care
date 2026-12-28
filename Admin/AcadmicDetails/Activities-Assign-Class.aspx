<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Activities-Assign-Class.aspx.vb" Inherits="Admin_AcadmicDetails_Activities_Assign_Class" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Assign Activities To Class
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Assign activity to classes</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Activity</label>
      <asp:DropDownList ID="LstActivity" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f full">
      <label>Select Class</label>
      <div class="osr-scroll" id="DivST">
<table class="table">
                                    <thead class="thead-inverse">
                                        <tr>
                                            <th>
                                                <asp:CheckBox ID="ChkSelectAllclass" runat="server" onclick="ColorAll(this);" />
                                                Select    </th>
                                            <th>Class </th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="RPTCLass" runat="server">
                                            <ItemTemplate>
                                                <tr>
                                                    <td align="left" style="padding-left: 5px;">
                                                        <asp:CheckBox ID="Chkclass" runat="server" onclick="highlightRow('Tblclass');"></asp:CheckBox>
                                                    </td>
                                                    <td align="left" style="padding-left: 5px;">
                                                        <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CLassID")%>'
                                                            Visible="false"> </asp:Label>
                                                        <asp:Label ID="LBLCLass" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ClassName")%>'
                                                            Visible="true"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </tbody>
                                </table>
</div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstActivity" Display="None" ErrorMessage="Select Activity" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>Master Activity  </th>
                        <th>Class </th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ActivityTitle")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CLassName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
</div>
</div>
</asp:Content>
