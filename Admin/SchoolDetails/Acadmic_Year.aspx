<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Acadmic_Year.aspx.vb" Inherits="Admin_SchoolDetails_Acadmic_Year" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Academic Year
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Academic year</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-f">
      <label>Academic year</label>
      <asp:TextBox ID="TXTAcadYear" runat="server" CssClass="form-control" ></asp:TextBox>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Active</label>
      <div class="osr-chk"><asp:CheckBox ID="ChActive" runat="server" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TXTAcadYear" Display="None" ErrorMessage="Enter Acadmic Year" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>S.No.</th><th>Academic Year</th><th>Active</th><th>Edit</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                 <th scope="row"> 
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "YrID")%>'
                                        Visible="true"> </asp:Label>
                                </th>
                                <td >
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Academic_Year")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td >
                                    <asp:CheckBox ID="CheckBox1" runat="server" Enabled="false" Checked='<%#DataBinder.Eval(Container.DataItem, "IsCur")%>' />
                                </td>
                                <td>
                                    <a href="Acadmic_Year.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "YrID")%>&Page=<%#PageNo %>">
                                        <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                </td>
                                <td>
                                    <a href="Acadmic_Year.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "YrID")%>&Page=<%#PageNo %>"
                                        onclick="return confirm('Are you sure you want to delete this record?')"><span class="osr-ico osr-d" title="Delete">🗑️</span></a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
</div>
</asp:Content>
