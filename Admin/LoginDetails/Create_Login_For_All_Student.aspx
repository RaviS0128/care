<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Create_Login_For_All_Student.aspx.vb" Inherits="Admin_LoginDetails_Create_Login_For_All_Student" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Create  logins For All Student
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card osr-hero">
  <div class="osr-hero-ic">🎓</div>
  <h3 class="osr-h">Create logins for all students</h3>
  <p>Creates a student login and a parent login for every student, with a new password for each.</p>
  <div class="osr-warn">⚠️ Existing student and parent logins will be deleted and recreated with new passwords. Passwords already given out will stop working.</div>
  <asp:Button ID="btnUpdate" runat="server" Text="Create Logins For All Students" CssClass="btn btn-primary" OnClientClick="return confirm('Create new logins and passwords for ALL students and parents? Existing passwords will stop working.');" />
  <asp:Label ID="lblmsg" runat="server" CssClass="osr-msg"></asp:Label>
</div>
</div>
</asp:Content>
