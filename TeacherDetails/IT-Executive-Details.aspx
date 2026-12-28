<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="IT-Executive-Details.aspx.vb" Inherits="TeacherDetails_IT_Executive_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    IT Executive Details
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="pd-hero">
  <div class="pd-photo"><asp:Image ID="Image1" runat="server"  /></div>
  <div class="pd-who">
    <h2><asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></h2>
    <div class="pd-chips"><span>💻 IT Executive</span></div>
    <div class="pd-more"><asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label></div>
  </div>
</div>
<div class="pd-info">
  <div class="pd-i"><i>📞</i><div><small>Mobile No.</small><b><asp:Label ID="LBLMob" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📱</i><div><small>Other Mobile No.</small><b><asp:Label ID="LBLmob2" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>☎️</i><div><small>Home Phone</small><b><asp:Label ID="LBLHomePhone" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Email Id</small><b><asp:Label ID="LBLEmail" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Other Email Id</small><b><asp:Label ID="LBLemail2" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i wide"><i>🏠</i><div><small>Address</small><b><asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label></b></div></div>
</div>
</div>
</asp:Content>
