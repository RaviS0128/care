<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Main-Subject.aspx.vb" Inherits="Admin_SchoolDetails_Main_Subject" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      
   Main Subject
                   
        
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Main subject</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-f">
      <label>Subject Sl.No</label>
      <asp:TextBox ID="TXTSubSlno" runat="server"  CssClass="form-control" ></asp:TextBox>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Subject Name</label>
      <asp:TextBox ID="TxtSubName" runat="server"  CssClass="form-control"  ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Short Name</label>
      <asp:TextBox ID="TxtshortName" runat="server" CssClass="form-control"  ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Is Exam Sub.</label>
      <asp:DropDownList ID="LstSubtype" runat="server"  CssClass="form-control"> <asp:ListItem Text="Yes" Value="0"></asp:ListItem> <asp:ListItem Text="No" Value="1"></asp:ListItem> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Photo</label>
      <asp:FileUpload ID="FUForDownload" runat="server"  CssClass="form-control"  />
      <asp:Label ID="LblPhotoshow" runat="server" Text="" Visible="true"></asp:Label>
      <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false" ></asp:Label>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TXTSubSlno" Display="None" ErrorMessage="Enter Subject Sl.No." SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TxtSubName" Display="None" ErrorMessage="Enter Subject Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstSubtype" Display="None" ErrorMessage="Select Subject Type" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>S.No.</th><th>Subject No</th><th>Subject</th><th>Edit</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RowNo")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SLNO")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <a href="Main-Subject.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "MnSubtId")%>&Page=<%#PageNo %>">
                                        <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                </td>
                                <td>
                                    <a href="Main-Subject.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "MnSubtId")%>&Page=<%#PageNo %>&Img=''" onclick="return confirm('Are you sure you want to delete this record?')">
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
