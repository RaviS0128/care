<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Absenty-List.aspx.vb" Inherits="Admin_Attandence_Absenty_List" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Absenty List 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Students absent for continuous days</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Date Upto</label>
      <asp:TextBox ID="TXTDATE" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TXTDATE" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"></ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>No Of Days</label>
      <asp:TextBox ID="TxtDay" runat="server" CssClass="form-control" Text="5"></asp:TextBox>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Get Students" CssClass="btn btn-primary" />
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table" id="TblReceivers">
                <thead class="thead-inverse">
                    <tr>
                        <th>Class </th>
                        <th>Student Name</th>
                        
                        <th>Father Name </th>
                        <th>Mobile No </th>
                        <th>Absent Days </th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                        Visible="True"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                        Visible="True"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                        Visible="True"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ContactMob")%>'
                                        Visible="True"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Days_Absent")%>'
                                        Visible="True"> </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
</div>
</div>
</asp:Content>
