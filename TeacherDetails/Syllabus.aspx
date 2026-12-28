<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master"
    AutoEventWireup="false" CodeFile="Syllabus.aspx.vb" Inherits="ParentDetails_Syllabus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Syllabus
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Find syllabus</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" AutoPostBack="true" CssClass="form-control"> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Subject</label>
      <asp:DropDownList ID="LstSubject" runat="server" CssClass="form-control" AutoPostBack="true"> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Term</label>
      <asp:DropDownList ID="ddlTearm" runat="server" CssClass="form-control"> </asp:DropDownList>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnGo" runat="server" Text="Search" CssClass="btn btn-primary" />
    <asp:Label CssClass="osr-msg" ID="lblMsg" runat="server" Text="Sorry, Syllabus is not available...!" Visible="False"></asp:Label>
    <asp:Button CssClass="btn btn-default" ID="btnOk" runat="server" Text="OK" Visible="false" />
    <asp:Label ID="Label1" runat="server" Text="Label" Visible="false"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstSubject" Display="None" ErrorMessage="Select Subject" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlTearm" Display="None" ErrorMessage="Select Term" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card" style="padding:14px">
<ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader'
            FadeTransitions="true" RequireOpenedPane="true" ContentCssClass='accordionContent'>
            <Panes>
            </Panes>
        </ajaxToolkit:Accordion>
</div>
</div>
</asp:Content>
