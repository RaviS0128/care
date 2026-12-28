<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="New-Student-Attendance.aspx.vb" Inherits="Admin_Attandence_New_Student_Attendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
   Online Attandance For New Student
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<script type="text/javascript" language="javascript">
    function highlightRow(elem, MyClass) {
        parent = findOwner(elem);
        parent.className = MyClass;
    }
    function findOwner(elem) {
        var node = elem;
        while (node) {
            if (node.nodeType == node.ELEMENT_NODE && node.nodeName == "TR") {
                return node;
            }
            node = node.parentNode;
        }
        return null;
    }
</script>
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Select class and student</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Select Student</label>
      <asp:DropDownList ID="LstStudent" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnok" runat="server" Text="Go" CssClass="btn btn-primary" />
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstStudent" Display="None" ErrorMessage="Select Student" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
</div>
<h3 class="osr-h" style="margin:0 0 8px">All days</h3>
<div class="osr-legend"><span class="p">P = Present</span><span class="a">A = Absent</span><span class="l">L = Leave</span><span class="n">NA = Not applicable</span></div>
<div class="osr-card osr-tw osr-scroll" id="DivST" style="max-height:420px">
<table class="table" id="tb">
  <thead><tr><th>Sl No</th><th>Attendance Date</th><th>P</th><th>A</th><th>L</th><th>NA</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                  <ItemTemplate>
                        <tr  id="TR1" >
                         <td align="left">
                              <%#LineNO%>
                          </td>
                          <td align="left">
                              <asp:Label ID="LBLDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Date")%>'
                                  Visible="true"> </asp:Label>
                          </td>
                           <td align="left">
                             <asp:RadioButton ID="RdoP" runat="server" Text="P"  GroupName="P" onclick="highlightRow(this,'Cl1');" /> 
                         </td> 
                         <td>
                         <asp:RadioButton ID="RdoA" runat="server" Text="A" GroupName="P" onclick="highlightRow(this,'Cl2');" /> 
                         </td>
                         <td>
                          <asp:RadioButton ID="RdoL" runat="server" Text="L" GroupName="P" onclick="highlightRow(this,'Cl3');" />
                         </td>
                          <td>
                          <asp:RadioButton ID="RdoNa" runat="server" Text="NA" GroupName="P"  onclick="highlightRow(this,'Cl4');" />
                         </td>
                      </tr>
                  </ItemTemplate>
              </asp:Repeater>
  </tbody>
</table>
</div>
<div class="osr-actions" style="margin-top:0"><asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" /></div>
</div>
</asp:Content>
