<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="TeachersDetails.aspx.vb" Inherits="PrincipalDetails_TeachersDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Teaches Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div class="ChildPageContainerAdmin">
        <div class="ChildPageContainerDetailsAdmin">
            <div style="margin-right: 5px; text-align: center;">
                <asp:Image ID="Image1" runat="server" BorderColor="Gold" BorderWidth="5" /><br />
                <span style="font-size: 13px; font-weight: bold; margin-top: 5px;">
                    <asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></span>
            </div>
            <div style="float: left; margin-right: 5px; width: 100%;">
                <table cellpadding="3" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0; border-collapse: collapse;">
                    <tr>
                        <td colspan="2" style="text-align: center">
                            <asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="ChildPageContainerHeadingAdmin">
            <table width="100%" cellpadding="0" cellpadding="0" border="0">
                <tr>
                    <td style="width: 90%;">Time Table
                    </td>
                    <td style="width: 10%;">
                        <%--<a href="Default.aspx" style="text-decoration: none; color: white;">Menu </a>--%>
                    </td>
                </tr>
            </table>
        </div>

    </div>
    <div class="ChildPageContainerDetailsAdmin">
        <div style="width: 98%; float: left; padding: 10px; border: dotted 1px black;">
            <table>
                <tr>
                    <td colspan="2" style="text-align: center">&nbsp;
                            <img src="../../images/images/time-table.jpg" style="width: 350px; height: 60px" />
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;
                            <img src="../../images/images/days.jpg" />
                    </td>
                    <td>
                        <div id="areaToPrint">
                            <center>
                                    <b>Time Table For :
                                        <asp:Label ID="LBLTeachername" runat="server" Text=""></asp:Label> </b>
                                        <br />
                                        <asp:Label ID="LBLTotalP" runat="server" Text=""></asp:Label>
                                        <br />
                                </center>

                            <asp:Label ID="LBLTimeTable" runat="server" Text=""></asp:Label>
                        </div>
                    </td>
                </tr>
            </table>
            <br />
            <center>
                    <br />
                    <div style="border: solid 0px Gray; width: 100%; height: auto;">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/StdImages/Printer_Icon.png"
                            OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" />
                    </div>
                </center>
        </div>
    </div>
</asp:Content>

