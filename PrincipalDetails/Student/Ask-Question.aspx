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
       
        <div>
            <div style="width: 98%;  float:left; padding: 1%;">
                <table width="100%" >
                    <tr style ="height :50px;">
                        <td style="text-align: left ;" class="style1">
                             <b>  Write a question </b>   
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

