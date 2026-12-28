<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Sms-Report.aspx.vb" Inherits="Admin_MessageDetails_Sms_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Sms Report
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
    <div>

        <div>
            <div style="width: 450px; margin-left: auto; margin-right: auto; padding: 10px;">
                <table width="100%" cellpadding="0" cellspacing="5PX">
                    <tr style="height: 60px;">
                        <td align="right">Date From:&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="txtdatefrom" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtdatefrom"
                                FirstDayOfWeek="Monday"  Format="MM/dd/yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td align="right">Date To:&nbsp;</td>
                        <td>
                            <asp:TextBox ID="txtdateTo" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtdateTo"
                                FirstDayOfWeek="Monday"  Format="MM/dd/yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td align="right">Mobile No:&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TxtMob" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td colspan="2">
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Show" Width="90px" CssClass="btn btn-primary"/>
                            &nbsp;&nbsp;
                                <asp:Button ID="SaveButton0" runat="server" Text="Fetch Status" Width="90px" CssClass="btn btn-primary"/>
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align: center">
                            <asp:Label ID="LBLMsg" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"></td>
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td style="width: 40%;">Sms Log
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></td>
                    <td style="width: 60%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div style ="width :100%; float :left ;">
            
            <table class="table">
                <thead class="thead-inverse">
                       <tr>
                          <th align="left" width="10%">
                                  Job NO</th>
                             <th align="left" width="20%">
                              Person
                           </th>
                                <th align="center" width="15%">
                                 Message 
                           </th>  
                          <th align="left" width="20%">
                                 Date Time 
                           </th>  
                           
                            <th  align="center" width="15%">
                                  Mobile No
                           </th>
                             <th  align="center" width="20%">
                               Status
                           </th> 
                            
                       </tr>
                    </thead>

                <tbody>

                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr
                                runat="server" id="TR1">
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
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                     </tbody>
                </table>
        </div>
    </div>
</asp:Content>

