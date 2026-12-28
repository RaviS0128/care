<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Conversation.aspx.vb" Inherits="PrincipalDetails_Conversation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <div>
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
        <div >
            <div style="width: 98%; float: left; padding: 1%; border: dotted 0px black;">
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <div style="border-style: solid; border-color: #CCCCCC; border-width: 1px 1px 1px 1px;
                            float: left; width: 95%; margin-left: auto; margin-right: auto; margin-top: 10px;
                            padding: 10px;">
                            <div style="float: left; width: 100%; border: solid 0px green;">
                                <div style="float: left; width: 92px; height: 120px; background-image: url('/images/images/says_foto_bg.gif');">
                                    <div style='float: left; width: 75px; margin-left: 7px; *margin-left: 4px; margin-top: 10px;
                                        height: auto; border: dotted 0px gray;'>
                                        <asp:Label ID="LBLImageSender" runat="server" Text="Label"></asp:Label>
                                    </div>
                                </div>
                                <div style="float: left; margin-left: 10px; width: 400px; border: solid 0px green;">
                                    <asp:Label ID="LBLGroupNo" Text='<%#DataBinder.Eval(Container.DataItem, "GroupNo")%>'
                                        runat="server" Visible="false"> </asp:Label>
                                    <asp:Label ID="LBLTo" runat="server" Visible="true"> </asp:Label><br />
                                    <asp:Label ID="LBLSubject" runat="server" Visible="true"> </asp:Label><br />
                                    <asp:Label ID="LBLDate" runat="server" Visible="true"> </asp:Label><br />
                                    <asp:Label ID="LBLFrom" runat="server" Visible="true"> </asp:Label><br />
                                    <asp:Label ID="LBLFromUser" runat="server" Visible="true"> </asp:Label>
                                    <br />
                                </div>
                                <div style="float: right; width: 92px; height: 120px; background-image: url('/images/images/gets_foto_bg.gif');
                                    background-repeat: no-repeat;">
                                    <div style='float: right; width: 75px; height: auto; border: dotted 0px gray; margin-right: 4px;
                                        *margin-right: 2px; margin-top: 8px; padding: 5px;'>
                                        <asp:Label ID="LBLImageReceiver" runat="server" Text="Label"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div style="float: left; width: 100%; border: solid 0px red;">
                                <asp:Label ID="LBLBody" runat="server" Text="" Visible="true"> </asp:Label>
                                <br />
                                <br />
                                <div style="float: left; width: 99%; border: solid 1px #CCDEAC; background-color:#E6F8C7;">
                                         <table border=0 style="width:100%">
                                            <tr>
                                               <td style="width:20%">
                                                   <asp:LinkButton ID="LBDeleteGroup" runat="server" CommandName="lbDeleteMessage" ForeColor="Maroon" 
                                                        Text="Delete Group" OnClientClick ="return confirm('Are you sure you want to delete this Gruop?')"></asp:LinkButton>
                                                </td>
                                                  <td style="width:20%">
                                                    <asp:LinkButton ID="lbHideMessage" runat="server" CommandName="lbHideMessage" ForeColor="Black"
                                                        Text="Hide Message"></asp:LinkButton>
                                                </td>
                                                <td style="width:20%">
                                                    <asp:LinkButton ID="lbUnHideMessage" runat="server" CommandName="lbUnHideMessage" ForeColor="Black"
                                                        Text="Unhide Message"></asp:LinkButton>
                                                </td>
                                                 <td style="width:20%">
                                                    <asp:LinkButton ID="lbMakeRead" runat="server" CommandName="lbMakeRead" ForeColor="Black"
                                                        Text="Read Message"></asp:LinkButton>
                                                </td>
                                                <td style="width:20%">
                                                    <asp:LinkButton ID="lbMakeunread" runat="server" CommandName="lbMakeunread" ForeColor="Black"
                                                        Text="UnRead Message"></asp:LinkButton>
                                                </td>
                                              <td style="width:20%">
                                                    <a href="View-All-Receivers.aspx?Group=<%# DataBinder.Eval(Container.DataItem, "GroupNo")%>&Page=<%#PageNo %>">
                                                        View All </a>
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
  
</asp:Content>

