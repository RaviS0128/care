<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Create_Users.aspx.vb" Inherits="Admin_LoginDetails_Create_Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Create Users
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card osr-wiz">
<h3 class="osr-h">Create a new user</h3>
<asp:CreateUserWizard ID="CreateUserWizard1" runat="server" LoginCreatedUser="false"
        ContinueDestinationPageUrl="~/Admin/LoginDetails/Create_Users.aspx" Width="100%">
        <CreateUserButtonStyle Font-Bold="True" />
        <WizardSteps>
            <asp:CreateUserWizardStep ID="CreateUserWizardStep1" runat="server">
            </asp:CreateUserWizardStep>
            <asp:WizardStep ID="WizardStep1" runat="server" AllowReturn="False" OnActivate="AssignUserToRoles_Activate"
                OnDeactivate="AssignUserToRoles_Deactivate">
                <table>
                    <tr>
                        <th>
                            Select one or more roles for the user:
                        </th>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBoxList ID="CheckBoxList1" runat="server">
                            </asp:CheckBoxList>
                        </td>
                    </tr>
                </table>
            </asp:WizardStep>
            <asp:CompleteWizardStep ID="CompleteWizardStep1" runat="server" AllowReturn="false">
            </asp:CompleteWizardStep>
        </WizardSteps>
    </asp:CreateUserWizard>
</div>
</div>
</asp:Content>
