<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Show_Modification_Requests.aspx.vb" Inherits="Admin_StudentDetails_Show_Modification_Requests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card osr-prof">
  <asp:Image ID="Image1" runat="server" BorderColor="Gold" BorderWidth="5" />
  <div><b><asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></b><div class="osr-hint">Profile <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div></div>
</div>
<div class="osr-card osr-tw osr-cmp">
<table class="table" id="osrCmp">
<thead><tr><th>Field</th><th>Old Details<asp:Label ID="LBLStId" runat="server" Text="" Visible="true"></asp:Label></th><th>Updated Details<asp:Label ID="LBLParentLogin" runat="server" Text="" Visible="false"></asp:Label></th></tr></thead>
<tbody>
<tr class="osr-g"><td colspan="3">Student</td></tr>
<tr><td>Student name</td><td><asp:Label ID="LBLStname" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLStname0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Admission No</td><td><asp:Label ID="LBLAdmissionNo" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLAdmissionNo0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Gender</td><td><asp:Label ID="LblGender" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblGender0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Blood Group</td><td><asp:Label ID="LblBloodGroup" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblBloodGroup0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Religion</td><td><asp:Label ID="LBLRlegion" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLRlegion0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Nationality</td><td><asp:Label ID="LblNtionality" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblNtionality0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Transport</td><td><asp:Label ID="LblTransport" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblTransport0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Sibling</td><td><asp:Label ID="Lblsibling" runat="server" Text=""></asp:Label></td><td><asp:Label ID="Lblsibling0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Address</td><td><asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label></td><td><asp:Label ID="LBLAddress0" runat="server" Text="Label"></asp:Label></td></tr>
<tr><td>Date Of Birth</td><td><asp:Label ID="LBLDOB" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLDOB0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Date Of Admission</td><td><asp:Label ID="LBLDOA" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLDOA0" runat="server" Text=""></asp:Label></td></tr>
<tr class="osr-g"><td colspan="3">Father</td></tr>
<tr><td>Father's Name</td><td><asp:Label ID="LBLFatherName" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLFatherName0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Profession</td><td><asp:Label ID="LblFatherProfession" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblFatherProfession0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Designation</td><td><asp:Label ID="LblFdesig" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblFdesig0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Date of Birth</td><td><asp:Label ID="LblFdob" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblFdob0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Residential Address</td><td><asp:Label ID="LblFrAddress" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblFrAddress0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Office Address</td><td><asp:Label ID="LblFOAddress" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblFOAddress0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Email 1</td><td><asp:Label ID="LBLFatherEmail" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLFatherEmail0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Email 2</td><td><asp:Label ID="LblFEmail2" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblFEmail3" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Mobile 1</td><td><asp:Label ID="LBLFatherMobile" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLFatherMobile0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Father's Mobile 2</td><td><asp:Label ID="LblFMobile2" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblFMobile3" runat="server" Text=""></asp:Label></td></tr>
<tr class="osr-g"><td colspan="3">Mother</td></tr>
<tr><td>Mother's Name</td><td><asp:Label ID="LblMotherName" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMotherName0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Profession</td><td><asp:Label ID="LblMotherProfession" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMotherProfession0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Designation</td><td><asp:Label ID="LblMdesig" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMdesig0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Date of Birth</td><td><asp:Label ID="LblMDob" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMDob0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Residential Address</td><td><asp:Label ID="LblMRAddress" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMRAddress0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Office Address</td><td><asp:Label ID="LblMOAddress" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMOAddress0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Email 1</td><td><asp:Label ID="LBLMotherEmail" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLMotherEmail0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Email 2</td><td><asp:Label ID="LblMEmail2" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMEmail3" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Mobile 1</td><td><asp:Label ID="LblmotherMobile" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblmotherMobile0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Mother's Mobile 2</td><td><asp:Label ID="LblMmobile2" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblMmobile3" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Parent Anniversary Date</td><td><asp:Label ID="LblPADate" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblPADate0" runat="server" Text=""></asp:Label></td></tr>
<tr class="osr-g"><td colspan="3">Contact</td></tr>
<tr><td>Contact Person</td><td><asp:Label ID="LblContactPerson" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblContactPerson0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Contact Mobile No</td><td><asp:Label ID="LBLMob" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LBLMob0" runat="server" Text=""></asp:Label></td></tr>
<tr><td>Contact Email</td><td><asp:Label ID="LblConEmail" runat="server" Text=""></asp:Label></td><td><asp:Label ID="LblConEmail0" runat="server" Text=""></asp:Label></td></tr>
</tbody>
</table>
</div>
<script>(function(){var r=document.querySelectorAll("#osrCmp tbody tr");for(var i=0;i<r.length;i++){var c=r[i].cells;if(c.length==3){var a=(c[1].textContent||"").replace(/\s+/g," ").trim(),b=(c[2].textContent||"").replace(/\s+/g," ").trim();if(a!==b)r[i].className+=" osr-diff";}}})();</script>
<div class="osr-card">
  <h3 class="osr-h">Decision</h3>
  <div><asp:Label ID="LBLInformation" runat="server" Text="Label"></asp:Label></div>
  <div class="osr-form" style="margin-top:12px">
    <div class="osr-f full">
      <label><asp:Label ID="Label1" runat="server" Text="Reason of Rejection"></asp:Label></label>
      <asp:TextBox ID="txtReason" runat="server"></asp:TextBox>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button CssClass="btn btn-primary" ID="Button1" runat="server" Text="Accept" ValidationGroup="no" />
    <asp:Button CssClass="btn btn-danger" ID="Button2" runat="server" Text="Reject" />
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtReason" Display="None" ErrorMessage="Enter The Reason to reject" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
</div>
</div>
</asp:Content>
