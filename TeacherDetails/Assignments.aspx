<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Assignments.aspx.vb" Inherits="TeacherDetails_Assignments" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Assignment
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Assignment</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Teacher</label>
      <asp:DropDownList ID="LstTeacher" runat="server" CssClass="form-control"> </asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control" AutoPostBack="true"> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Subject</label>
      <asp:DropDownList ID="LstSubject" runat="server" CssClass="form-control"> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Date</label>
      <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Title</label>
      <asp:TextBox ID="TxtTitle" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Show Alert</label>
      <div class="osr-chk"><asp:CheckBox ID="CHKShowAlert" runat="server" Text="" /></div>
    </div>
    <div class="osr-f">
      <label>File Upload</label>
      <asp:FileUpload ID="FUForDownload" runat="server" CssClass="form-control" />
      <asp:Label ID="LBLFileName" runat="server" Text=""></asp:Label>
    </div>
    <div class="osr-f full">
      <label>Enter Assignment</label>
      <div class="osr-editor"><cc1:Editor ID="txtThought" runat="server" Height="300px" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary"/>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>Date</th><th>Class</th><th>Subject</th><th>Assignment By</th><th>Assignment Title</th><th>Attachment</th><th>Edit</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%# GetFormatDate(DataBinder.Eval(Container.DataItem, "Date"))%>'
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
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Title")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <a href="/DownLoadData/<%#DataBinder.Eval(Container.DataItem, "AssignmentFile")%>" target="_blank">View File</a>
                                </td>
                                <td align="center">
                                    <a href="Assignments.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "assignId")%>&Page=<%#PageNo %>">
                                        <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                </td>
                                <td align="center">
                                    <a href="Assignments.aspx?Dlete=<%# DataBinder.Eval(Container.DataItem, "assignId")%>&Page=<%#PageNo %>"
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
