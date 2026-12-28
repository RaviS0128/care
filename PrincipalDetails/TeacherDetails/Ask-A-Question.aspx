<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Ask-A-Question.aspx.vb" Inherits="TeacherDetails_Ask_A_Question" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Ask a question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <div>
        
        <div style="width: 98%; float:left  ; color:#204703; padding: 1%;  margin-TOP:10PX;">
        <b style="color:Black;">  Note: </b>
         “Dear Teacher, You can ask questions,
                            which you wish to share with all. any one can answer it. It will be displayed 
                with in a day or two after the
                            approval. Thanks.”
         </div>
        <div>
           <div style="width: 98%; float:left; padding: 1%;">
                <table width="100%" cellpadding="5" cellspacing="0PX">
                    <tr style ="height :60px;">
                        <td style="text-align: left ;">
                           <b>  Write a Question</b>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td style="text-align: center;">
                            <cc1:Editor ID="txtThought" runat="server" Width="100%" Height="200px" />
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td>
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td>
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Submit" Width="72px" CssClass="btn btn-primary"/>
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

