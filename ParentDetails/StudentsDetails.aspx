<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="StudentsDetails.aspx.vb" Inherits="ParentDetails_StudentsDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <div>
        <div>
            <table cellpadding="0" cellspacing="0" width="95%" border="0" style="border: 0px solid #C0C0C0;
                border-collapse: collapse;">
                <tr>
                    <td style="width: 40%;">
                       
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align: right; padding-right: 10px;">
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <div style="margin-right: 5px; text-align: center;">
                <asp:Image ID="Image1" runat="server" BorderColor="black" BorderWidth="0" /><br />
                <span style="font-size: 13px; font-weight: bold; margin-top: 5px;">
                    <asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label></span>
                <br />
            </div>
            <div style="float: left; margin-right: 5px; width: 100%;">
                <table cellpadding="3" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                    border-collapse: collapse;">
                    <tr >
                        <td style="text-align: right ">
                            Date of Birth :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLDOB" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr >
                        <td style="text-align: right ">
                            Father&#39;s Name :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLFatherName" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="style2">
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
</asp:Content>

