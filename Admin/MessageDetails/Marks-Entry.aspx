<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Marks-Entry.aspx.vb" Inherits="Admin_MarksDetails_Marks_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Marks Entry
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
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">

    <div>
        <div>
            <div>
                <table width="600px" style="margin-left: auto; margin-right: auto;" cellpadding="4" cellspacing="0">
                    <tr style="height: 60px;">
                        <td style="text-align: right; width: 40%;">Select Class&nbsp; :
                        </td>
                        <td style="text-align: left; width: 60%;">
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"
                                CssClass="form-control">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="text-align: right;">Select Subject :
                        </td>
                        <td>
                            <asp:DropDownList ID="LstSubject" runat="server" Width="250px" CssClass="form-control"
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="text-align: right;">Select Exam :
                        </td>
                        <td>
                            <asp:DropDownList ID="LstExam" runat="server" Width="250px" CssClass="form-control"
                                AutoPostBack="true">
                            </asp:DropDownList>
                            &nbsp;<asp:Button ID="Button1" runat="server" Text="Search" Width="100px" CssClass="btn btn-primary" /><br />
                            <asp:Label ID="LBLExamActive" runat="server" Text="" Visible="false"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="text-align: right;">Exam Date :
                        </td>
                        <td>
                            <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control" Width="250px"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                            <%--  <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control" Height="18px" Width="250px"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>--%>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" class="style1" colspan="2">
                            Select Students
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right;" class="style1" colspan="2">
                             <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th> Roll No.</th>
                        <th>Name </th>


                        <th>Father Name</th>
                        <th> Marks&nbsp;&nbsp;&nbsp; MM(<asp:Label ID="LblMM" runat="server" Text="00"> </asp:Label>) &nbsp;PM(<asp:Label ID="LblPM" runat="server" Text="00"></asp:Label>)
                               <div style="display:none;">
                               <asp:TextBox ID="txtMM" runat="server"></asp:TextBox></th>
                    </tr>
                </thead>

                <tbody>

                         
                                <asp:Repeater ID="Repeater2" runat="server">
                                    <ItemTemplate>
                                        <tr>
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
                                                <asp:TextBox ID="TxtMarks" runat="server" onKeyUp="return ChkMax(this)" CssClass="Textboxnormal"
                                                    onfocus="this.className='textboxfocus'" onblur="this.className='Textboxnormal'"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                     </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" class="style1" colspan="2">
                            <asp:Button ID="SaveButton" runat="server" Text="Save" Height="36px" Width="79px" CssClass="btn btn-primary"
                                OnClientClick="return confirm('Are you sure you want to Save this record?', 'Save Alert')" />
                            &nbsp;
                            <asp:Button ID="SaveButton0" runat="server" Text="Delete" CssClass="btn btn-primary" Height="36px" OnClientClick="return confirm('Are you sure you want to Delete this record?')"
                                Width="109px" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass"
                                Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator><ajaxToolkit:ValidatorCalloutExtender
                                    runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3"
                                    HighlightCssClass="validatorCalloutHighlight" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>

</asp:Content>

