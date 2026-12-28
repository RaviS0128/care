<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Change-Password.aspx.vb" Inherits="TeacherDetails_Change_Password" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Change Password
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="osr-card" style="max-width:520px">
  <h3 class="osr-h">Change your password</h3>
  <div class="osr-form" style="grid-template-columns:1fr">
    <div class="osr-f">
      <label>Old Password</label>
      <asp:TextBox ID="txtoldpassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>New Password</label>
      <asp:TextBox ID="txtpassword" TextMode="Password" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Confirm Password</label>
      <asp:TextBox ID="txtpasswordRetype" TextMode="Password" runat="server" CssClass="form-control"></asp:TextBox>
      <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" ControlToValidate="txtpasswordRetype" ErrorMessage="<br>Please Enter confirm password." />
      <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="<br>Password and confirm Password do not match.Please enter valid password." ControlToCompare="txtpassword" ControlToValidate="txtpasswordRetype"></asp:CompareValidator>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnchangepassword" runat="server" Text="Change Password" CssClass="btn btn-primary" />
    <asp:Label CssClass="osr-msg" ID="lblmessage" runat="server"></asp:Label>
  </div>
</div>
</div>
</asp:Content>
