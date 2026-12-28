<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Bus-Route.aspx.vb" Inherits="Student_Bus_Route" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Bus Route Details
     <style type="text/css">
        .style1
        {
            text-align: center;
            font-weight: bold;
        }
        .style5
        {
            width: 130px;
            text-align: right;
        }
        .style5
        {
           width:200px;
            text-align: right; font-weight:bold; background-color:#E9E9E9; color:#2C2C2C;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     
    <div>
        <div>
            <div style="float: left; width: 100%;">
                <div style="width: 49%; float: left; margin: 1% 0% 1% 0%;">
                    <table width="100%" cellpadding="5" rules="rows" border="1" cellspacing="0PX" style="border: 1px solid #A3A3A3;
                        border-collapse: collapse;">
                        <tr style="background-color: #A3A3A3; color: White; text-transform: uppercase; font-size: 14px;">
                            <td class="style1" colspan="2">
                                Bus Route Details
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Bus route no:
                            </td>
                            <td>
                                <asp:Label ID="LBLBusroute" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Route Description:
                            </td>
                            <td>
                                <asp:Label ID="LBLRoutedesc" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Morning Bus Timings:
                            </td>
                            <td>
                                <asp:Label ID="LBLDepTime" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Afternoon Bus Timings:
                            </td>
                            <td>
                                <asp:Label ID="LBLArrivalTime" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Driver Name:
                            </td>
                            <td>
                                <asp:Label ID="LBLDriverName" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Driver Mobile No:
                            </td>
                            <td>
                                <asp:Label ID="LblDriverMob" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Route Incharge Name:
                            </td>
                            <td>
                                <asp:Label ID="LBLIncharge" runat="server" Text=""></asp:Label>
                            </td>
                            
                        </tr>
                        <tr>
                            <td class="style5">
                                Route incharge Mobile No:
                            </td>
                            <td>
                                <asp:Label ID="LBLInchargeMob" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
                <div style="width: 49%; float: right; margin: 1% 0% 1% 0%;">
                    <table width="100%" cellpadding="5" rules="rows" border="1" cellspacing="0PX" style="border: 1px solid #A3A3A3;
                        border-collapse: collapse;">
                        <tr style="background-color: #A3A3A3; color: White; text-transform: uppercase; font-size: 14px;">
                            <td class="style1" colspan="2">
                                Bus Stand&nbsp; Details
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Bus Stop No:
                            </td>
                            <td>
                                <asp:Label ID="LBLBusStopNo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Bus Stop Name:
                            </td>
                            <td>
                                <asp:Label ID="lblBusstandname" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                Morning Arival Time:
                            </td>
                            <td>
                                <asp:Label ID="LBLMornigATime" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                After Noon Arival Time:
                            </td>
                            <td>
                                <asp:Label ID="LBLAfterNoonAT" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div style="float: LEFT; width: 100%;">
                <div style="font-size: 14px; width: 98%; background-color: #A3A3A3; float: left;
                    padding: 1%; font-weight: bold; text-align: center; margin-top: 10px; color: White;
                    text-transform: uppercase; font-size: 14px;">
                    Map Location
                </div>
                <div style="width: 100%; float: left;">
                    <artem:GoogleMap ID="GoogleMap1" runat="server" Width="100%" Height="350px" Zoom="16"
                        EnableContinuousZoom="True" EnableDoubleClickZoom="True" ShowScaleControl="True"
                        ShowTraffic="True">
                        <Markers>
                            <artem:GoogleMarker Title="Click on the marker" Text="Text of marker 1">
                            </artem:GoogleMarker>
                        </Markers>
                    </artem:GoogleMap>
                </div>
            </div>
        </div>
        <div class="ChildPageContainerDetailsAdmin">
        </div>
    </div>
</asp:Content>

