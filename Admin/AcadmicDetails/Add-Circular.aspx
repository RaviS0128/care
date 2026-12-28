<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Circular.aspx.vb" Inherits="Admin_AcadmicDetails_Add_Circular" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
          Circulars
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Circular</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Title (up to 200 characters)</label>
      <asp:TextBox ID="TxtTitle" runat="server" CssClass="form-control"></asp:TextBox>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Date</label>
      <asp:TextBox ID="txtDate" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDate" FirstDayOfWeek="Monday"></ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f full">
      <label>Write Text</label>
      <div class="osr-editor"><cc1:Editor ID="txtMessage" runat="server" Width="100%" height="200px"/></div>
    </div>
    <div class="osr-f">
      <label>Or upload a file</label>
      <asp:FileUpload ID="FUForDownload" runat="server" />
    </div>
    <div class="osr-f">
      <label>Send Circular To</label>
      <div class="osr-chk">
        <asp:CheckBox ID="chkAll" runat="server" Text="All" onclick="SelectCheckCircular(this);" />
        <asp:CheckBox ID="chkTeacher" runat="server" Text="Teacher" onclick="SelectCheckCircular2(this);" />
        <asp:CheckBox ID="CHKStudents" runat="server" Text="Students" onclick="SelectCheckCircular2(this);" />
        <asp:CheckBox ID="chkparents" runat="server" Text="Parents" onclick="SelectCheckCircular2(this);" />
      </div>
    </div>
    <div class="osr-f">
      <label>Show Alert</label>
      <div class="osr-chk"><asp:CheckBox ID="CHKShowAlert" runat="server" Text="" /> <span class="osr-hint">It will be displayed on home page of panels</span></div>
    </div>
    <div class="osr-f">
      <label>Active</label>
      <div class="osr-chk"><asp:CheckBox ID="Chkactive" runat="server" Text="" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TxtTitle" Display="None" ErrorMessage="Enter Title" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtDate" Display="None" ErrorMessage="Enter Date" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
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
                        <th>Date</th>
                        <th>Title</th>
                        <th>Active</th>
                        <th> Show (P) </th>
                         <th> Show (T)</th>
                         <th>  Show (S) </th>
                         <th>  File </th>
                        <th>Edit</th>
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
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "date1")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                  <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Title")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                 <td align="left">
                                    <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "active")%>' />
                                </td>
                                  <td align="left">
                                    <asp:CheckBox ID="CheckBox2" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "Parents")%>' />
                                </td>
                                  <td align="left">
                                    <asp:CheckBox ID="CheckBox3" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "ForTeachers")%>' />
                                </td>
                                  <td align="left">
                                    <asp:CheckBox ID="CheckBox4" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "forStudents")%>' />
                                </td>
                                <td align="center">
                                   <a href="/DownLoadData/<%#DataBinder.Eval(Container.DataItem, "DownloadFile")%>" target="_blank" > Show File</a>
                                </td>
                                <td align="center">
                                    <a href="Add-Circular.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "CircularId")%>&Page=<%#PageNo %>"><span class="osr-ico osr-e" title="Edit">✏️</span></a>
                                </td>
                                <td align="center">
                                    <a href="Add-Circular.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "CircularId")%>&Page=<%#PageNo %>"
                                        onclick="return confirm('Are you sure you want to delete this record?')"><span class="osr-ico osr-d" title="Delete">🗑️</span></a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
            </tbody>
                </table>
</div>
</div>
</asp:Content>
