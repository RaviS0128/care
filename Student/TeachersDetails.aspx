<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="TeachersDetails.aspx.vb" Inherits="Student_TeachersDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    profile
    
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <div>
        <div >
            <div style="margin-right: -20px; ">
                <asp:Image ID="Image1" runat="server" BorderColor="#5C5C5C" BorderWidth="1" /><br />
                <span>
                    <asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></span>
            </div>
            <div style="float: left; margin-right: -20px; width: 100%;">
                <table >
                    <tr>
                        <td colspan="2" style="text-align: left">
                            <asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <th colspan="2" style="text-align: left ;">
                       
                        <asp:Label ID="LBLTeacherTeaching" runat="server" Text=""></asp:Label>
                    </th>
                    
                </table>
            </div>
        </div>
        <div>
            
                <table  width="100%" cellpadding="4" cellspacing="0"  border="0">
                    <tr>
                        <td  style="text-align: center">
                            &nbsp;
                            <img src="../../images/images/time-table.jpg" style="width: 350px; height: 60px" />
                        </td>
                    </tr>
                    <tr>
                       
                        <td>
                            <div id="areaToPrint">
                                <center>
                                    <b>
                                        <asp:Label ID="LBLClasname" runat="server" Text=""></asp:Label></center>
                                </b>
                                <asp:Label ID="LBLTimeTable" runat="server" Text=""></asp:Label>
                            </div>
                        </td>
                    </tr>
                </table>
                <br />
                <center>
                    <br />
                    <div style="border: solid 0px Gray; width: 100%; height: auto;">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png"
                            OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" />
                    </div>
                </center>
           
        </div>
    </div>
</asp:Content>

