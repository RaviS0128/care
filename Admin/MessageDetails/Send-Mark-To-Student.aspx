<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Mark-To-Student.aspx.vb" Inherits="Admin_MarksDetails_Send_Mark_To_Student" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Send Marks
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
     <div>
        <div>
            <div>
                <table width="650px" cellpadding="5" cellspacing="0" border="0" style="margin-left: auto; margin-right: auto;">
                    <tr style ="height :50px;">
                        <td style="text-align: right; width:40%;">
                            Select Class&nbsp; :</td>
                        <td style="text-align: left ; width:60%;">
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"  CssClass="form-control"  >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;"  >
                            Select Subject :</td>
                        <td>
                            <asp:DropDownList ID="LstSubject" runat="server" Width="250px"  CssClass="form-control"
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;"  >
                            Select Exam :</td>
                        <td>
                            <asp:DropDownList ID="LstExam" runat="server" Width="250px"  
                                CssClass="form-control" 
                             AutoPostBack="true"   >
                            </asp:DropDownList>
                          <td>  &nbsp;<asp:Button ID="Button1" runat="server" Text="Search" Width="70px" CssClass="btn btn-primary"/></td>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;"  >
                            Exam Date :</td>
                        <td>
                            <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control" Width="250px"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                           </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: center;"   colspan="2">
                            <b>Select Students</b>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;"   colspan="2">
                             <table style ="width :100%;" class="table" id="TblReceivers">
                <thead class="thead-inverse">
                    <tr>
                        <th> <asp:CheckBox ID="ChkSelectAll" runat="server"    onclick="ColorAll1(this);"></asp:CheckBox>
                                 Roll No.</th>
                        <th>Name</th>


                        <th>Father Name</th>
                        <th> Marks&nbsp;&nbsp;&nbsp; MM(<asp:Label ID="LblMM" runat="server" Text="00"> </asp:Label>) &nbsp;PM(<asp:Label ID="LblPM" runat="server" Text="00"></asp:Label>)
                               <div style="display:none;">
                               <asp:TextBox ID="txtMM" runat="server"></asp:TextBox></th>
                        <th>
                                 Mobile No.</th>
                    </tr>
                </thead>

                <tbody>

                          
                                <asp:Repeater ID="Repeater1" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                        
                                        <td align="left">
                                        <asp:CheckBox ID="chkselect" runat="server" onclick="highlightRow1('TblReceivers');"  />
                                                <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                                    Visible="true"> </asp:Label>
                                                     <asp:Label ID="LblDnd" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "isdnd")%>' Visible="false" > </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LBLStudentName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LBLFatherName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LlbStId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>'
                                                    Visible="false"> </asp:Label>
                                                  <asp:Label ID="LBLMarks" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Mark")%>'
                                                    Visible="true"> </asp:Label> 
                                                     <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ParentUser")%>'
                                                    Visible="false"> </asp:Label> 
                                                     <asp:Label ID="lblUserName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ContactPerson")%>'
                                                    Visible="false"> </asp:Label> 
                                            </td>
                                             <td align="left">
                                                <asp:Label ID="LBLMobNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ContactMob")%>'
                                                    Visible="true" > </asp:Label>
                                                 
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                     </tbody>

                            </table>
                        </td>
                    </tr>
                    <tr style ="height :80px;">
                        <td style="text-align: center;"   colspan="2">
                            &nbsp;<asp:Button ID="BtnPreview" runat="server" Text="Preview" CssClass="btn btn-primary"/>
                    &nbsp;
                            <asp:Button ID="SaveButton" runat="server" Text="Send SMS" Height="36px"  CssClass="btn btn-primary"
                                Width="159px" OnClientClick="return confirm('Are you sure you want to Send Message?', 'SMS Alert')"  />
                        &nbsp; 
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label></td></tr><tr>
                        <td colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass"
                                Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator><ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
   
</asp:Content>

