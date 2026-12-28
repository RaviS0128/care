<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Exam-Status.aspx.vb" Inherits="Admin_MarksDetails_Exam_Status" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Exams Status
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    <div>

        <div>
            <div>
                <table width="100%" cellpadding="4" cellspacing="0PX">
                    <tr>
                        <td style="text-align: right;">Select&nbsp; Exam Group No.:</td>
                        <td>
                            <asp:DropDownList ID="LstGroupNo" runat="server" Width="250px"
                                CssClass="form-control">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <th style="text-align: right;">Status</th>
                        <td>
                            <asp:CheckBox ID="ChkActive" runat="server" />
                        </td>
                    </tr>


                    <tr>
                        <td colspan="2">
                            <center>
                                &nbsp;&nbsp;
                                <asp:Button ID="btngo" runat="server" Text="Go" CssClass="btn btn-primary"/>
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstGroupNo"
                                Display="None" ErrorMessage="Select Group No" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>


    </div>
</asp:Content>

