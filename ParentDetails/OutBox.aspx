<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="OutBox.aspx.vb" Inherits="ParentDetails_OutBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     OutBox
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

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="float: left; margin-left: 0px; margin-top: 1px; padding-bottom: 20px;
                width: 99%; border: dotted 1px black;">
                <div>
                    <table width="100%" cellpadding="0" cellpadding="0" border="0">
                        <tr>
                            <td style="width: 99%;">
                                <center>
                                   
                                </center>
                            </td>
                        </tr>
                    </table>
                </div>
                <div>
                    <table width="100%" cellpadding="0" cellpadding="0" border="0">
                        <tr>
                            <td style="width: 40%;">
                                <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                                &nbsp;
                            </td>
                            <td style="width: 60%; text-align: right;">
                                <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
                <div>
                    <div style="width: 98%; float: left; padding: 10px; ">
                        <asp:Repeater ID="Repeater1" runat="server">
                            <ItemTemplate>
                                <div style="border-style: solid; border-color: #CCCCCC; 
                                    float: left; width: 95%; margin-left: auto; margin-right: auto; margin-top: 10px;
                                    padding: 10px;">
                                    <div style="float: left; width: 100%; border: solid 0px green;">
                                        <div style="float: left; width: 92px; height: 120px; background-image: url('/images/images/says_foto_bg.gif');">
                                            <div style='float: left; width: 75px; margin-left: 7px; margin-top: 10px; height: auto;
                                                border: dotted 0px gray;'>
                                                <asp:Label ID="LBLImageSender" runat="server" Text="Label"></asp:Label>
                                            </div>
                                        </div>
                                        <div style="float: left; margin-left: 10px; width: 400px; border: solid 0px green;">
                                            <asp:Label ID="LblID" Text='<%#DataBinder.Eval(Container.DataItem, "MailId")%>' runat="server"
                                                Visible="false"> </asp:Label>
                                            <br />
                                            <asp:Label ID="LBLTo" runat="server" Visible="true"> </asp:Label><br />
                                            <asp:Label ID="LBLSubject" runat="server" Visible="true"> </asp:Label><br />
                                            <asp:Label ID="LBLDate" runat="server" Visible="true"> </asp:Label><br />
                                            <asp:Label ID="LBLFrom" runat="server" Visible="true"> </asp:Label><br />
                                            <asp:Label ID="LBLReadingDT" runat="server" Visible="true"> </asp:Label>
                                            <br />
                                        </div>
                                        <div style="float: right; width: 92px; height: 120px; background-image: url('/images/Icons/foto_bg.gif');
                                            background-repeat: no-repeat;">
                                            <div style='float: right; width: 75px; height: auto; border: dotted 0px gray; margin-right: 4px;
                                                margin-top: 8px; padding: 5px;'>
                                                <asp:Label ID="LBLImageReceiver" runat="server" Text="Label"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div style="float: left; width: 100%; border: solid 0px red;">
                                        <center>
                                            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png"
                                                OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" />
                                        </center>
                                        <div id="areaToPrint">
                                            <asp:Label ID="LBLBody" runat="server" Text="" Visible="true"> </asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

