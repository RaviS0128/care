<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Marks-Entry.aspx.vb" Inherits="TeacherDetails_Marks_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Marks Entry
    <style type="text/css">
        .style1
        {
            width: 90%;
        }
        .style2
        {
            width: 263px;
        }
    </style>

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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    
        


    <div>
       
        <div>
            <div style="width:98%; margin-left: auto; margin-right: auto; padding: 1%; border: solid 1px #DFDFDF;">
                <table width="100%" cellpadding="0" cellspacing="5PX" border="0">
                    <tr style ="height :50px;">
                        <td style="text-align: right; width:40%;" class="style2">
                            Select Class&nbsp; :</td>
                        <td style="text-align: left ; width:60%;">
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'" >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" class="style2">
                            Select Subject :</td>
                        <td>
                            <asp:DropDownList ID="LstSubject" runat="server" Width="250px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" class="style2">
                            Select Exam :</td>
                        <td>
                            <asp:DropDownList ID="LstExam" runat="server" Width="250px"  
                                CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"
                             AutoPostBack="true"   >
                            </asp:DropDownList>
                            &nbsp;<asp:Button ID="Button1" runat="server" Text="Go" Width="50px" CssClass="btn btn-primary"/>
                            <asp:Label ID="LBLExamActive" runat="server" Text="" Visible="false" ></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" class="style2">
                            Exam Date :</td>
                        <td>
                             <asp:TextBox ID="TxtDate" runat="server"  CssClass="form-control" 
                                onfocus="this.className='textboxfocus'"  
                                onblur="this.className='form-control'" Height="28px" Width="250px"></asp:TextBox>
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday"   Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender></td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: center;" class="style1" colspan="2">
                            <b>Select Students</b>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" class="style1" colspan="2">
                            <table cellpadding="2" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                                border-collapse: collapse;">
                                <headertemplate>
                       <tr bgcolor="Gainsboro">
                       
                       <th align="left" width="10%">
                                 RollNo</th>
                     
                       
                             <th align="left" width="32%">
                                 Name</th>
                     
                              <th align="left" width="32%">
                                  Father Name</th>
                                 
                           <th align="left" width="25%"> 
                               Marks&nbsp;&nbsp;&nbsp; MM(<asp:Label ID="LblMM" runat="server" Text="00"> </asp:Label>) &nbsp;PM(<asp:Label ID="LblPM" runat="server" Text="00"></asp:Label>
                               )
                               <div style="display:none;">
                               <asp:TextBox ID="txtMM" runat="server"></asp:TextBox>
                               </div>
                           </th>
                       </tr>
                    </headertemplate>
                                <asp:Repeater ID="Repeater2" runat="server">
                                    <ItemTemplate>
                                        <tr bgcolor="#FFFFFF" >
                                        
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
                                                <asp:TextBox ID="TxtMarks" runat="server" onKeyUp="return ChkMax(this)"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'" ></asp:TextBox>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </table>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: center;" class="style1" colspan="2">
                            <asp:Button ID="SaveButton" runat="server" Text="Save" Height="36px"  CssClass="btn btn-primary"
                                Width="79px" OnClientClick="return confirm('Are you sure you want to Save this record?', 'Save Alert')"  />
                            &nbsp; <asp:Button ID="SaveButton0" CssClass="btn btn-primary" runat="server" Text="Delete" Height="36px" OnClientClick="return confirm('Are you sure you want to Delete this record?')" 
                                Width="79px" />
                        </td>
                    </tr>
                    <tr style ="height :50px;">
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

