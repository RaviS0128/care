<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Teachers-Details.aspx.vb" Inherits="TeacherDetails_Teachers_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
Teacher

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
<div class="osr-page">
<div class="pd-hero">
  <div class="pd-photo"><asp:Image ID="Image1" runat="server" /></div>
  <div class="pd-who">
    <div class="pd-hi">Teacher</div>
    <h2><asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></h2>
    <div class="pd-more"><asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label></div>
  </div>
</div>
</div>
</asp:Content>
