<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Send-SMS-Circular-ByClass.aspx.vb" Inherits="Admin_MessageDetails_Send_SMS_Circular_ByClass" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Send Circular Sms
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">


    <div>

        <table>

            <tr style="height: 60px;">
                <td>Select Class:&nbsp;
                </td>
                <td>
                    <asp:DropDownList ID="LstClass" runat="server" Width="250px" CssClass="form-control">
                    </asp:DropDownList>
                </td>
            </tr>

            <tr style="height: 60px;">
                <td>Date:&nbsp;</td>
                <td>
                    <asp:TextBox ID="TxtDate" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                        FirstDayOfWeek="Monday" Format="dd-MMM-yyyy">
                    </ajaxToolkit:CalendarExtender>
                </td>
            </tr>


            <tr style="height: 60px;">
                <td>Write Sms: </td>
                <td>
                    <asp:TextBox ID="txtwritesms" runat="server" Height="100px" Width="400px" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>

                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID="LblMsg" runat="server" Text="." ForeColor="#009900"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <center>
                               <asp:Button ID="btnsend" runat="server" Text="Send" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                            </center>
                </td>
            </tr>
            <tr>
            </tr>
        </table>
    </div>

</asp:Content>

