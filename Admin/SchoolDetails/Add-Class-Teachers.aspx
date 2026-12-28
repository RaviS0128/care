<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Class-Teachers.aspx.vb" Inherits="Admin_SchoolDetails_Add_Class_Teachers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
       Add Class Teachers
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Assign class teacher</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server"   CssClass="form-control" > </asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Select Teacher</label>
      <asp:DropDownList ID="LstTeacher" runat="server"   CssClass="form-control" > </asp:DropDownList>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="BTNCreateTimetable" runat="server" Text="Create" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server" ></asp:Label>
  </div>
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>Class</th><th>Teacher Name</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                     <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <a href="Add-Class-Teachers.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "Rid")%>&Page=<%#PageNo %>" onclick="return confirm('Are you sure you want to delete this record?')">
                                        Delete</a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
</div>
</asp:Content>
