<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Delete_Users.aspx.vb" Inherits="Admin_LoginDetails_Delete_Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Delete Users
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Delete user</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>User Id</label>
      <asp:TextBox ID="TxtOldId" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="Button1" runat="server" Text="Delete User" CssClass="btn btn-danger" OnClientClick="return confirm('Delete this user permanently?');" />
    <asp:Label ID="LBLMsg" runat="server" Text="" CssClass="osr-msg"></asp:Label>
  </div>
</div>
</div>
</asp:Content>
