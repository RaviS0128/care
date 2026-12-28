<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Create_Logins_For_Class_wize.aspx.vb" Inherits="Admin_LoginDetails_Create_Logins_For_Class_wize" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Create Logins Class Wise
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select class <span class="osr-hint" style="margin-left:8px"><asp:Label ID="LBLAcaD" runat="server" Visible="true"></asp:Label></span></h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
  </div>
  <div class="osr-actions"><asp:Button ID="Button1" runat="server" Text="Search" CssClass="btn btn-primary" /></div>
</div>
<div class="osr-bar"><div>Select Student (Total Selected : <asp:Label ID="TotalRec" runat="server" Text="0"></asp:Label>)</div></div>
<div class="osr-card osr-tw osr-scroll" style="max-height:520px">
<table class="table" id="TblReceivers">
  <thead>
    <tr>
      <th><asp:CheckBox ID="ChkSelectAll" runat="server" onclick="ColorAll1(this);"></asp:CheckBox> Sl.No.</th>
      <th>Class</th><th>Admn.No.</th><th>Roll.No.</th><th>Name</th><th>Student ID</th><th>Password</th><th>Parent ID</th><th>Parent Password</th>
    </tr>
  </thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                <asp:CheckBox ID="chkselect" runat="server" onclick="highlightRow1('TblReceivers');" />
                                </td>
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
                                    <asp:Label ID="LBLStName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "STLoginId")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StPassword")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ParentUser")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ParentPassword")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="BtnSaveRpt" runat="server" Text="Create Logins" CssClass="btn btn-primary" OnClientClick="return confirm('Create new logins and passwords for the selected students and their parents?');" />
  <asp:Label ID="LblMsg" runat="server" Visible="true" CssClass="osr-msg"></asp:Label>
</div>
</div>
</asp:Content>
