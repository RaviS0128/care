<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message-Single.aspx.vb" Inherits="TeacherDetails_Send_Message_Single" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Send Message
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Message templates</h3>
<ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader'
                        FadeTransitions="true" ContentCssClass='accordionContent' RequireOpenedPane="false"
                        SelectedIndex="-1">
<Panes>
<ajaxToolkit:AccordionPane ID="AccordionPane1" runat="server">
<Header>Message Templates (click here to see templates)</Header>
<Content>
<div class="osr-form" style="grid-template-columns:1fr"><asp:DropDownList CssClass="form-control" ID="LstMgMSt" runat="server" AutoPostBack="true"> </asp:DropDownList></div>
<div class="osr-bar" style="margin:6px 0 0"><div></div><div class="osr-pager"><asp:Label ID="lblPageCountTop1" runat="server" Text=" "></asp:Label></div></div>
<div class="osr-msglist" id="Templates">
<asp:Repeater ID="Repeater2" runat="server">
<ItemTemplate>
<div class="osr-msgitem"><asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword" Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>' ValidationGroup="no"></asp:LinkButton></div>
</ItemTemplate>
</asp:Repeater>
</div>
</Content>
</ajaxToolkit:AccordionPane>
</Panes>
</ajaxToolkit:Accordion>
</div>
<div class="osr-card">
  <h3 class="osr-h">Your message</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>To</label>
      <div class="osr-val"><asp:Label ID="LBLToName" runat="server" Text=""></asp:Label></div>
    </div>
    <div class="osr-f">
      <label>Subject</label>
      <asp:TextBox CssClass="form-control" ID="txtSubject" runat="server"></asp:TextBox>
    </div>
    <div class="osr-f full">
      <label>Message</label>
      <div class="osr-editor"><cc1:Editor ID="Txtmsg" runat="server" Height="200px" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
</div>
</div>
</ContentTemplate>
<Triggers>
          
            <asp:AsyncPostBackTrigger ControlID="btnsave" EventName="Click" />
        </Triggers>
</asp:UpdatePanel>
</asp:Content>
