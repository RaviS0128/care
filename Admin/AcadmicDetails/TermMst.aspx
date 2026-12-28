<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="TermMst.aspx.vb" Inherits="Admin_SchoolDetails_Acadmic_Year" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Add Term
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Term</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Term Name</label>
      <asp:TextBox ID="TXTAcadYear" runat="server" CssClass="form-control"></asp:TextBox><asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TXTAcadYear" Display="None" ErrorMessage="Enter Term Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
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
      <th> Term Name </th>
        <th> Edit</th>
        <th> Delete</th>
    </tr>
  </thead>
                          <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                 <th scope="row"> 
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tid")%>'
                                        Visible="true"> </asp:Label>
                                </th>
                                <td >
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Term")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <a href="TermMst.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "tid")%>&Page=<%#PageNo %>">
                                        <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                </td>
                                <td>
                                    <a href="TermMst.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "tid")%>&Page=<%#PageNo %>"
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
