<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="My-Profile.aspx.vb" Inherits="TeacherDetails_My_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    My Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="pd-hero">
  <div class="pd-photo"><asp:Image ID="Image1" runat="server"  /></div>
  <div class="pd-who">
    <h2><asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></h2>
    <div class="pd-chips"></div>
    <div class="pd-more"><asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label></div>
  </div>
</div>
<div class="pd-h" style="margin-top:0">Personal details</div>
<div class="pd-info">
  <div class="pd-i"><i>👤</i><div><small>First Name</small><b><asp:Label ID="LBLFname" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>👤</i><div><small>Middle Name</small><b><asp:Label ID="LBLMidName" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>👤</i><div><small>Last Name</small><b><asp:Label ID="LblLastName" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>⚧</i><div><small>Gender</small><b><asp:Label ID="LBLGender" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🎂</i><div><small>Date of Birth</small><b><asp:Label ID="LBLDob" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>💍</i><div><small>Marital Status</small><b><asp:Label ID="LblM_UM" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>👨</i><div><small>Father / Husband's Name</small><b><asp:Label ID="LBLHFNAME" runat="server" Text=""></asp:Label></b></div></div>
</div>
<div class="pd-h">Contact</div>
<div class="pd-info">
  <div class="pd-i"><i>📞</i><div><small>Mobile 1</small><b><asp:Label ID="LBLMob" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📱</i><div><small>Mobile 2</small><b><asp:Label ID="LBLmob2" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>☎️</i><div><small>Home Phone</small><b><asp:Label ID="LBLHomePhone" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🚨</i><div><small>Emergency Mobile No.</small><b><asp:Label ID="LBLEmer" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📞</i><div><small>Father / Husband's Mobile</small><b><asp:Label ID="LBLHFmobno" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Email 1</small><b><asp:Label ID="LBLEmail" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Email 2</small><b><asp:Label ID="LBLemail2" runat="server" Text=""></asp:Label></b></div></div>
</div>
<div class="pd-h">Address</div>
<div class="pd-info">
  <div class="pd-i wide"><i>🏠</i><div><small>Address</small><b><asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label></b></div></div>
  <div class="pd-i wide"><i>🏡</i><div><small>Permanent Address</small><b><asp:Label ID="LBLPaddress" runat="server" Text=""></asp:Label></b></div></div>
</div>
<div class="pd-h">Job</div>
<div class="pd-info">
  <div class="pd-i"><i>📅</i><div><small>Date of Joining</small><b><asp:Label ID="LblDOJ" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🎉</i><div><small>Date of Anniversary</small><b><asp:Label ID="LBLDO_A" runat="server" Text=""></asp:Label></b></div></div>
</div>
</div>
</asp:Content>
