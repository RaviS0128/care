<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Transfer-Acadmic-Session.aspx.vb" Inherits="Admin_SchoolDetails_Transfer_Acadmic_Session" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     New Academic Year
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Promote students to a new academic year</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-f">
      <label>Select Academic Session</label>
      <asp:DropDownList ID="DDLCurrentActiveYear" runat="server" CssClass="form-control" > </asp:DropDownList>
      <asp:Label ID="Label3" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control" > </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>New Academic Year</label>
      <asp:DropDownList ID="DDLNewAcad" runat="server" CssClass="form-control" > </asp:DropDownList>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="Button1" runat="server" Text="Go" CssClass="btn btn-primary"/>
  </div>
</div>
<h3 class="osr-h" style="margin:0 0 8px">Select class to promote the students</h3>
<p class="osr-hint" style="margin:-2px 0 10px">Select a <b>New Class</b> for each student you want to include. Save, Activate Login and Un-Activate Login apply only to students whose New Class is selected.</p>
<div class="osr-card osr-tw osr-scroll" style="max-height:520px">
<table class="table">
  <thead><tr><th>Class</th><th>Admn.No.</th><th>Roll.No.</th><th>Name</th><th>Father Name</th><th>New Class</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td align="left">
                                <asp:Label ID="LBLID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                    Visible="true"> </asp:Label>
                                <asp:Label ID="LBLSLNO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "stid")%>'
                                    Visible="false"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "AdmissionNo")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label6" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="LstNewClass" runat="server" CssClass="form-control"
                                    >
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="BtnSaveRpt" runat="server" Text="Save" CssClass="btn btn-primary"/>
  <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server" Visible="true"></asp:Label>
</div>
</div>
</asp:Content>
