<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Photo-Verify.aspx.vb" Inherits="Admin_StudentDetails_Photo_Verify" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Verify Photo
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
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
<div class="osr-card">
  <h3 class="osr-h">Select class</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control" AutoPostBack="true" > </asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
  </div>
</div>
<div class="osr-bar">
  <h3 class="osr-h" style="margin:0">Student photos</h3>
  <div class="osr-print"><asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png" OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" /></div>
</div>
<div class="osr-card osr-paper" id="areaToPrint" style="background:#F0F0F0;font-size:12px;font-family:Arial;overflow:auto">
  <center><b>Class : <asp:Label ID="LBLClass" runat="server" Text="-"></asp:Label></b></center>
  <asp:Label ID="LBLStudents" runat="server" Text="-"></asp:Label>
</div>
</div>
</asp:Content>
