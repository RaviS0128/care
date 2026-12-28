<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Syllabus.aspx.vb" Inherits="TeacherDetails_Syllabus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Syllabus
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    
     <div class="ChildPageContainerAdmin">
        <div class="ChildPageContainerHeadingAdmin">
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
               
                <tr>
                    <td style="width: 80%;">
                        Syllabus for Class    <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true">
                            </asp:DropDownList>
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 10%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                         
                    </td>
                </tr>
            </table>
        </div>
        <br /><br />
        <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader' FadeTransitions="true"
            ContentCssClass='accordionContent'>
            <Panes>
            </Panes>
        </ajaxToolkit:Accordion>
    </div>
</asp:Content>

