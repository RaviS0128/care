<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="inboxdetails.aspx.vb" Inherits="TeacherDetails_inboxdetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Inbox
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
<script>
        function CallPrint(strid) {
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'letf=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
            prtContent.innerHTML = strOldOne;
        }
    </script>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
<div class="osr-page">
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<asp:Repeater ID="Repeater1" runat="server">
<ItemTemplate>
<div class="osr-card osr-mail">
  <div class="osr-mail-av"><asp:Label ID="LBLImageSender" runat="server" Text="Label"></asp:Label><asp:Label ID="LblID" Text='<%#DataBinder.Eval(Container.DataItem, "MailId")%>' runat="server" Visible="false"> </asp:Label></div>
  <div>
    <div class="osr-mail-sub"><asp:Label ID="LBLSubject" runat="server" Visible="true"> </asp:Label></div>
    <div class="osr-mail-meta"><span><asp:Label ID="LBLFrom" runat="server" Visible="true"> </asp:Label></span><span><asp:Label ID="LBLTo" runat="server" Visible="true"> </asp:Label></span><span><asp:Label ID="LBLDate" runat="server" Visible="true"> </asp:Label></span></div>
    <div id="areaToPrint" class="osr-mail-body"><asp:Label ID="LBLBody" runat="server" Text="" Visible="true"> </asp:Label><br /><br /><asp:Label ID="LBLreply" runat="server" Visible="true"> </asp:Label></div>
  </div>
  <div class="osr-mail-side"><asp:LinkButton CssClass="btn btn-default btn-sm" ID="lbChangePassword" runat="server" CommandName="ChangePassword" Text="Read Message" ToolTip="Click to read message"></asp:LinkButton><span class="osr-print"><asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/Icons/printButton.png" OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" /></span></div>
</div>
</ItemTemplate>
</asp:Repeater>
</div>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
