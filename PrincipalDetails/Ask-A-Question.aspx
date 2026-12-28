<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Ask-A-Question.aspx.vb" Inherits="PrincipalDetails_Ask_A_Question" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Ask a question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <div >
       
          <div style="width: 98%; float:left  ; color:#204703; padding: 1%; background-color:#E9F3E2; border: 1px solid #C4E2AF; margin-TOP:10PX;">
        <b style="color:Black;">  NOTE: </b> <b>
         “Dear Teacher, You can ask questions,
                            which you wish to share with all. any one can answer it. It will be displayed 
                with in a day or two after the
                            approval. Thanks.”</b>
         </div>
        <div class="ChildPageContainerDetailsAdmin">
           <div style="width: 98%; background-color:#E7E7E7; float:left; padding: 1%; border: 1px solid #C0C0C0; margin-TOP:10PX;">
                <table width="100%" cellpadding="5" cellspacing="0PX">
                    <tr>
                        <td style="text-align: center;" class="style1">
                           <b> Write a Question</b>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" class="style1">
                            <cc1:Editor ID="txtThought" runat="server" Width="100%" Height="200px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Submit" Width="72px" />
                            </center>
                        </td>
                    </tr>
                    <tr>
                       
                    </tr>
                </table>
            </div>
          
        </div>
    </div>
</asp:Content>

