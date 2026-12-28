<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="IT-Executive.aspx.vb" Inherits="PrincipalDetails_IT_Executive" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div>
          <div>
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

                    <tr class="styler1">
                        <td class="style2">Address :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr class="styler2">
                        <td class="style2">Mobile 1 :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLMob" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler1">
                        <td class="style2">Mobile 2 :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLmob2" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler2">
                        <td class="style2">Home Phone :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLHomePhone" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler1">
                        <td class="style2">Email 1 :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLEmail" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler2">
                        <td class="style2">Email 2 :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLemail2" runat="server" Text=""></asp:Label></td>
                    </tr>

                </table>
            </div>
        </div>
    </div>
</asp:Content>

