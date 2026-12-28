<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="inbox.aspx.vb" Inherits="ParentDetails_inbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Inbox
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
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
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

              <div>
                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td style="width: 99%;">
                                <center>
                                  
                                </center>
                            </td>
                        </tr>
                    </table>
                </div>
           <div  style="background-image:none;">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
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
                <div style="width: 98%; float: left; padding: 1%; border: solid 1px #DFDFDF;">
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                           <div style="border-style: solid; border-color: #E3E3E3; border-width: 1px 1px 1px 1px; margin-bottom:7px;
                                float: left; width:100%;   
                                ">
                                <div style="float: left; width: 100%;  background-color:#EDEDED;">
                                    <div style="float: left; width: 92px; height: 120px; background-image: url('../images/Icons/foto_bg.gif');">
                                        <div style='float: left; width: 75px; margin-left: 7px; margin-top: 10px; height: auto;
                                            border: dotted 0px gray;'>
                                            <asp:Label ID="LBLImageSender" runat="server" Text="Label"></asp:Label>
                                        </div>
                                    </div>
                                    <div style="float: left; margin-left: 10px; width: 400px; border: solid 0px green;">
                                        <asp:Label ID="LblID" Text='<%#DataBinder.Eval(Container.DataItem, "MailId")%>'
                                            runat="server" Visible="false"  > </asp:Label> <br />
                                        <asp:Label ID="LBLTo" runat="server" Visible="true"> </asp:Label><br />
                                        <asp:Label ID="LBLSubject" runat="server" Visible="true"> </asp:Label><br />
                                        <asp:Label ID="LBLDate" runat="server" Visible="true"> </asp:Label><br />
                                        <asp:Label ID="LBLFrom" runat="server" Visible="true"> </asp:Label>
                                        <br />
                                    </div>
                                   <div style="float: right; width: 92px; height: 120px; background-repeat: no-repeat;">
                                         <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png" OnClientClick="javascript:CallPrint('areaToPrint');"  ToolTip="Print" />
                                    </div>
                                </div>
                                 <div style="float: left; width: 98%; background-color:#E3E3E3; padding:1%;">
                                    <center>
                                        <asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword"
                                            ForeColor="Black" Text="Read Message" Font-Bold="true" ToolTip="Click to read message"></asp:LinkButton></center>
                                    <div id="areaToPrint" >
                                        <asp:Label ID="LBLBody" runat="server" Text="" Visible="true"> </asp:Label>
                                        <br />
                                        <br />
                                        <asp:Label ID="LBLreply" runat="server" 
                                                Visible="true"> </asp:Label>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
       
   </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

