<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Attendence.aspx.vb" Inherits="Student_Attendence" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     My Attendance
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
      
        
    <div>
      
         <div>
          
        
        
            <table width="100%" border="0" cellpadding="0"  border="0"  cellspacing="0" align="left" > 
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
        <br /><br />
        <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader' FadeTransitions="true"
            ContentCssClass='accordionContent'>
            <Panes>
            </Panes>
        </ajaxToolkit:Accordion>
    </div>
</asp:Content>

