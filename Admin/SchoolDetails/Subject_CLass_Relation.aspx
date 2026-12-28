<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Subject_CLass_Relation.aspx.vb" Inherits="Admin_SchoolDetails_Subject_CLass_Relation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Assign Subject To Class
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select class</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" AutoPostBack="true" CssClass="form-control" > </asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
  </div>
</div>
<h3 class="osr-h" style="margin:0 0 8px">Select subject</h3>
<div class="osr-card osr-tw osr-scroll" style="max-height:420px">
<table class="table">
  <thead><tr><th>Subject No</th><th>Subject</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater2" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td align="left" style="padding-left: 5px;">
                                                <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectId")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SLNO")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:CheckBox ID="chkselect" runat="server" />
                                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="btnsave" runat="server" Text="Save New" CssClass="btn btn-primary" />
  <asp:Button ID="btnaddsave" runat="server" Text="Add and Save" CssClass="btn btn-default"/>
  <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
</div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
<h3 class="osr-h" style="margin:18px 0 8px">Subjects of this class</h3>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>Subject No</th><th>Subject</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SLNO")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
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
