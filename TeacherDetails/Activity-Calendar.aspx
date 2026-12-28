<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Activity-Calendar.aspx.vb" Inherits="TeacherDetails_Activity_Calendar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Activities Calendar
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card" style="padding:14px">
<ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader' FadeTransitions="true"
            ContentCssClass='accordionContent'  RequireOpenedPane="false">
            <Panes>
            </Panes>
        </ajaxToolkit:Accordion>
</div>
</div>
</asp:Content>
