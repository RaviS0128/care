<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Activity-Master.aspx.vb" Inherits="Admin_AcadmicDetails_Activity_Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Activity Master
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Activity calendar title</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Activity Calendar Title</label>
      <asp:TextBox ID="TxtTitle" runat="server" CssClass="form-control"></asp:TextBox><asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TxtTitle" Display="None" ErrorMessage="Enter Title" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>S.No. </th>
                        <th>Activity Title  </th>
                        <th>Edit</th>
                        <th>Delete</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr
                                runat="server" id="TR1">
                                <td align="center">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RowNo")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ActivityTitle")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center">
                                    <a href="Activity-Master.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "MstId")%>&Page=<%#PageNo %>">
                                        <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                </td>
                                <td align="center">
                                    <a href="Activity-Master.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "MstId")%>&Page=<%#PageNo %>"
                                        onclick="return confirm('Are you sure you want to delete this record?')">
                                        <span class="osr-ico osr-d" title="Delete">🗑️</span></a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
</div>
</div>
</asp:Content>
