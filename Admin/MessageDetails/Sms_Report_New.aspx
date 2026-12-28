<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Sms_Report_New.aspx.vb" Inherits="Admin_MessageDetails_Sms_Uses_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Sms Report
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    <div>
        
        <div>
            <div style="width: 450px;margin-left: auto; margin-right: auto; padding: 10px;">
                <table width="100%" cellpadding="0" cellspacing="5PX">
                    <tr style ="height :60px;">
                        <td>
                            Date From
                        </td>
                        <td>
                            <asp:TextBox ID="txtdatefrom" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox>
                              <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtdatefrom" 
                                FirstDayOfWeek="Monday"   Format="MM/dd/yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td>
                            Date To</td>
                        <td>
                            <asp:TextBox ID="txtdateTo" runat="server" Width="250px"   CssClass="form-control" ></asp:TextBox>
                              <ajaxToolkit:CalendarExtender ID="CalendarExtender2"  runat="server" TargetControlID="txtdateTo" 
                                FirstDayOfWeek="Monday" Format="MM/dd/yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td>
                            Mobile No
                        </td>
                        <td>
                            <asp:TextBox ID="TxtMob" runat="server" Width="250px"  CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Show" Width="90px" CssClass="btn btn-primary"/>
                            &nbsp;&nbsp;
                                <asp:Button ID="SaveButton0" runat="server" Text="Fatch Status" Width="90px" CssClass="btn btn-primary" />
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align: center">
                            <asp:Label ID="LBLMsg" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                          <td colspan="2">
                            
                           
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table width="100%" cellpadding="0" cellpadding="0" border="0">
                <tr>
                    <td style="width: 40%;">
                         <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></td>
                    <td style="width: 60%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <div>
              
                  <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th> Job No </th>
                        <th>Person </th>


                        <th>  Date Time </th>
                        <th>  Mobile No</th>
                         <th>
                               Status
                           </th> 
                         <th>
                                  User
                           </th>
                             <th>
                               IP
                           </th> 
                    </tr>
                </thead>

                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr runat="server" id="TR1">
                                <td align="left">
                                  
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "JobNo")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left" >
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "PersonName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center" >
                                    <asp:Label ID="Label2" runat="server" Text="Read"
                                        Visible="true" ToolTip='<%#DataBinder.Eval(Container.DataItem, "Message")%>'> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DdateTime")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center">
                                     <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SentTo")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center">
                                 <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DVReport")%>'
                                        Visible="true" ToolTip ='<%#DataBinder.Eval(Container.DataItem, "DVreal")%>' > </asp:Label>
                                </td>
                                 <td align="center">
                                     <asp:Label ID="Label6" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "UserNM")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center">
                                 <asp:Label ID="Label7" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "IP")%>'
                                        Visible="true"  > </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                     </tbody>
                </table>
            </div>
        </div>
    </div>
</asp:Content>

