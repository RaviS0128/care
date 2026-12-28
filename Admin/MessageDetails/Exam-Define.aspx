<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Exam-Define.aspx.vb" Inherits="Admin_MarksDetails_Exam_Define" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Define Exams
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
     <div>
         <div>
            <div>
                <table width="60%" cellpadding="4" cellspacing="0PX" style="margin-left: auto; margin-right: auto;">
                    <tr style ="height :60px;">
                        <td style="text-align: right;">
                            Exam Name:
                        </td>
                        <td>
                            <asp:TextBox ID="TxtExamName" runat="server" CssClass="form-control" ></asp:TextBox>
                            <asp:Label ID="Lblid" runat="server" Visible="FALSE"></asp:Label>
                        </td>
                    </tr>  
                    
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Max Marks:
                        </td>
                        <td>
                            <asp:TextBox ID="TxtMaxMarks" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Pass Marks:
                        </td>
                        <td>
                            <asp:TextBox ID="TxtMinMarks" runat="server" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Group No.:
                        </td>
                        <td>
                            <asp:TextBox ID="TxtGroupNo" runat="server" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Exam Date:
                        </td>
                        <td>
                            <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday"  Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Active For Marks Entry:
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkActive" runat="server" Checked="true" />
                        </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Show to Students:
                        </td>
                        <td>
                            <asp:CheckBox ID="Chkshow" runat="server" />
                        </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Select Class
                        </td>
                        <td>
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" CssClass="form-control">
                            </asp:DropDownList>
                           
                        </td>
                         <td>
                         <asp:Button ID="Button1" runat="server" Text="Go" CssClass="btn btn-primary"/>
                              </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td style="text-align: right;">
                            Select Subject:
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr  style ="height :60px;">
                        <td colspan="2">
                            <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>Subject No. </th>
                        <th>Subject </th>

                    </tr>
                </thead>

                <tbody>
                          
                                <asp:Repeater ID="Repeater2" runat="server">
                                    <ItemTemplate>
                                        <tr  style ="height :60px;">
                                            <td align="left" style="padding-left: 5px;">
                                                <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectId")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SLNO")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:CheckBox ID="chkselect" runat="server" />
                                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                     </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr style ="height :40px;">
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :40px;">
                        <td colspan="2">
                            <center>
                                &nbsp;&nbsp;
                                <%--<asp:Button ID="SaveButton0" runat="server" Text="Add and Save" />--%>
                                  <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                            </center>
                        </td>
                    </tr>
                    <tr style ="height :40px;">
                        <td colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass"
                                Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table width="100%" cellpadding="0" cellpadding="0" border="0">
                <tr style ="height :40px;">
                    <td style="width: 40%;">
                       
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div style ="margin-top :20px;">
           
               <%-- <table>
                    <headertemplate>
                       <tr  style ="height :60px;">
                        <th align="left" width="5%">
                               Class                     
                           </th>
                        
                           <th align="left" width="15%">
                               Subject
                           </th>
                             <th align="left" width="15%">
                              Exams
                           </th>
                            <th align="left" width="10%">
                              Group No.
                           </th>
                              <th align="left" width="10%">
                              M.M.
                           </th>
                             <th align="left" width="10%">
                              P.M.
                           </th>
                               <th align="left" width="10%">
                             Active
                           </th>
                             <th align="left" width="10%">
                             Show
                           </th>
                           <th align="left" width="10%">
                              Edit
                           </th>
                           <th align="left" width="10%">
                              Delete
                           </th>
                       </tr>
                    </headertemplate>--%>
            <table class="table">
                <thead class="thead-inverse">
                    <tr>
                       <th >
                               Class                     
                           </th>
                        
                           <th >
                               Subject
                           </th>
                             <th>
                              Exams
                           </th>
                            <th>
                              Group No.
                           </th>
                              <th>
                              M.M.
                           </th>
                             <th>
                              P.M.
                           </th>
                               <th>
                             Active
                           </th>
                             <th >
                             Show
                           </th>
                           <th>
                              Edit
                           </th>
                           <th>
                              Delete
                           </th>
                    </tr>
                </thead>

                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr  style ="height :60px;">
                                <td align="left">
                                    <asp:Label ID="LBlExamId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Examid")%>'
                                        Visible="false"> </asp:Label>
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ExamName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Groupno")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MaxMarks")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label6" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "PassMarks")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "Active")%>'
                                        Enabled="false" />
                                </td>
                                <td align="left">
                                    <asp:CheckBox ID="CheckBox2" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "Show")%>'
                                        Enabled="false" />
                                </td>
                                <td align="left">
                                    <a href="Exam-Define.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "ExamId")%>&Page=<%#PageNo %>"">
                                        <img width="17px" height="17px" src='../../Images/Edite.png' /></a>
                                </td>
                                <td align="left">
                                    <a href="Exam-Define.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "ExamId")%>&Page=<%#PageNo %>""
                                        onclick="return confirm('Are you sure you want to delete this record?')"><img width="17px" height="17px" src='../../Images/deletes.png' /></a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                     </tbody>
                </table>
        
        </div>
    </div>
</asp:Content>

