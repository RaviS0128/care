<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Time-Table.aspx.vb" Inherits="Admin_Time_Tables_Details_Time_Table" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    <div>
        Time Table
    </div>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
    <div>

        <div>
            <div style="width: 600px; margin-left: auto; margin-right: auto; padding: 5px;">
                <table width="100%" cellpadding="3" cellspacing="0PX">
                    <tr style="height: 60px;">
                        <td style="width: 200px; text-align: right;">Select Class:&nbsp;
                        </td>
                        <td>
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"
                                CssClass="form-control">
                            </asp:DropDownList>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="text-align: center;" class="style1" colspan="2">
                            <asp:Button ID="BTNCreateTimetable" runat="server" Text="Create" CssClass="btn btn-primary" />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-primary" />
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="width: 100px; text-align: right;" colspan="2">&nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div>
            Select
        </div>
        <div>
             <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>S.No. </th>
                        <th>Day </th>


                        <th>Period</th>
                        <th>Subject</th>
                          <th>Teacher</th>
                    </tr>
                </thead>

                <tbody>
        
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td align="left">
                                <asp:Label ID="LBLID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Tid")%>'
                                    Visible="true"> </asp:Label>
                                <asp:Label ID="LBLSLNO" runat="server" Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Day")%>'
                                    Visible="true"> </asp:Label>

                            </td>
                            <td align="center">
                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Peroid")%>'
                                    Visible="true"> </asp:Label>

                            </td>
                            <td align="center">
                                <asp:DropDownList ID="LstSubjects" runat="server" Width="250px" CssClass="form-control">
                                </asp:DropDownList>
                            </td>
                            <td align="center">
                                <asp:DropDownList ID="LstTeacher" runat="server" Width="250px" CssClass="form-control">
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <tr style="height: 60px;">
                    <td colspan="5" align="center">
                        <asp:Button ID="BtnSaveRpt" runat="server" Text="Save" CssClass="btn btn-primary" />
                    </td>
                </tr>
                     </tbody>
            </table>
        </div>

        <div>
            <table width="100%" cellpadding="5" cellspacing="0">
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
        </div>
    </div>
</asp:Content>

