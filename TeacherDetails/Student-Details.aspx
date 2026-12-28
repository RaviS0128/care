<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Student-Details.aspx.vb" Inherits="TeacherDetails_Student_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Student Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="pd-hero">
  <div class="pd-photo"><asp:Image ID="Image1" runat="server"   /></div>
  <div class="pd-who">
    <div class="pd-hi">Student profile</div>
    <h2><asp:Label ID="LBLNAme" runat="server" Text=""></asp:Label></h2>
    <div class="pd-chips"><span>🆔 Admission No. <b><asp:Label ID="LBLAdmissionNo" runat="server" Text=""></asp:Label></b></span></div>
    <div class="pd-more"><asp:Label ID="LBLSendSMS" runat="server" Text=""></asp:Label></div>
  </div>
</div>
<div class="pd-h" style="margin-top:0">Student details <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
<div class="pd-info">
  <div class="pd-i"><i>⚧</i><div><small>Gender</small><b><asp:Label ID="LblGender" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🩸</i><div><small>Blood Group</small><b><asp:Label ID="LblBloodGroup" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🕊️</i><div><small>Religion</small><b><asp:Label ID="LBLRlegion" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🌍</i><div><small>Nationality</small><b><asp:Label ID="LblNtionality" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🚌</i><div><small>Transport</small><b><asp:Label ID="LblTransport" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>👫</i><div><small>Sibling</small><b><asp:Label ID="Lblsibling" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🎂</i><div><small>Date of Birth</small><b><asp:Label ID="LBLDOB" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🎓</i><div><small>Date of Admission</small><b><asp:Label ID="LBLDOA" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i wide"><i>🏠</i><div><small>Address</small><b><asp:Label ID="LBLAddress" runat="server" Text=""></asp:Label></b></div></div>
</div>
<div class="d-grid d-cols" style="margin-top:22px">
<div class="d-card d-6"><h3>Father details</h3><div class="pd-info" style="grid-template-columns:1fr">
  <div class="pd-i"><i>👨</i><div><small>Name</small><b><asp:Label ID="LBLFatherName" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>💼</i><div><small>Profession</small><b><asp:Label ID="LblFatherProfession" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🏷️</i><div><small>Designation</small><b><asp:Label ID="LblFdesig" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🎂</i><div><small>Date of Birth</small><b><asp:Label ID="LblFdob" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🏠</i><div><small>Residential Address</small><b><asp:Label ID="LblFrAddress" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🏢</i><div><small>Office Address</small><b><asp:Label ID="LblFOAddress" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Email 1</small><b><asp:Label ID="LBLFatherEmail" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Email 2</small><b><asp:Label ID="LblFEmail2" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📞</i><div><small>Mobile 1</small><b><asp:Label ID="LBLFatherMobile" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📱</i><div><small>Mobile 2</small><b><asp:Label ID="LblFMobile2" runat="server" Text=""></asp:Label></b></div></div>
</div></div>
<div class="d-card d-6"><h3>Mother details</h3><div class="pd-info" style="grid-template-columns:1fr">
  <div class="pd-i"><i>👩</i><div><small>Name</small><b><asp:Label ID="LblMotherName" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🏷️</i><div><small>Designation</small><b><asp:Label ID="LblMdesig" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🎂</i><div><small>Date of Birth</small><b><asp:Label ID="LblMDob" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🏠</i><div><small>Residential Address</small><b><asp:Label ID="LblMRAddress" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>🏢</i><div><small>Office Address</small><b><asp:Label ID="LblMOAddress" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Email 1</small><b><asp:Label ID="LBLMotherEmail" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Email 2</small><b><asp:Label ID="LblMEmail2" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📞</i><div><small>Mobile 1</small><b><asp:Label ID="LblmotherMobile" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📱</i><div><small>Mobile 2</small><b><asp:Label ID="LblMmobile2" runat="server" Text=""></asp:Label></b></div></div>
</div></div>
</div>
<div class="pd-h" style="margin-top:0">Contact</div>
<div class="pd-info">
  <div class="pd-i"><i>💍</i><div><small>Parent Anniversary Date</small><b><asp:Label ID="LblPADate" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>👤</i><div><small>Contact Person</small><b><asp:Label ID="LblContactPerson" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>📞</i><div><small>Contact Mobile No</small><b><asp:Label ID="LBLMob" runat="server" Text=""></asp:Label></b></div></div>
  <div class="pd-i"><i>✉️</i><div><small>Contact Email</small><b><asp:Label ID="LblConEmail" runat="server" Text=""></asp:Label></b></div></div>
</div>
<asp:Label ID="Label1" runat="server" Text=""></asp:Label>
</div>
</asp:Content>
