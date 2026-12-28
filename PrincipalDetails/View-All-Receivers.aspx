<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="View-All-Receivers.aspx.vb" Inherits="PrincipalDetails_View_All_Receivers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Recent Communications
            for a group
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div style="width: 700px; margin-left: auto; margin-right: auto;">
        <div>

            <div style="float: right">
                <a href="Default.aspx" style="font-size: 14px">Back </a>
            </div>

        </div>
        <div style="float: left; margin-left: 0px; margin-top: 1px; padding-bottom: 20px; width: 99%px; border: dotted 1px black;">
            <div class="ChildPageContainerHeadingAdmin">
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
            <div class="ChildPageContainerDetailsAdmin">
                <div style="width: 98%; float: left; padding: 10px; border: dotted 0px black;">
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <div style="border-style: solid; border-color: #CCCCCC; border-width: 1px 1px 1px 1px; float: left; width: 95%; margin-left: auto; margin-right: auto; margin-top: 10px; padding: 10px;">
                                <div style="float: left; width: 100%; border: solid 0px green;">
                                    <div style="float: left; width: 92px; height: 120px; background-image: url('/images/images/says_foto_bg.gif');">
                                        <div style='float: left; width: 75px; margin-left: 7px; margin-top: 10px; height: auto; border: dotted 0px gray;'>
                                            <asp:Label ID="LBLImageSender" runat="server" Text="Label"></asp:Label>
                                        </div>
                                    </div>
                                    <div style="float: left; margin-left: 10px; width: 400px; border: solid 0px green;">
                                        <asp:Label ID="LblID" Text='<%#DataBinder.Eval(Container.DataItem, "MailId")%>'
                                            runat="server" Visible="false"> </asp:Label>
                                        <br />
                                        <asp:Label ID="LBLTo" runat="server" Visible="true"> </asp:Label><br />
                                        <asp:Label ID="LBLSubject" runat="server" Visible="true"> </asp:Label><br />
                                        <asp:Label ID="LBLDate" runat="server" Visible="true"> </asp:Label><br />
                                        <asp:Label ID="LBLFrom" runat="server" Visible="true"> </asp:Label>
                                        <br />
                                    </div>
                                    <div style="float: right; width: 92px; height: 120px; background-image: url('/images/images/gets_foto_bg.gif'); background-repeat: no-repeat;">
                                        <div style='float: right; width: 75px; height: auto; border: dotted 0px gray; margin-right: 4px; margin-top: 8px; padding: 5px;'>
                                            <asp:Label ID="LBLImageReceiver" runat="server" Text="Label"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div style="float: left; width: 100%; border: solid 0px red;">
                                    <asp:Label ID="LBLBody" runat="server" Text="" Visible="true"> </asp:Label>
                                    <br />
                                    <br />
                                    <div style="float: left; width: 99%; border: solid 1px gray; background-color: #E1E6E4;">
                                        <table border="0" style="width: 90%">
                                            <tr>
                                                <td style="width: 33%">
                                                    <asp:LinkButton ID="lbHideMessage" runat="server" CommandName="lbHideMessage" ForeColor="Black"
                                                        Text="Hide Message"></asp:LinkButton>
                                                </td>
                                                <td style="width: 33%">
                                                    <asp:LinkButton ID="lbUnHideMessage" runat="server" CommandName="lbUnHideMessage" ForeColor="Black"
                                                        Text="Unhide Message"></asp:LinkButton>
                                                </td>
                                                <td style="width: 33%">
                                                    <asp:LinkButton ID="lbDeleteMessage" runat="server" CommandName="lbDeleteMessage" ForeColor="Maroon"
                                                        Text="Delete Message" OnClientClick="return confirm('Are you sure you want to delete this Message?')"></asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

