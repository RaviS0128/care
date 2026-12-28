<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Bus-Route.aspx.vb" Inherits="Admin_TransportDetails_Add_Buss_Route" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Bus Route Details
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
       
        <div>
            <div >
                <table width="100%" cellpadding="0" cellspacing="5PX">
                  
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Bus Route No&nbsp;&nbsp;&nbsp;
                        </td>
                    <td>
                            <asp:TextBox ID="txtrouteNo" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Route Description&nbsp;&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TXTrouteDesc" runat="server" Width="250px" Height="78px" 
                                TextMode="MultiLine" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Morning Bus Timings &nbsp;&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TXTDepart" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right;" >
                            Afternoon Bus Timings&nbsp;&nbsp;&nbsp;</td>
                        <td>
                            <asp:TextBox ID="Txtarrive" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox></td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Driver Name&nbsp;&nbsp;&nbsp;</td>
                        <td>
                            <asp:TextBox ID="TxtDrivername" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox></td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Driver Mobile No &nbsp;&nbsp;&nbsp;</td>
                        <td>
                            <asp:TextBox ID="TxtDriverMob" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox></td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Route Incharge Name&nbsp;&nbsp;&nbsp;</td>
                        <td>
                            <asp:TextBox ID="TxtRouteIncharge" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td style="text-align: right;" >
                            Route incharge Mobile&nbsp;&nbsp;&nbsp;</td>
                        <td>
                            <asp:TextBox ID="TxtRouteInchargeMOb" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox></td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Route Image&nbsp;&nbsp;&nbsp;</td>
                        <td>
                                <asp:FileUpload ID="FUForDownload" runat="server" Width="214px" />
                        </td>
                    </tr>
                  
                    <tr style ="height :50px;">
                        <th style="text-align: center;"  colspan="2">
                            <asp:Label ID="LblPhotoshow" runat="server" Text=""></asp:Label>
                        </th>
                    </tr>
                  
                    <tr style ="height :50px;">
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td colspan="2">
                            <center>
                               <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                            <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false" ></asp:Label>
                            </center>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                       <td colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtrouteNo"
                                Display="None" ErrorMessage="Enter Route No" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                           
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                  
                    
                       <td style="width: 40%;">
                       
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align:right ;">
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
      <th>Driver Name </th>
      <th> Edit</th>
      <th>Delete</th>
    </tr>
  </thead>
  <tbody>
      <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
    <tr>
      <th scope="row"> <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BusRouteNO")%>'
                                        Visible="true"> </asp:Label></th>
      <td> <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DriverName")%>'
                                        Visible="true"> </asp:Label></td>
      <td> <a href="Add-Bus-Route.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "BusrouteID")%>&Page=<%#PageNo %>"><img width="17px" height="17px" src='../../Images/Edite.png' /></a></td>
      <td><a href="Add-Bus-Route.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "BusrouteID")%>&Page=<%#PageNo %>&Img=<%# DataBinder.Eval(Container.DataItem, "mainmapImage")%>" 
                                        onclick="return confirm('Are you sure you want to delete this record?')">
                                        <img width="17px" height="17px" src='../../Images/deletes.png' /></a></td>
    </tr>
                             </ItemTemplate>
                    </asp:Repeater>
   <%-- <tr>
      <th scope="row">2</th>
      <td>Jacob</td>
      <td>Thornton</td>
      <td>@fat</td>
    </tr>
    <tr>
      <th scope="row">3</th>
      <td>Larry</td>
      <td>the Bird</td>
      <td>@twitter</td>
    </tr>--%>
  </tbody>
</table>

             
           
        </div>
    </div>
</asp:Content>

