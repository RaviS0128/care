<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Ask-Question.aspx.vb" Inherits="Student_Ask_Question" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Ask A Question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <div>
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td style="width: 90%;">
                      
                    </td>
                    <td style="width: 10%;">
                       
                    </td>
                </tr>
            </table>
        </div>
        <div style="width: 98%; float:left  ; color:#204703; padding: 1%; background-color:#E9F3E2; border: 1px solid #C4E2AF; margin-TOP:10PX;">
        <b style="color:Black;">  NOTE: </b> <b>
                “Dear Student, You can ask questions, which you wish to share with all. any one 
                can answer it. It will be displayed with in a day or two after the approval. 
                Thanks.”</b>
         </div>
        <div>
            <div style="width: 98%; background-color:#E7E7E7; float:left; padding: 1%; border: 1px solid #C0C0C0; margin-TOP:10PX;">
                <table width="100%" cellpadding="5" cellspacing="0PX">
                    <tr style ="height :50px;">
                        <td style="text-align: center;" class="style1">
                             <b> WRITE A QUESTION </b>   
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: center;" class="style1">
                            <cc1:Editor ID="txtThought" runat="server" Width="100%" Height="200px" />
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td>
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td>
                            <center>
                                <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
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

