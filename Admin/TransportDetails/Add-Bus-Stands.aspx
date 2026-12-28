<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Bus-Stands.aspx.vb" Inherits="Admin_TransportDetails_Add_Bus_Stands" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Bus Stop/Stand Details
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">

    <div class="ChildPageContainerDetailsAdmin">

        <table width="100%" cellpadding="5" cellspacing="0">

            <tr style="height: 60px;">
                <th style="text-align: right; width: 50%;">Bus Route No:&nbsp;&nbsp;&nbsp;
                </th>
                <td>
                    <asp:DropDownList ID="LstRoute" Width="250px" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                    <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                </td>
            </tr>
            <tr style="height: 60px;">
                <th style="text-align: right;">Bus Stop No:&nbsp;&nbsp;&nbsp;</th>
                <td>
                    <asp:TextBox ID="TXTbusStopNo" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 60px;">
                <th style="text-align: right;">Bus Stop Name:&nbsp;&nbsp;&nbsp;</th>
                <td>
                    <asp:TextBox ID="TXTStopName" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 60px;">
                <th style="text-align: right;">Morning Arival Time:&nbsp;&nbsp;&nbsp;</th>
                <td>
                    <asp:TextBox ID="TxtarriveM" runat="server" Width="250px" CssClass="form-control"></asp:TextBox></td>
            </tr>
            <tr style="height: 60px;">
                <th style="text-align: right;">After Noon Arival Time:&nbsp;&nbsp;&nbsp;</th>
                <td>
                    <asp:TextBox ID="TxtarriveE" runat="server" Width="250px" CssClass="form-control"></asp:TextBox></td>
            </tr>

            <tr style="height: 60px;">
                <td style="text-align: center;" colspan="2">
                    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
                    <asp:Button ID="SaveButton0" runat="server" Text="Ok" CssClass="btn btn-primary" />
                    <button type="reset" class="btn btn-default">Reset</button>
                </td>
            </tr>

            <tr style="height: 60px;">
                <td colspan="2">
                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                </td>
            </tr>
            <tr style="height: 60px;">
                <td colspan="2">
                    <center>
                            <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false" ></asp:Label>
                            <asp:LinkButton ID="lbLocationMap" runat="server" Text="Location Map" 
                                    CssClass="MyLinkButton" Visible="False"></asp:LinkButton>
                            </center>
                </td>
            </tr>
            <tr style="height: 60px;">
                <td colspan="2" style="text-align: center"></td>
            </tr>
            <tr style="height: 60px;">
                <td colspan="2">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstRoute"
                        Display="None" ErrorMessage="Select Route No" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                        TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TXTbusStopNo"
                        Display="None" ErrorMessage="Enter Stop No" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                        TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TXTStopName"
                        Display="None" ErrorMessage="Enter Stop Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                        TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />

                </td>
            </tr>
        </table>

    </div>
    <div style="display: none">
        <asp:Label ID="Dummy3" runat="server"></asp:Label>
    </div>
    <ajaxToolkit:ModalPopupExtender ID="MPDirections" runat="server" TargetControlID="Dummy3"
        PopupControlID="pnlDirections" BackgroundCssClass="modalBackground" CancelControlID="btnCancelDirections">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel ID="pnlDirections" runat="server" Style="display: none" Width="700px" Height="450px"
        BackColor="White" BorderColor="DarkGray" BorderWidth="6" BorderStyle="Solid">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <div style="width: auto; float: right; text-align: right;">
                    <%--<asp:Button ID="btnCancelDirections" runat="server" Text="Close" CssClass="WebTwoButton" />--%>
                    <asp:ImageButton ID="btnCancelDirections" runat="server" Text="Close"
                        CssClass="WebTwoButton" ImageUrl="~/StudentImages/close.png" />
                </div>
                <div style="width: auto; float: left; text-align: right;">
                    The location is represented by the marker on the map. Pick and drop the marker
                </div>
                <iframe id="FrameMap" src="Map.aspx" scrolling="auto" width="700px" height="400px"
                    style="border: none" runat="server"></iframe>

            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
    <div>
        <table width="100%" cellpadding="0" cellspacing="0" border="0">
            <tr>

                <td style="width: 60%;">

                    <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                </td>
                <td style="width: 40%; text-align: right;">
                    <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <div>
        <table class="table">
            <thead class="thead-inverse">
                <tr>
                    <th>Route No  </th>
                    <th>Stop No </th>
                    <th>Bus Stop Name</th>
                    <th>Edit</th>
                    <th>Delete</th>

                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <tr>
                            <th scope="row">
                                <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BusRouteNO")%>'
                                    Visible="true"> </asp:Label></th>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BusstopNo")%>'
                                    Visible="true"> </asp:Label></td>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BusStopName")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td><a href="Add-bus-Stands.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "ID")%>&Page=<%#PageNo %>">
                                <img width="17px" height="17px" src='../../Images/Edite.png' /></a></td>
                            <td><a href="Add-bus-Stands.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "ID")%>&Page=<%#PageNo %>" onclick="return confirm('Are you sure you want to delete this record?')">
                                <img width="17px" height="17px" src='../../Images/deletes.png' /></a></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>

            </tbody>
        </table>


    </div>
    </div>
</asp:Content>

