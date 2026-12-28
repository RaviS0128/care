<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Classes.aspx.vb" Inherits="Admin_SchoolDetails_Add_Classes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
  
             Class
                  
      
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Class details</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-f">
      <label>S.No.</label>
      <asp:TextBox ID="TXTSLno" runat="server" CssClass="form-control"  ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Class</label>
      <asp:TextBox ID="TXTClass" runat="server"  CssClass="form-control"  ></asp:TextBox>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Section</label>
      <asp:TextBox ID="TxtSection" runat="server"  CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Select Wing</label>
      <asp:DropDownList ID="LstWing" runat="server"  CssClass="form-control"> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Total Period</label>
      <asp:TextBox ID="TXTTp" runat="server" CssClass="form-control"  ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Recess Period</label>
      <asp:TextBox ID="TXTRp" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Class Std</label>
      <asp:TextBox ID="TXTClassStd" runat="server" CssClass="form-control"  ></asp:TextBox>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TXTClass" Display="None" ErrorMessage="Enter Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstWing" Display="None" ErrorMessage="Select Wing" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>S.No.</th><th>Class</th><th>Section</th><th>Edit</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                 <th scope="row"> 
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Slno")%>'
                                        Visible="true"> </asp:Label>
                                </th>
                                <td>
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class_Name")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Section")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td >
                                    <a href="Add-Classes.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "CLassID")%>&Page=<%#PageNo %>"> <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                </td>
                                <td>
                                    <a href="Add-Classes.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "CLassID")%>&Page=<%#PageNo %>" onclick="return confirm('Are you sure you want to delete this record?')">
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
