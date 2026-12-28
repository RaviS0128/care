<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Assion_RoleNo_DOB_AddmissionNo.aspx.vb" Inherits="Admin_StudentDetails_Assion_RoleNo_DOB_AddmissionNo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Assign Roll No. Dob and Addmission No
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select class</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" AutoPostBack="true"  CssClass="form-control" > </asp:DropDownList>
    </div>
  </div>
</div>
<h3 class="osr-h" style="margin:0 0 8px">Select students</h3>
<div class="osr-card osr-tw osr-scroll" style="max-height:520px">
<table class="table">
  <thead><tr><th>S.No</th><th>Name</th><th>Roll No <asp:Button ID="Btnassign" runat="server" Text="Assign (auto)"  CssClass="btn btn-primary btn-sm"></asp:Button></th><th>Dob</th><th>Admission No.</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater2" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td align="left">
                                                <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:TextBox ID="TxtRollNo" runat="server" CssClass="form-control" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'></asp:TextBox>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="TxtDob" runat="server" CssClass="form-control" Text='<%#DataBinder.Eval(Container.DataItem, "StDOB")%>'></asp:TextBox>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox ID="TxtAddno" runat="server" CssClass="form-control" Text='<%#DataBinder.Eval(Container.DataItem, "AdmissionNo")%>'></asp:TextBox>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary" />
  <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
</div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
</div>
</asp:Content>
