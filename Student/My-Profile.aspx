<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="My-Profile.aspx.vb" Inherits="Student_My_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">

    <div>
        <div>
            <table width="95%" border="0">
                <tr>
                    <td style="width: 40%;">

                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align: right; padding-right: 10px;"></td>
                </tr>
            </table>
        </div>
        <br />
        <br />
        <div>



            <div class="row">

                <div class="col-md-6">
                    <div class="panel panel-default">
                        <table width="100%">
                            <tr>
                                <td style="float: right;">Admission No :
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
                            <tr>
                                <td style="float: right;">Gender :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblGender" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Blood Group :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblBloodGroup" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr class="styler2">
                                <td style="float: right;">Religion :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LBLRlegion" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Nationality :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblNtionality" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Transport :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblTransport" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Sibling :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="Lblsibling" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Address :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Date Of Birth :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LBLDOB" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Date Of Admission :
                                </td>
                                <td>
                                    <asp:Label ID="LBLDOA" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                  <div class="col-md-6">
                    <div class="panel panel-default">
                        <table width="100%">
                            <tr>
                                <td>
                                    <b>Father Details</b>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father Name:
                                </td>
                                <td>
                                    <asp:Label ID="LBLFatherName" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father Profession:
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblFatherProfession" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father Designation:
                                </td>
                                <td>
                                    <asp:Label ID="LblFdesig" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father DOB:</b>
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblFdob" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father Residential Address:
                                </td>
                                <td>
                                    <asp:Label ID="LblFrAddress" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father Office Address:
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblFOAddress" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father EmailId :
                                </td>
                                <td>
                                    <asp:Label ID="LBLFatherEmail" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr style="float: right;">
                                <td>Father Other EmailId :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblFEmail2" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father Mobile No.: 
                                </td>
                                <td>
                                    <asp:Label ID="LBLFatherMobile" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Father other Mobile No. : 
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblFMobile2" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
          
            <div class="row">

                <div class="col-md-6">
                    <div class="panel panel-default">
                        <table width="100%">
                            <tr>
                                <td>
                                    <b>Mother Details </b>
                                </td>
                            </tr>
                            <tr align="right">
                                <td style="float: right;">Mother Name :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblMotherName" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Mother Designation :
                                </td>
                                <td>
                                    <asp:Label ID="LblMdesig" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td style="float: right;">Mother Date of Birth :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblMDob" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td style="float: right;">Mother Residential Address :
                                </td>
                                <td>
                                    <asp:Label ID="LblMRAddress" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td style="float: right;">Mother Office Address :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblMOAddress" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Mother EmailId :
                                </td>
                                <td>
                                    <asp:Label ID="LBLMotherEmail" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td style="float: right;">Mother other EmailId :
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblMEmail2" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="float: right;">Mother Mobile No. : 
                                </td>
                                <td>
                                    <asp:Label ID="LblmotherMobile" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td style="float: right;">Mother other Mobile No : 
                                </td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblMmobile2" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">&nbsp;
                                </td>
                                <td style="text-align: left">&nbsp;
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                  <div class="col-md-6">
                    <div class="panel panel-default">
            <table width="100%">
                <tr>
                    <td style="float: right;">Parent Anniversary Date :
                    </td>
                    <td>
                        <asp:Label ID="LblPADate" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="float: right;">Contact Person :
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LblContactPerson" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="float: right;">Contact Mobile No : 
                    </td>
                    <td style="text-align: left">
                        <asp:Label ID="LBLMob" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="float: right;">Contact EmailId : 
                    </td>
                    <td>
                        <asp:Label ID="LblConEmail" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="1">
                        <asp:Label ID="LBLSendSMS" runat="server" Text=""></asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                </tr>
            </table>
                           </div>
                </div>
            </div>
         
        </div>
    </div>
</asp:Content>

