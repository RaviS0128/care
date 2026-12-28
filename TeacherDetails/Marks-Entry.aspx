<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Marks-Entry.aspx.vb" Inherits="TeacherDetails_Marks_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
Marks Entry
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<script language="Javascript">
        function ChkMax(obj) {
            var MM = Number(document.getElementById('<%=TxtMM.ClientID%>').value);
            var cc = Number(obj.value);

            if (cc > MM) {
                alert("value (" + cc + ") is more then Maximum Value (" + MM + ")");
                obj.value = "";

            }

        }
    </script>
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select class, subject and exam</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" AutoPostBack="true"  CssClass="form-control"  > </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Subject</label>
      <asp:DropDownList ID="LstSubject" runat="server"  CssClass="form-control" AutoPostBack="true"> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Select Exam</label>
      <asp:DropDownList ID="LstExam" runat="server" CssClass="form-control" AutoPostBack="true"   > </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Exam Date</label>
      <asp:TextBox ID="TxtDate" runat="server"  CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate" FirstDayOfWeek="Monday"   Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
      <asp:Label ID="LBLExamActive" runat="server" Text="" Visible="false" ></asp:Label>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="Button1" runat="server" Text="Go" CssClass="btn btn-primary"/>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
</div>
<h3 class="osr-h" style="margin:0 0 8px">Select students</h3>
<div class="osr-card osr-tw osr-scroll" style="max-height:480px">
<table class="table">
  <thead><tr><th>Roll No.</th><th>Name</th><th>Father Name</th><th>Marks &nbsp; MM(<asp:Label ID="LblMM" runat="server" Text="00"> </asp:Label>) PM(<asp:Label ID="LblPM" runat="server" Text="00"></asp:Label>) <asp:TextBox CssClass="form-control osr-gr" ID="txtMM" runat="server"></asp:TextBox></th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater2" runat="server">
                                    <ItemTemplate>
                                        <tr >
                                        <td align="left">
                                                <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LlbStId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:TextBox ID="TxtMarks" runat="server" onKeyUp="return ChkMax(this)"  CssClass="form-control"  ></asp:TextBox>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="SaveButton" runat="server" Text="Save"  CssClass="btn btn-primary" OnClientClick="return confirm('Are you sure you want to Save this record?', 'Save Alert')"  />
  <asp:Button ID="SaveButton0" CssClass="btn btn-danger" runat="server" Text="Delete" OnClientClick="return confirm('Are you sure you want to Delete this record?')" />
  <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
</div>
</div>
</asp:Content>
