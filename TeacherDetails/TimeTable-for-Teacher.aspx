<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="TimeTable-for-Teacher.aspx.vb" Inherits="TeacherDetails_TimeTable_for_Teacher" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Time Table
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<script language="javascript">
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
<div class="osr-page">
<div class="osr-card osr-rep">
<div id="areaToPrint">
  <center><b style="font-size:16px">Time Table For : <asp:Label ID="LBLTeachername" runat="server" Text=""></asp:Label><br /><asp:Label ID="LBLTotalP" runat="server" Text=""></asp:Label></b></center>
  <asp:Label ID="LBLTimeTable" runat="server" Text=""></asp:Label>
</div>
</div>
<div class="osr-actions" style="margin-top:0"><span class="osr-print"><asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png" OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" /></span></div>
</div>
</asp:Content>
