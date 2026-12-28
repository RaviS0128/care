<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Syllabus.aspx.vb" Inherits="Student_Syllabus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Syllabus
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div>
        <table width="100%" border="0" cellpadding="0" border="0" cellspacing="0">
            <tr>
                <td style="width: 40%;">Syllabus
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                </td>
                <td style="width: 60%; text-align: right;">
                    <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <div>

        <table width="100%">
            <tr style="display: none;">
                <td height="20px" align="right" valign="top">Select Class
                </td>
                <td>
                    <asp:DropDownList ID="LstClass" runat="server" Width="300px" AutoPostBack="true"
                        CssClass="form-control">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height: 60px;">
                <td height="20px" align="right">Select Subject:
                </td>
                <td>
                    <asp:DropDownList ID="LstSubject" runat="server" Width="300px" CssClass="form-control">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height: 60px;">
                <td height="20px" align="right">Select Term:
                </td>
                <td>
                    <asp:DropDownList ID="ddlTearm" runat="server" Width="300px" CssClass="form-control">
                        <asp:ListItem Value="0">Select Term</asp:ListItem>
                        <asp:ListItem Value="1">Term 1</asp:ListItem>
                        <asp:ListItem Value="2">Term 2</asp:ListItem>
                        <asp:ListItem Value="3">PRWings</asp:ListItem>
                    </asp:DropDownList>

                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:Button ID="btnGo" runat="server" Text="GO" CssClass="btn btn-primary" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstClass"
                        Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                        TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstSubject"
                        Display="None" ErrorMessage="Select Subject" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                        TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlTearm"
                        Display="None" ErrorMessage="Select Term" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                        TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                </td>
            </tr>
            <tr valign="middle">
                <td colspan="2" align="center">
                    <asp:Label ID="lblMsg" runat="server"
                        Text="Sorry, Syllabus is not available...!" Visible="False" Font-Bold="True"
                        Font-Names="Verdana" ForeColor="#003300"></asp:Label>

                    <asp:Button ID="btnOk" runat="server" Text="OK" Visible="false" /></td>
            </tr>

        </table>
        <asp:Label ID="Label1" runat="server" Text="Label" Visible="false"></asp:Label>
        <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader'
            FadeTransitions="true" RequireOpenedPane="true" ContentCssClass='accordionContent'>
            <Panes>
            </Panes>
        </ajaxToolkit:Accordion>
    </div>
</asp:Content>

