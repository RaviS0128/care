<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Sms_Uses_Report.aspx.vb" Inherits="Admin_MessageDetails_Sms_Uses_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Sms Uses Report
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    <div>
            <div style="width: 450px; margin-left: auto; margin-right: auto; padding: 10px; ">
                <table width="100%" cellpadding="4" cellspacing="0">
                    <tr style ="height :60px;">
                        <td align="right">
                            Date
                            From&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="txtdatefrom" runat="server" Width="250px" CssClass="form-control" ></asp:TextBox>
                              <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtdatefrom"
                                FirstDayOfWeek="Monday"   Format="MM/dd/yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td align="right">
                            Date To:&nbsp;</td>
                        <td>
                            <asp:TextBox ID="txtdateTo" runat="server" Width="250px" CssClass="form-control" ></asp:TextBox>
                              <ajaxToolkit:CalendarExtender ID="CalendarExtender2"  runat="server" TargetControlID="txtdateTo"
                                FirstDayOfWeek="Monday" Format="MM/dd/yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    
                    <tr>
                        <td colspan="2">
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Show" Width="90px" CssClass="btn btn-primary"/>
                            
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
                <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td style="width: 40%;">
                         Sms Uses Report <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></td>
                    <td style="width: 60%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div>
             <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>S No </th>
                        <th>Person </th>


                        <th>SMSes Used </th>
                        <th>No. of receiver </th>
                       
                    </tr>
                </thead>

                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr 
                                runat="server" id="TR1">
                                <td align="left">
                                 
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>' Visible="true"> </asp:Label>
                                    
                                </td>
                                <td align="left" >
                                 <a href="SmsUses_dtl.aspx?User=<%# DataBinder.Eval(Container.DataItem, "fromid")%>">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "fromName")%>'
                                        Visible="true"> </asp:Label>
                                        </a> 
                                </td>
                                
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "attempts")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                     <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SemsSent")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                               
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                  </tbody>
                </table>
            
        </div>
    </div>
</asp:Content>

