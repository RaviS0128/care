<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Change-Password.aspx.vb" Inherits="PrincipalDetails_Change_Password" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Change Password
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
       <div>

        <div>

            <div>
                <div>
                    <table width="99%" cellspacing="5px;">
                        <tr style="height: 60px;">
                            <td align="right">
                                <b>Old Password:&nbsp;&nbsp;</b>
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtoldpassword" runat="server" TextMode="Password" Width="300px"
                                    CssClass="form-control"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height: 60px;">
                            <td align="right" class="style1">
                                <b>New Password:&nbsp;&nbsp;</b>
                            </td>
                            <td align="left" class="style1">
                                <asp:TextBox ID="txtpassword" TextMode="Password" runat="server" Width="300px" CssClass="form-control"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height: 60px;">
                            <td align="right">
                                <b>Confirm Password:&nbsp;&nbsp;</b>
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txtpasswordRetype" TextMode="Password" runat="server" Width="300px"
                                    CssClass="form-control"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height: 60px;">
                            <td align="right" colspan="2" style="text-align: center">
                                <asp:Button ID="btnchangepassword" runat="server" Text="Change Password" CssClass="btn btn-primary" />
                            </td>
                        </tr>
                        <tr>
                            <td align="right" colspan="2" style="text-align: center"></td>
                        </tr>
                        <tr style="height: 60px;">
                            <td align="right" colspan="2" style="text-align: center">
                                <asp:Label ID="lblmessage" runat="server"></asp:Label>
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" ControlToValidate="txtpasswordRetype"
                                    ErrorMessage="<br>Please Enter confirm password." />
                            </td>
                        </tr>
                        <tr>
                            <td align="right" colspan="2" style="text-align: center">
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="<br>Password and confirm Password do not match.Please enter valid password."
                                    ControlToCompare="txtpassword" ControlToValidate="txtpasswordRetype"></asp:CompareValidator>
                            </td>
                        </tr>
                    </table>
                   
                </div>
            </div>
        </div>
    </div>
</asp:Content>

