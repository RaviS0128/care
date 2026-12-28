<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Subject-Assing-To-Students.aspx.vb" Inherits="Admin_MarksDetails_Subject_Assing_To_Students" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Assign Subject to Students
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    <div>

        <div>
            <div>
                <table width="100%" style="margin-left: auto; margin-right: auto;" cellpadding="4" cellspacing="0">
                    <tr style="height: 60px;">
                        <th style="text-align: right; width: 50%;">Select Class
                        </th>
                        <td style="text-align: left; width: 50%;">
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"
                                CssClass="form-control">
                            </asp:DropDownList>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="text-align: center;" colspan="2">&nbsp;
                                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="text-align: right;" colspan="2">
                            <div style="float: left; width: 69%; padding: 1%; border: solid 1px gray; overflow: scroll; overflow-x: hidden; height: 300px;">

                                <center>
                                            <b>Select Students</b>
                                        </center>
                              
                                 <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>  <asp:CheckBox ID="ChkSelectAllclass"  Checked="true" runat="server"   onclick="ColorAll(this);" ></asp:CheckBox>Roll No </th>
                        <th>Name </th>


                        <th> Father Name</th>
                        
                    </tr>
                </thead>

                <tbody>

                                    <asp:Repeater ID="RPTCLass" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td align="left">
                                                    <asp:CheckBox ID="Chkclass" runat="server" onclick="highlightRow('Tblclass');" Checked="true"></asp:CheckBox>
                                                    <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>'
                                                        Visible="false"> </asp:Label>
                                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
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
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                    </tbody>
                                </table>

                            </div>

                            <div style="float: right; width: 25%; margin-left: 10px; padding: 1%; border: solid 1px gray; overflow: scroll; overflow-x: hidden; height: 300px;">

                                <center> <b>select subjects</b></center>

                               
                                 <table class="table"  id="TblReceivers">
                <thead class="thead-inverse">
                    <tr>
                        <th>S.No. </th>
                        <th> <asp:CheckBox ID="ChkSelectAll"  Checked="true" runat="server" onclick="ColorAll1(this);" />
                                   Subject Name   </th>


                       
                    </tr>
                </thead>

                <tbody>

                                    <asp:Repeater ID="Repeater1" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td align="left">
                                                    <asp:CheckBox ID="chkselect" Checked="true" runat="server" onclick="highlightRow1('TblReceivers');" />
                                                    <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectId")%>'
                                                        Visible="false"> </asp:Label>
                                                    <asp:Label ID="lblUserName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'> </asp:Label>
                                                </td>


                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                      </tbody>
                                </table>

                            </div>
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td style="text-align: center;" colspan="2">
                            <asp:Button ID="btnsave" runat="server" Text="Save" Width="71px" CssClass="btn btn-primary" />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnsaveshow" CssClass="btn btn-primary" runat="server" Text="Show Assigned Subject"
                                Width="221px" />
                        </td>
                    </tr>
                    <tr style="height: 60px;">
                        <td colspan="2">&nbsp;</td>
                    </tr>
                    <tr style="height: 60px;">
                        <td colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstClass"
                                Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    <div>
        <table width="100%" cellpadding="0" cellpadding="0" border="0">
            <tr style="height: 60px;">
                <td style="width: 40%;">Assigned  Subjects 
                            <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>

                    &nbsp;</td>
                <td style="width: 60%; text-align: right;">
                    <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <div>
         <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th> Subject Assigned To ( <asp:Label ID="LBlTitle" runat="server" Visible="true"> </asp:Label>)</th>
                        
                    </tr>
                </thead>

                <tbody>

       <%-- <table cellpadding="4" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0; border-collapse: collapse;">
            <headertemplate>
                       <tr>
                       
                             <th align="left" width="10%">
                              Subject Assigned To ( <asp:Label ID="LBlTitle" runat="server" Visible="true"> </asp:Label>)
                           </th>
                     
                            
                       </tr>
                    </headertemplate>--%>
            <asp:Repeater ID="Repeater2" runat="server">
                <ItemTemplate>
                    <tr>

                        <td align="left">
                            <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                Visible="true"> </asp:Label>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
                     </tbody>
        </table>

    </div>

</asp:Content>

