<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Student-Transport-Mark.aspx.vb" Inherits="Admin_TransportDetails_Student_Transport_Mark" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Assign Routes
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
    <div class="ChildPageContainerAdmin">

        <div class="ChildPageContainerDetailsAdmin">

            <table width="100%" cellpadding="4" cellspacing="0PX">
                <tr style="height: 50px;">
                    <td style="text-align: right;">Select Class :&nbsp;&nbsp;&nbsp;
                    </td>
                    <td style="margin-left: 80px">
                        <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
                <tr style="height: 50px;">
                    <td style="text-align: left;" colspan="2">
                        <b style="text-align: left; font-family: Arial; font-size: 20px;">Select Students for  using School Transport</b>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: right;" colspan="2">
                        <div id="DivST" style="float: left; width: 100%; border: solid 0px gray; overflow: scroll; overflow-x: hidden; height: 150px; padding-bottom: 10px;">
                            <table class="table">
                                <thead class="thead-inverse">
                                    <tr>
                                        <th>
                                            <asp:CheckBox ID="ChkSelectAllclass" runat="server" onclick="ColorAll(this);" />
                                            Roll No.</th>
                                        <th>Student Name </th>
                                        <th>Father Name</th>

                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="RPTCLass" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <th scope="row">


                                                    <asp:CheckBox ID="chkclass" runat="server" onclick="highlightRow('Tblclass');" Checked='<%#DataBinder.Eval(Container.DataItem, "Transport")%>'></asp:CheckBox>
                                                    <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StID")%>'
                                                        Visible="false"> </asp:Label>
                                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                                        Visible="true"> </asp:Label></th>
                                                <th>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                                        Visible="true"> </asp:Label></th>
                                                <th>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                                        Visible="true"> </asp:Label></th>

                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>

                                </tbody>
                            </table>

                        </div>
                    </td>
                </tr>
                <tr style="height: 80px;">
                    <td style="text-align: center;" colspan="2">
                        <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
                        <button type="reset" class="btn btn-default">Reset</button>
                    </td>
                </tr>
                <tr style="height: 60px;">
                    <td colspan="2">
                        <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                    </td>
                </tr>
                <tr>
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
</asp:Content>

