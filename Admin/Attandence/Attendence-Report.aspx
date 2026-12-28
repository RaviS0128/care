<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Attendence-Report.aspx.vb" Inherits="Admin_Attandence_Attendence_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
       Attendance Total Report
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<script language="javascript">
        function CallPrint(strid) {
            var prtContent = document.getElementById(strid);
            //var WinPrint = window.open('', '', 'letf=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0');
            var WinPrint = window.open('', "Attandence");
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
  <h3 class="osr-h">Select class and dates</h3>
  <div class="osr-form">
    <div class="osr-f full">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control"></asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Date From</label>
      <asp:TextBox ID="txtDateFrom" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDateFrom" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"></ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Date To</label>
      <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="txtDate0_CalendarExtender" runat="server" TargetControlID="txtDateTo" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"></ajaxToolkit:CalendarExtender>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Get Students" CssClass="btn btn-primary" />
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <h3 class="osr-h" style="margin:0">Present and absent students</h3>
  <div class="osr-print"><asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png" OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" /></div>
</div>
<div class="osr-card osr-rep">
  <asp:Label ID="LBLClass" runat="server" Text=""></asp:Label>
  <asp:Label runat="server" ID="LBLRept"></asp:Label>
</div>
<div style="display: none;">
  <div id="areaToPrint" style="position: fixed; display: block;">
    <asp:Label runat="server" ID="LblForPrint"></asp:Label>
  </div>
</div>
</div>
</asp:Content>
