<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Syllabus.aspx.vb" Inherits="Admin_AcadmicDetails_Add_Syllabus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Add Syllabus
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Syllabus</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Subject</label>
      <asp:DropDownList ID="LstSubject" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Term</label>
      <asp:DropDownList ID="LstTerm" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>File</label>
      <asp:FileUpload ID="FUForDownload" runat="server" />
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstSubject" Display="None" ErrorMessage="Select Subject" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstTerm" Display="None" ErrorMessage="Select Term Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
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
                        <th>Class</th>
                        <th>Subject</th>
                        <th>Term</th>
                        <th>Show</th>
                        <th>Delete</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Rowno")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                   <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Term")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center">
                                    <a href="/DownLoadData/<%#DataBinder.Eval(Container.DataItem, "SyllabusTxt")%>" target="_blank">View File</a>
                                </td>
                                <td align="center">
                                    <a href="Add-Syllabus.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "SyllabusID ")%>&Page=<%#PageNo %>&File=<%# DataBinder.Eval(Container.DataItem, "SyllabusTxt ")%>"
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
