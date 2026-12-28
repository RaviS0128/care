<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="VERIFY-STUDENT-DETAILS.aspx.vb" Inherits="Admin_StudentDetails_VERIFY_STUDENT_DETAILS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Verify Student Details
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select class</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control" AutoPostBack="true"   > </asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
  </div>
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<asp:Repeater ID="Repeater1" runat="server">
<ItemTemplate>
<div class="osr-card">
  <div class="osr-stc">
    <div class="osr-photo">
      <div class="osr-no">#<asp:Label ID="LBLSlNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>'></asp:Label></div>
      <asp:Label ID="Img1" runat="server" Text=""></asp:Label>
      <asp:Label ID="Img2" runat="server" Text=""></asp:Label>
      <div class="osr-chk"><asp:CheckBox ID="chkImg" runat="server" Text="Make No Image / Default Image " /></div>
    </div>
    <div>
      <div class="osr-form osr-form-3">
        <div class="osr-sec">Student</div>
    <div class="osr-f">
          <label>Name</label>
      <asp:TextBox ID="TxtName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'  CssClass="form-control" ></asp:TextBox>
          <asp:Label ID="LBLId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StId")%>' Visible="false"></asp:Label>
    </div>
    <div class="osr-f">
          <label>Address</label>
      <asp:TextBox ID="TextAddress" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StAddrres")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Date of Birth</label>
      <asp:TextBox ID="txtdob" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Date of Admission</label>
      <asp:TextBox ID="txtdoad" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Admission No.</label>
      <asp:TextBox ID="txtadmission" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "AdmissionNo")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Gender</label>
      <div class="osr-chk"><asp:RadioButton ID="RadioButton1" runat="server" Text="Male" GroupName="sex"  />
          <asp:RadioButton ID="RadioButton2" runat="server" Text="Female" GroupName="sex" /></div>
    </div>
    <div class="osr-f">
          <label>Email Id</label>
      <asp:TextBox ID="Txt_S_Email" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Student_Email")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Religion</label>
      <asp:TextBox ID="txtrelegion" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Relegion")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Blood Group</label>
      <asp:TextBox ID="TxtBloodGr" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BloodGroup")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Nationality</label>
      <asp:TextBox ID="Txtnationlity" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Nationality")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Student Contact</label>
      <asp:TextBox ID="TxtStConPhone" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StContact")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Transport</label>
      <div class="osr-chk"><asp:RadioButton ID="rdotrans1" runat="server" Text="Self" GroupName="trans"  />
          <asp:RadioButton ID="rdotrans2" runat="server" Text="School" GroupName="trans" /></div>
    </div>
    <div class="osr-f">
          <label>Sibling</label>
      <div class="osr-chk"><asp:RadioButton ID="rdoSibling1" runat="server" Text="Yes" GroupName="sib" />
          <asp:RadioButton ID="rdoSibling2" runat="server" Text="No" GroupName="sib" Checked="true" /></div>
    </div>
        <div class="osr-sec">Father</div>
    <div class="osr-f">
          <label>Name</label>
      <asp:TextBox ID="txtFname" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Date of Birth</label>
      <asp:TextBox ID="txtfatherdob" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Residential Address</label>
      <asp:TextBox ID="txtfatherRAd" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherRAddress")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Office Address</label>
      <asp:TextBox ID="txtfatherOAd" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherOfficeAddress")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Email</label>
      <asp:TextBox ID="txtfatheremail" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherEmail1")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Mobile</label>
      <asp:TextBox ID="txtFathermob" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherPhone")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Profession</label>
      <asp:TextBox ID="FatherProfession" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherProfession")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Designation</label>
      <asp:TextBox ID="TxtFatherdesig" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherDesignation")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Email 2</label>
      <asp:TextBox ID="txtFatherEmail2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherEmail2")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Mobile 2</label>
      <asp:TextBox ID="txtFatherMob2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, " FatherMob2")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
        <div class="osr-sec">Mother</div>
    <div class="osr-f">
          <label>Name</label>
      <asp:TextBox ID="txtmName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherName")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Date of Birth</label>
      <asp:TextBox ID="txtmdob" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Email</label>
      <asp:TextBox ID="txtmemail" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherEmail1")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Mobile</label>
      <asp:TextBox ID="txtmmob" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherPhone")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Residential Address</label>
      <asp:TextBox ID="TxtmRAD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherRAddress")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Office Address</label>
      <asp:TextBox ID="txtmOAD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherOfficeAddress")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Profession</label>
      <asp:TextBox ID="txtmprof" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "motherProfession")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Designation</label>
      <asp:TextBox ID="TxtMotherDesig" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherDesignation")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Email 2</label>
      <asp:TextBox ID="TxtMotherEmail2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherEmail2")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Mobile 2</label>
      <asp:TextBox ID="TxtMotherMob2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MotherMob2")%>' CssClass="form-control" ></asp:TextBox>
    </div>
        <div class="osr-sec">Other</div>
    <div class="osr-f">
          <label>Anniversary Date</label>
      <asp:TextBox ID="TxtDateOFAni" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DateOfanniversary")%>' CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Contact Person</label>
      <asp:TextBox ID="TxtConPerson" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ContactPerson")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Contact No.</label>
      <asp:TextBox ID="TxtComNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ContactMob")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Contact Email</label>
      <asp:TextBox ID="TxtConEmail" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ContactEmail")%>'  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
          <label>Parent Status</label>
      <div class="osr-chk"><asp:RadioButton ID="RdoPstatus1" runat="server" Text="Both" GroupName="PS" />
          <asp:RadioButton ID="RdoPstatus2" runat="server" Text="Only F." GroupName="PS"  />
          <asp:RadioButton ID="RdoPstatus3" runat="server" Text="Only M." GroupName="PS" />
          <asp:RadioButton ID="RdoPstatus4" runat="server" Text="None" GroupName="PS"  /></div>
    </div>
      </div>
      <div class="osr-actions">
        <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-primary" CommandName="ChangePassword">Save</asp:LinkButton>
        <asp:Label ID="LBLMessage" runat="server" Text=""></asp:Label>
      </div>
    </div>
  </div>
</div>
</ItemTemplate>
</asp:Repeater>
<div class="osr-actions">
  <asp:Button ID="Button1" runat="server"  Text="Set No Images" CssClass="btn btn-primary"/>
  <asp:Button ID="Button2"  runat="server" Text="Set Default Images" CssClass="btn btn-default"/>
</div>
</div>
</asp:Content>
