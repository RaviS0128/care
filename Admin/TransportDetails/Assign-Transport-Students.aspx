<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Assign-Transport-Students.aspx.vb" Inherits="Admin_TransportDetails_Assign_Transport_Students" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Assign Routes
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    
      <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>
               
                <div>
                   
                         <table width="100%" cellpadding="4" cellspacing="0">
                            <tr style ="height :60px;">
                               <td style="text-align: right; width:40%;" >
                                    Bus Route No:&nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <asp:DropDownList ID="LstRoute" Width="250px" runat="server" AutoPostBack="true"
                                        CssClass="form-control" >
                                    </asp:DropDownList>
                                    <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                                </td>
                            </tr>
                            <tr style ="height :60px;">
                                <td style="text-align: right;">
                                    Bus Stop No:&nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <asp:DropDownList ID="LstStopNo" Width="250px" runat="server" CssClass="form-control"
                                        >
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr style ="height :60px;">
                                <td style="text-align: right;">
                                    Select Class:&nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"
                                        CssClass="form-control" >
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr style ="height :60px; margin-left :10px; font-family :Arial ; font-size :20px;">
                                <td style="text-align: left ;"  colspan="2">
                                   Select Students
                                </td>
                            </tr>
                            <tr style ="height :30px;">
                                <td style="text-align: right;"  colspan="2">
                                    <table class="table">
  <thead class="thead-inverse">
    <tr>
      <th> Roll No.</th>
      <th>Student Name </th>
      <th>  Father Name</th>
      
    </tr>
  </thead>
  <tbody>
      <asp:Repeater ID="Repeater2" runat="server">
                        <ItemTemplate>
    <tr>
      <th scope="row"> 
          
           <asp:CheckBox ID="chkselect" runat="server" />
                                                        <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>'
                                                            Visible="false"> </asp:Label>
                                                        <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                                            Visible="true"> </asp:Label></th>
      <th><asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                                            Visible="true"> </asp:Label></th>
        <th> <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                                            Visible="true"> </asp:Label></th>
    
    </tr>
                             </ItemTemplate>
                    </asp:Repeater>
  
  </tbody>
</table>

                                   
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center;" class="style1" colspan="2">
                                     <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstRoute"
                                        Display="None" ErrorMessage="Select Route No" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                                        TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstStopNo"
                                        Display="None" ErrorMessage="Select Stop No" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                        TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass"
                                        Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                        TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                                </td>
                            </tr>
                        </table>
                    
                </div>
            </div>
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
      <th>  Class   </th>
      <th>Student Name</th>
        <th>   Satnd Name   </th>
      <th>Route No</th>
      <%--<th> Edit</th>--%>
      <th>Delete</th>
    </tr>
  </thead>
  <tbody>
      <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
    <tr>
      <th scope="row">
            <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                            Visible="true"> </asp:Label>

      </th>
      <td> 
          <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                            Visible="true"> </asp:Label>

      </td>
         <td> 
         <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BusRouteNO")%>'
                                            Visible="true"> </asp:Label>

      </td>
         <td> 
         <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BusStopName")%>'
                                            Visible="true"> </asp:Label>

      </td>
<%--      <td> <a href="Add-Bus-Route.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "BusrouteID")%>&Page=<%#PageNo %>"><img width="17px" height="17px" src='../../Images/Edite.png' /></a></td>--%>
      <td> <a href="Assign-Transport-Students.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "ID")%>&Page=<%#PageNo %>"
                                            onclick="return confirm('Are you sure you want to delete this record?')"><img width="17px" height="17px" src='../../Images/deletes.png' /></a></td>
    </tr>
                             </ItemTemplate>
                    </asp:Repeater>
   
  </tbody>
</table>

                  
              
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="LstClass" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="btnsave" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="LstStopNo" EventName="SelectedIndexChanged" />
        </Triggers>
    </asp:UpdatePanel>
    <ajaxtoolkit:modalpopupextender ID="mdlPopup" runat="server" TargetControlID="pnlPopup"
        PopupControlID="pnlPopup" BackgroundCssClass="modalBackground" />
    <asp:Panel ID="pnlPopup" runat="server" Style="display: none">
        <div style="width: 99%; margin: 0px auto">
        <center>
          
            </center>
        </div>
    </asp:Panel>
</asp:Content>

