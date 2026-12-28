<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Attendence.aspx.vb" Inherits="Admin_Attandence_Attendence" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Online  Attendance 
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
  <h3 class="osr-h">Select class and date</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Select Class</label>
      <asp:DropDownList ID="LstClass" runat="server" CssClass="form-control"></asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Date</label>
      <asp:TextBox ID="txtDate" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDate" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"></ajaxToolkit:CalendarExtender>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Create New" CssClass="btn btn-primary" />
    <asp:Button ID="Button2" runat="server" Text="Show" CssClass="btn btn-default" />
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <div class="osr-actions" style="margin-top:12px">
    <asp:Button ID="SaveButton0" runat="server" Text="Delete Attendance" CssClass="btn btn-danger" ToolTip="Delete Attendance For Selected Class in a date" OnClientClick="return confirm('Delete attendance for the selected class on this date?');" />
    <asp:Button ID="SaveButton1" runat="server" Text="Delete Attendance All Class" CssClass="btn btn-danger" ToolTip="Delete Attendance For All Classes in a date" OnClientClick="return confirm('Delete attendance for ALL classes on this date?');" />
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtDate" Display="None" ErrorMessage="Enter Date" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
</div>
<h3 class="osr-h" style="margin:0 0 8px">Present and absent students</h3>
<div class="osr-legend"><span class="p">P = Present</span><span class="a">A = Absent</span><span class="l">L = Leave</span><span class="n">NA = Not applicable</span></div>
<div class="osr-card osr-tw">
<table class="table" id="TblReceivers">
  <thead class="thead-inverse">
    <tr>
        <th>Class </th>
        <th>  Roll No. </th>
      <th>Name</th>
      <th>  Father Name </th>
      <th> P <asp:RadioButton ID="RDO_P" runat="server" GroupName="m"   onclick="PresentAll(this);"></asp:RadioButton></th>
      <th>  A <asp:RadioButton ID="RDO_A" runat="server" GroupName="m"   onclick="Absent(this);"></asp:RadioButton></th>
        <th>  L <asp:RadioButton ID="RDO_L" runat="server" GroupName="m"  onclick="LeaveAll(this);"></asp:RadioButton></th>
        <th>  NA <asp:RadioButton ID="RDO_NA" runat="server" GroupName="m"  onclick="NAAll(this);"></asp:RadioButton></th>
    </tr>
  </thead>
                          <tbody>
                     <asp:Repeater ID="Repeater1" runat="server">
                  <ItemTemplate>
                        <tr  id="TR1" bgcolor="<%# SetBgColor(Container.DataItem("Attandence").ToString)%>" >
                          <td align="left">
                              <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                  Visible="true"> </asp:Label>
                          </td>
                           <td align="left">
                              <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                  Visible="true"> </asp:Label>
                          </td>
                            <td align="left">
                              <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                  Visible="true"> </asp:Label>
                          </td>
                            <td align="left">
                              <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                  Visible="true"> </asp:Label>
                          </td>
                           <td align="left">
                             <asp:RadioButton ID="RdoP" runat="server" Text="P"  GroupName="P" onclick="highlightRow(this,'Cl1');" /> 
                         <asp:Label ID="LblStId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>'
                                  Visible="false" > </asp:Label>
                                  <asp:Label ID="LBlAtt" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Attandence")%>'
                                  Visible="FALSE" > </asp:Label>
                         </td> 
                         <td>
                         <asp:RadioButton ID="RdoA" runat="server" Text="A" GroupName="P" onclick="highlightRow(this,'Cl2');" /> 
                         </td>
                         <td>
                          <asp:RadioButton ID="RdoL" runat="server" Text="L" GroupName="P" onclick="highlightRow(this,'Cl3');" />
                         </td>
                          <td>
                          <asp:RadioButton ID="RdoNa" runat="server" Text="NA" GroupName="P" onclick="highlightRow(this,'Cl4');" />
                         </td>
                      </tr>
                  </ItemTemplate>
              </asp:Repeater>
                              </tbody>
          </table>
</div>
<div class="osr-actions" style="margin-top:0"><asp:Button ID="Button1" runat="server" Text="Save" CssClass="btn btn-primary" /></div>
</div>
</asp:Content>
