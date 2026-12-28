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

    <div>
        <div>
            <table width="100%" cellpadding="0" cellpadding="0" border="0">
                <tr>
                    <td style="width: 90%;">
                      
                    </td>
                    <td style="width: 10%;">
                        <%--<a href="Default.aspx" style="text-decoration: none; color: white;">Menu </a>--%>
                    </td>
                </tr>
            </table>
        </div>
        <div class="ChildPageContainerDetailsAdmin">
          
                <table width="100%">
                    <tr>
                        <td style="text-align: center">
                            <img src="../../images/images/periods.jpg" style="width: 350px; height: 60px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div id="areaToPrint">
                                <center>
                                    <b>Time Table For :
                                        <asp:Label ID="LBLTeachername" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:Label ID="LBLTotalP" runat="server" Text=""></asp:Label>
                                        <br />   </b>
                                </center>
                             
                                <asp:Label ID="LBLTimeTable" runat="server" Text=""></asp:Label>
                            </div>
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <div style="border: solid 0px Gray; margin-top: 10px; float: left; width: 100%; height: auto;">
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/StdImages/Printer_Icon.png"
                        OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" />
                </div>
            
        </div>
    </div>
</asp:Content>

