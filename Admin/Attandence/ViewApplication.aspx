<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false"
    CodeFile="ViewApplication.aspx.vb" Inherits="Admin_Attandence_ViewApplication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    View Application
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
<script language="javascript">
        function CallPrint(strid) {
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'letf=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
            prtContent.innerHTML = strOldOne;
        }
    </script>
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Search application</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Type</label>
      <div class="osr-chk"><asp:RadioButton ID="RdoAnswered" runat="server" Text="Answered" Checked="true" GroupName="a" />
        <asp:RadioButton ID="RdoUnAnswered" runat="server" Text="Un-answered" GroupName="a" /></div>
    </div>
    <div class="osr-f">
      <label>Filter by</label>
      <div class="osr-chk"><asp:RadioButton ID="RdoStName" runat="server" Text="Student Name" Checked="true" GroupName="Fields" />
        <asp:RadioButton ID="RdoDate" runat="server" Text="Application Date" GroupName="Fields" /></div>
    </div>
    <div class="osr-f full">
      <label>Search for</label>
      <asp:TextBox ID="Txtsearch" runat="server" CssClass="form-control"></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="Txtsearch" FirstDayOfWeek="Monday" Format="MM/dd/yyyy"></ajaxToolkit:CalendarExtender>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="Button1" runat="server" Text="Search" CssClass="btn btn-primary" />
    <asp:Label ID="LBLMsg" runat="server" Text="" CssClass="osr-msg"></asp:Label>
  </div>
</div>
<div class="osr-bar">
  <div>Applications <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-print"><asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png" OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" /></div>
</div>
<div class="osr-card" style="overflow:auto">
<div id="areaToPrint" style="width: 900px; float: left; border: solid 0px gray;">
           <table width="100%" cellpadding="0" cellspacing="" border="0">
            <tr>
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                    <td valign="top" style="">
                        <div class="osr-paper" style="background:#fff;color:#111;width: 400px; height:350px;  float: left; font-size: 12px; font-family: Arial; margin-left: 15px;
                            margin-top: 15px; border: solid 1px gray; font-family: Arial;">
                            <center>
                                <b>LEAVE APPLICATION</b></center>
                            <table width="100%" style="font-size: 12px; font-family: Arial;">
                                <tr>
                                    <td style="width: 130px;">
                                  <%--<b>  Principal </b>--%>
                                        <b>Class Teacher</b> 
                                    </td>
                                    <td>
                                       <b> 
                                      <asp:Label ID="LBLClassTeacher" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StudentName")%>'
                                            Visible="true"> </asp:Label>
                                            </b>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 100px;">
                                        <b>Name & Class</b>
                                    </td>
                                    <td>
                                        :<b>
                                            <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StudentName")%>'
                                                Visible="true"> </asp:Label>
                                            <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ClassName")%>'
                                                Visible="true"> </asp:Label>
                                        </b>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <b>Date</b> (<asp:Label ID="LBLFromDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DateFrom")%>'
                                            Visible="true"> </asp:Label>
                                        -
                                        <asp:Label ID="LBLtoDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DateTo")%>'
                                            Visible="true"> </asp:Label>)
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <b>Total Days</b>
                                    </td>
                                    <td>
                                        :
                                        <asp:Label ID="Label6" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "TotalDays")%>'
                                            Visible="true"> </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <b>Reason</b> :
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <div style="text-align: justify; font-family: Arial; font-size: 12px; height:130px; border:solid 0px black;">
                                            <%#DataBinder.Eval(Container.DataItem, "reason")%>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <b>Request by</b>
                                    </td>
                                    <td>
                                        :
                                        <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LeaveSubmitedBy")%>'
                                            Visible="true"> </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <b>Application date</b>
                                    </td>
                                    <td>
                                        :
                                        <asp:Label ID="LBLDate" runat="server" Visible="true"> </asp:Label>
                                    </td>
                                    
                                </tr>
                                  <tr>
                                    <td><br />
                                        <b>Principal Sign.</b>
                                    </td>
                                    <td>
                                        
                                    </td>
                                    
                                </tr>
                            </table>
                        </div>
                        </td>
                          <% 
                                td = td + 1
                              If td = 3 Then
                                  Response.Write("</tr><tr>")
                                  td = 1
                              End If
                            %>
                    </ItemTemplate>
                </asp:Repeater>
               </table> 
            </div>
</div>
</div>
</asp:Content>
