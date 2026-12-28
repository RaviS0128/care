<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Teachers-Details.aspx.vb" Inherits="TeacherDetails_Teachers_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <style type="text/css">
        .style1 {
            width: 100%;
        }

        .style2 {
            width: 50%;
            text-align: right;
        }

        .style3 {
            width: 50%;
            text-align: right;
        }

        .styler1 {
            width: 50%;
            text-align: right;
            background-color: #F4F5B0;
        }

        .styler2 {
            width: 50%;
            text-align: right;
        }
    </style>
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


                </table>
            </div>
        </div>
    </div>
</asp:Content>


