<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="TeachersDetails.aspx.vb" Inherits="ParentDetails_TeacherDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     <script language=javascript>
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
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentStudent" Runat="Server">
 <div>
  
    
      <div>
      <div style=" margin-right:5px; text-align:center;"> 
       <asp:Image ID="Image1" runat="server" BorderColor="black" BorderWidth="1"  /><br />
      <span style="font-size:13px; font-weight:bold; margin-top:5px;">  <asp:Label ID="LBLNAme" runat="server" Text=""></asp:Label></span>
      </div>
         <div style="float:left ; margin-right:5px; width:100%;"> 
           <table cellpadding="3" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                    border-collapse: collapse;">
              
              <tr>
              <td colspan=2 style="text-align: center">
              <asp:Label ID="LBLSendSMS" runat="server" Text=""></asp:Label>
              </td>
              </tr>
               <tr>
              <td colspan=2 style="text-align: center">
              Teaching : <asp:Label ID="LBLTeacherTeaching" runat="server" Text=""></asp:Label>
              </td>
              </tr>
            
             
          </table>
        </div>
      </div> 
         <div>
            <div style="width: 100%; float: left; padding: 10px; border: dotted 1px black;">
                 <table style="width: 100%; float: left;">
                    <tr>
                        <td colspan="2" style="text-align: center">
                            &nbsp; 
                           Time Table</td>
                    </tr>
                    <tr>
                       
                        <td>
                         <div id="areaToPrint" >
                        <center><b>
                            <asp:Label ID="LBLClasname" runat="server" Text=""></asp:Label></center></b>
                            <asp:Label ID="LBLTimeTable" runat="server" Text=""></asp:Label>
                            </div> 
                        </td>
                    </tr>
                </table>
              <br />
                <center>  <br />
                
                <div style=" border:solid 0px Gray; width:100%; height:auto;" >
            
              <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png" OnClientClick="javascript:CallPrint('areaToPrint');"  ToolTip="Print" />
                    </div>
                 </center>
            </div>
        </div>
 </div> 
</asp:Content>

