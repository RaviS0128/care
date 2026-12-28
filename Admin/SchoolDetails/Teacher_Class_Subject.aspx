<%@ Page Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Teacher_Class_Subject.aspx.vb" Inherits="main_Admin_School_Teacher_Class_Subject" title="Teacher-Class-Subject Relation " %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Relate Teacher, Subject and Class
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select teacher and class</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Teacher</label>
      <asp:DropDownList CssClass="form-control" ID="LstTeacher" runat="server" AutoPostBack="true"> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList CssClass="form-control" ID="LstClass" runat="server" AutoPostBack="true"> </asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
  </div>
</div>
<h3 class="osr-h" style="margin:0 0 8px">Select subject</h3>
<div class="osr-card osr-tw osr-scroll" style="max-height:420px">
<table class="table">
  <thead><tr><th>Subject No</th><th>Subject</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater2" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left" style="padding-left:5px;">
                                   <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectId")%>'
                                        Visible="false" > </asp:Label>
                                  <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SLNO")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                 <asp:CheckBox ID="chkselect" runat="server" />
                                  <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button CssClass="btn btn-primary" ID="SaveButton" runat="server" Text="Save" />
  <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
</div>
<h3 class="osr-h" style="margin:18px 0 8px">Assigned subjects</h3>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>Teacher Name</th><th>Class</th><th>Subject Name</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                   <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                   <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                            <td align="left">
                                   <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                 <td align="center">
                                    <a href="Teacher_Class_Subject.aspx?DL=<%# DataBinder.Eval(Container.DataItem, "RelationID")%>&Page=<%#PageNo %>" onclick="return confirm('Are you sure you want to delete this record?')">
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
