<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Assignment-Rpt.aspx.vb" Inherits="ParentDetails_Assignment_Rpt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Assignment Report of  Child
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select assignment</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Teacher</label>
      <asp:DropDownList ID="LstTeacher" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" style="display:none"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Subject</label>
      <asp:DropDownList ID="LstSubject" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Assignment</label>
      <asp:DropDownList ID="ddlAssignName" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Date of Assignment</label>
      <div class="osr-val"><asp:Label ID="lblAssignDate" runat="server" Text=""></asp:Label></div>
    </div>
    <div class="osr-f">
      <label>Submission Date</label>
      <asp:TextBox ID="txtSubDate" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtSubDate" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"></ajaxToolkit:CalendarExtender>
    </div>
  </div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>Name</th><th>Father Name</th><th>Submission status</th><th>Grade</th></tr></thead>
  <tbody>
    <asp:Repeater ID="Repeater2" runat="server">
      <ItemTemplate>
        <tr>
          <td>
            <asp:Label ID="lblStID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>' Visible="false"> </asp:Label>
            <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>' Visible="true"> </asp:Label>
          </td>
          <td>
            <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>' Visible="true"> </asp:Label>
          </td>
          <td>
            <div class="osr-chk">
              <asp:RadioButton ID="rdbSub" runat="server" Text="Submit" GroupName="Status" />
              <asp:RadioButton ID="rdbNotSub" runat="server" Text="Not Submit" GroupName="Status" />
              <asp:RadioButton ID="rdbLate" runat="server" Text="Late" GroupName="Status" />
            </div>
          </td>
          <td>
            <asp:DropDownList ID="ddlGrade" runat="server" CssClass="form-control osr-gr">
              <asp:ListItem Value="0">Grade</asp:ListItem>
              <asp:ListItem Value="1">A</asp:ListItem>
              <asp:ListItem Value="2">B </asp:ListItem>
              <asp:ListItem Value="3">C</asp:ListItem>
              <asp:ListItem Value="4">D </asp:ListItem>
              <asp:ListItem Value="5">E</asp:ListItem>
            </asp:DropDownList>
          </td>
        </tr>
      </ItemTemplate>
    </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions">
  <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
  <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
</div>
</div>
</asp:Content>
