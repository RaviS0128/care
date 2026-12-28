<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="IT-Executive-Details.aspx.vb" Inherits="TeacherDetails_IT_Executive_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    IT Executive Details
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <div>
        <div>
            <div style="margin-right: 5px; text-align: center;">
                <asp:Image ID="Image1" runat="server" BorderColor="Blue"  BorderWidth="1" /><br />
                <span style="font-size: 13px; font-weight: bold; margin-top: 5px;">
                    <asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></span>
            </div>
            
                <table cellpadding="4" cellspacing="1" width="100%" border="0" >
                    <tr >
                        <td colspan="2" style="text-align: center">
                            <asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                     <tr >
                        <td align="right" style="width:35%;">
                            Address :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                     <tr >
                       <td align="right">
                            Mobile No. :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLMob" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                     <tr >
                        <td align="right">
                           Other Mobile No. :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLmob2" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                     <tr >
                        <td align="right">
                            Home Phone :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLHomePhone" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                     <tr >
                        <td align="right">
                            EmailId :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLEmail" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                     <tr >
                       <td align="right">
                           Other EmailId  :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLemail2" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                     
                </table>
          
        </div>
    </div>
</asp:Content>

