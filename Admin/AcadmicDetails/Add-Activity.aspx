<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Activity.aspx.vb" Inherits="Admin_AcadmicDetails_Add_Activity" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Add   Activity
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Calendar event</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Calendar Title</label>
      <asp:DropDownList ID="LstTitles" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Date</label>
      <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate" FirstDayOfWeek="Monday"></ajaxToolkit:CalendarExtender>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Event</label>
      <asp:TextBox ID="TxtEvent" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Day type</label>
      <div class="osr-chk"><asp:RadioButton ID="RDBWork" runat="server" Text="Working Day" Checked="true" GroupName="p" />
        <asp:RadioButton ID="RDBHoli" runat="server" Text="Holi Day" GroupName="p" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead class="thead-inverse">
    <tr>
      <th>S.No. </th>
      <th>  Master Title </th>
      <th> Date</th>
      <th> Event</th>
         <th>  Working Day </th>
        <th>Edit</th>
        <th> Delete</th>
    </tr>
  </thead>
                          <tbody>
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <tr
                            runat="server" id="TR1">
                            <td align="left">
                                <asp:Label ID="Daytype" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Daytype")%>'
                                    Visible="false"> </asp:Label>
                                <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RowNo")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ActivityTitle")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "date1")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Event")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "DayType")%>' />
                            </td>
                            <td align="center">
                                <a href="Add-Activity.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "AcadID")%>&Page=<%#PageNo %>">
                                    <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                            </td>
                            <td align="center">
                                <a href="Add-Activity.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "AcadID")%>&Page=<%#PageNo %>"
                                    onclick="return confirm('Are you sure you want to delete this record?')">
                                    <span class="osr-ico osr-d" title="Delete">🗑️</span></a>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
             </tbody>
</table>
</div>
</div>
</asp:Content>
