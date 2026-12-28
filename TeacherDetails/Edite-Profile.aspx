<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Edite-Profile.aspx.vb" Inherits="TeacherDetails_Edit_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Edit Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Edit profile</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-sec">Personal</div>
    <div class="osr-f">
      <label>Name</label>
      <asp:TextBox ID="TXTName" runat="server" CssClass="form-control"  ></asp:TextBox>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>First Name</label>
      <asp:TextBox ID="TXTFirstName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Middle Name</label>
      <asp:TextBox ID="TXTMidName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Last Name</label>
      <asp:TextBox ID="TXTLastName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Gender</label>
      <div class="osr-chk"><asp:RadioButton ID="RdoMale" runat="server" Checked="true" Text="Male" GroupName="G" />
      <asp:RadioButton ID="RdoFemale" runat="server" Text="Female" GroupName="G" /></div>
    </div>
    <div class="osr-f">
      <label>Marital Status</label>
      <div class="osr-chk"><asp:RadioButton ID="RdoMarried" runat="server" GroupName="M" Text="Married" Checked="true"  />
      <asp:RadioButton ID="RdoUnmarried" runat="server" GroupName="M" Text="Unmarried" /></div>
    </div>
    <div class="osr-f">
      <label>Date of Birth</label>
      <asp:TextBox ID="txtdateofadm" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtdateofadm" FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Religion</label>
      <asp:DropDownList ID="LstRelegion" runat="server"  CssClass="form-control"  > </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Photo</label>
      <asp:Label ID="LblPhotoshow" runat="server" Text=""></asp:Label>
      <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false"></asp:Label>
    </div>
    <div class="osr-sec">Contact</div>
    <div class="osr-f">
      <label>Mobile</label>
      <asp:TextBox ID="TXTMobile" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Mobile 2</label>
      <asp:TextBox ID="TxtMobile2" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Home Phone</label>
      <asp:TextBox ID="TxtHomePhone" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Email 1</label>
      <asp:TextBox ID="TxtEmail1" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Email 2</label>
      <asp:TextBox ID="TxtEmail2" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Emergency Mobile No.</label>
      <asp:TextBox ID="TxtEmergencyMob" runat="server"  CssClass="form-control"  ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Address</label>
      <asp:TextBox ID="TXTAddress" runat="server" CssClass="form-control"  ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Permanent Address</label>
      <asp:TextBox ID="TxtPaddress" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-sec">Family and job</div>
    <div class="osr-f">
      <label>Father / Husband's Name</label>
      <asp:TextBox ID="TxtFHName" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Father / Husband's Mobile No.</label>
      <asp:TextBox ID="TxtFHMob" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Date of Anniversary</label>
      <asp:TextBox ID="TxtdateOfAniversary" runat="server" CssClass="form-control"  ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="TxtdateOfAniversary" FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Date of Joining</label>
      <asp:TextBox ID="TxtDateOfJoin" runat="server" CssClass="form-control"  ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDateOfJoin" FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TXTName" Display="None" ErrorMessage="Enter Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TXTAddress" Display="None" ErrorMessage="Enter Address" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TXTMobile" Display="None" ErrorMessage="Enter Mobile" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender3" TargetControlID="RequiredFieldValidator4" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="LstRelegion" Display="None" ErrorMessage="Select Relegion" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender5" TargetControlID="RequiredFieldValidator6" HighlightCssClass="validatorCalloutHighlight" />
</div>
</div>
</asp:Content>
