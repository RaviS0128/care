<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Time-Table.aspx.vb" Inherits="ParentDetails_Time_Table" %>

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

    <div >
       
        <div>
            <div style="width: 98%; float: left; padding: 1%; border: solid 1px #E8E7E7;">
                <table style="width: 98%; float: left; padding: 1%; border: solid 1px #E8E7E7;">
                    <tr>
                        <td style="text-align: center">
                            &nbsp;
                          

                        </td>
                    </tr>
                    <tr >
                        <td>
                            <div id="areaToPrint">
                                <center>
                                    <b style="font-size:16px;">Time Table :
                                        <asp:Label ID="LBLClasname" runat="server" Text=""></asp:Label>
                                </b></center>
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
    </div>
</asp:Content>

