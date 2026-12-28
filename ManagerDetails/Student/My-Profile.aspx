<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="My-Profile.aspx.vb" Inherits="Student_My_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <style type="text/css">
        .style2
        {
            text-align: center;
        }
        .styler1
        {
            width: 50%;
            text-align: right;
            background-color: #E1F8C1;
        }
        .styler2
        {
            width: 50%;
            text-align: right;
        }
        .style3
        {
            width: 20%;
            text-align: right;
        }
        .style1
        {
            text-align: right;
        }
    </style>
    <div class="ChildPageContainerAdmin">
        <div class="ChildPageContainerHeadingAdmin">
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
        <br />
        <br />
        <div class="ChildPageContainerDetailsAdmin">
            <table cellpadding="5" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                border-collapse: collapse; border: 1px solid #BACE97; text-transform:capitalize;">
                <tr class="styler1">
                    <td class="style3">
                        <b>Admission No :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LBLAdmissionNo" runat="server" Text=""></asp:Label>
                    </td>
                    <td rowspan="10" style="width: 30%; background-color: #fff;">
                        <div style="margin-right: 5px; text-align: center;">
                            <asp:Image ID="Image1" runat="server" BorderColor="#5C5C5C" BorderWidth="5" /><br />
                            <span style="font-size: 13px; font-weight: bold; margin-top: 5px;">
                                <asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></span>
                        </div>
                    </td>
                </tr>
                <tr class="styler2">
                    <td class="style3">
                        <b>Gender :</b>
                    </td>
                    <td style="text-align: left" >
                        <asp:Label ID="LblGender" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler1">
                    <td class="style3">
                        <b>Blood Group :</b>
                    </td>
                    <td style="text-align: left" >
                        <asp:Label ID="LblBloodGroup" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler2">
                    <td class="style3">
                        <b>Religion :</b>
                    </td>
                    <td style="text-align: left" >
                        <asp:Label ID="LBLRlegion" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler1">
                    <td class="style3">
                        <b>Nationality :</b>
                    </td>
                    <td style="text-align: left" >
                        <asp:Label ID="LblNtionality" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler2">
                    <td class="style3">
                        <b>Transport :</b>
                    </td>
                    <td style="text-align: left" >
                        <asp:Label ID="LblTransport" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler1">
                    <td class="style3">
                        <b>Sibling :</b>
                    </td>
                    <td style="text-align: left" >
                        <asp:Label ID="Lblsibling" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler2">
                    <td class="style1">
                        <b>Address :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr class="styler1">
                    <td class="style1">
                        <b>Date Of Birth :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LBLDOB" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        <b>Date Of Admission :</b>
                    </td>
                    <td>
                        <asp:Label ID="LBLDOA" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
            <table cellpadding="5" cellspacing="0" width="48.5%" border="0" style="border: 0px solid #C0C0C0;
                float: left; margin-top: 20px; border-collapse: collapse; border: 1px solid #D3D3D3">
                <tr style="background-color: #D3D3D3">
                    <td colspan="2" align="center" style="font-size: 14px; text-transform: uppercase;
                        font-weight: bold;">
                        Father's Details
                    </td>
                </tr>
                <tr>
                    <td style="width: 40%;" align="right">
                        <b>Father's Name:</b>
                    </td>
                    <td>
                        <asp:Label ID="LBLFatherName" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;" align="right">
                    <td>
                        <b>Father&#39;s Profession:</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblFatherProfession" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <b>Father's Designation:</b>
                    </td>
                    <td>
                        <asp:Label ID="LblFdesig" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;" align="right">
                    <td>
                        <b>Father&#39;s Date of Birth:</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblFdob" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <b>Father&#39;s Residential Address:</b>
                    </td>
                    <td>
                        <asp:Label ID="LblFrAddress" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;" align="right">
                    <td>
                        <b>Father&#39;s Office Address:</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblFOAddress" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <b>Father&#39;s Email 1:</b>
                    </td>
                    <td>
                        <asp:Label ID="LBLFatherEmail" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;" align="right">
                    <td>
                        <b>Father&#39;s Email 2:</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblFEmail2" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <b>Father's Mobile 1: </b>
                    </td>
                    <td>
                        <asp:Label ID="LBLFatherMobile" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;" align="right">
                    <td class="style1">
                        <b>Father's Mobile 2: </b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblFMobile2" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
            <table cellpadding="5" cellspacing="0" width="48.5%" border="0" style="border: 0px solid #C0C0C0;
                float: right; margin-top: 20px; border-collapse: collapse; border: 1px solid #D3D3D3">
                <tr style="background-color: #D3D3D3">
                    <td colspan="2" align="center" style="font-size: 14px; text-transform: uppercase;
                        font-weight: bold;">
                        Mother's Details
                    </td>
                </tr>
                <tr align="right">
                    <td style="width: 40%;" align="right">
                        <b>Mother's Name :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblMotherName" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;">
                    <td align="right">
                        <b>Mother&#39;s Designation :</b>
                    </td>
                    <td>
                        <asp:Label ID="LblMdesig" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr align="right">
                    <td align="right">
                        <b>Mother&#39;s Date of Birth :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblMDob" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;">
                    <td align="right">
                        <b>Mother&#39;s Residential Address :</b>
                    </td>
                    <td>
                        <asp:Label ID="LblMRAddress" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr align="right">
                    <td align="right">
                        <b>Mother&#39;s Office Address :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblMOAddress" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;">
                    <td align="right">
                        <b>Mother&#39;s Email 1 :</b>
                    </td>
                    <td>
                        <asp:Label ID="LBLMotherEmail" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr align="right">
                    <td>
                        <b>Mother&#39;s Email 2 :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblMEmail2" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;">
                    <td align="right">
                        <b>Mother&#39;s Mobile 1 : </b>
                    </td>
                    <td>
                        <asp:Label ID="LblmotherMobile" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr align="right">
                    <td align="right">
                        <b>Mother&#39;s Mobile 2 : </b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblMmobile2" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr style="background-color: #EBEAEA;" align="right">
                    <td align="right">
                        &nbsp;
                    </td>
                    <td style="text-align: left">
                        &nbsp;
                    </td>
                </tr>
            </table>
            <table cellpadding="5" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                float: left; margin-top: 20px; border-collapse: collapse; border: 1px solid #BACE97">
                <tr class="styler1">
                    <td class="style1">
                        <b>Parent Anniversary Date :</b>
                    </td>
                    <td>
                        <asp:Label ID="LblPADate" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        <b>Contact Person :</b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblContactPerson" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler1">
                    <td class="style1">
                        <b>Contact Mobile No : </b>
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LBLMob" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        <b>Contact Email : </b>
                    </td>
                    <td>
                        <asp:Label ID="LblConEmail" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr class="styler1">
                    <td class="style1" colspan="1">
                        <asp:Label ID="LBLSendSMS" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>

