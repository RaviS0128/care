<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Time-Table.aspx.vb" Inherits="PrincipalDetails_Time_Table" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Time Table
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div>

        <div>
            <div style="width: 98%; padding: 1%; background: #F1F1F1; border: solid 1px #E8E7E7;">
                <table width="300px" cellpadding="0" cellspacing="5PX" style="margin-left: auto; margin-right: auto;">
                    <tr>
                        <td style="width: 100px; text-align: right;">Select Class
                        </td>
                        <td>
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true">
                            </asp:DropDownList>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>

                </table>
            </div>
        </div>
        <div >
            Time Table
                   
        </div>
        <div >
            <div style="width: 98%; padding: 1%; background: #fff; border: solid 1px #E8E7E7; overflow: scroll;">
                <table style="width: 100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td style="text-align: center">
                            <img src="../../../images/images/time-table.jpg" />
                        </td>
                    </tr>
                    <tr>

                        <td>
                            <asp:Label ID="LBLTimeTable" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
                <br />
            </div>
        </div>
    </div>
    </ContentTemplate>
</asp:Content>

