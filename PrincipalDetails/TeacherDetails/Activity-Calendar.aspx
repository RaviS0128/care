<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Activity-Calendar.aspx.vb" Inherits="TeacherDetails_Activity_Calendar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Activities Calendar
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <style type="text/css">
.accordionContent {
background-color: #D3DEEF;
border-color: -moz-use-text-color #2F4F4F #2F4F4F;
border-right: 1px dashed #2F4F4F;
border-style: none dashed dashed;
border-width: medium 1px 1px;
padding: 10px 5px 5px;
width:100%;
}
.accordionHeaderSelected {
background-color: #5078B3;
border: 1px solid #2F4F4F;
color: white;
cursor: pointer;
font-family: Arial,Sans-Serif;
font-size: 12px;
font-weight: bold;
margin-top: 5px;
padding: 5px;
width:100%;
}
.accordionHeader {
background-color: #2E4D7B;
border: 1px solid #2F4F4F;
color: white;
cursor: pointer;
font-family: Arial,Sans-Serif;
font-size: 12px;
font-weight: bold;
margin-top: 5px;
padding: 5px;
width:100%;
}
.href
{
color:White; 
font-weight:bold;
text-decoration:none;
}
</style>
    <div>
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td style="width: 40%;">
                       
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                      
                    </td>
                    <td style="width: 60%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader' FadeTransitions="true"
            ContentCssClass='accordionContent'  RequireOpenedPane="false">
            <Panes>
            </Panes>
        </ajaxToolkit:Accordion>
    </div>
</asp:Content>

