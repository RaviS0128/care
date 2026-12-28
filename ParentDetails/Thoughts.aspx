<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Thoughts.aspx.vb" Inherits="ParentDetails_Thoughts" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" 
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Thoughts
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
      <div>
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr style ="height :50px;">
                    <td style="width: 90%;">
                        
                    </td>
                    <td style="width: 10%;">
                        <%--<a href="Default.aspx" style="text-decoration: none; color: white;">Menu </a>--%>
                    </td>
                </tr>
            </table>
        </div>
        <div>
        <div style="width: 98%; float:left  ; color:#204703; padding: 1%; background-color:#E9F3E2; border: 1px solid #C4E2AF; margin-TOP:10PX;">
        <b style="color:Black;">  Note: </b> 
         “Dear Parent, You can submit your valuable thought over here,
                            which you wish to share will all. It will be displayed for a day or two after the
                            approval. Thanks.”
         </div> 
           <div style="width: 98%; background-color:#E7E7E7; float:left; padding: 1%; border: 1px solid #C0C0C0; margin-TOP:10PX;">
                <table width="100%" cellpadding="5" cellspacing="0PX">
                      <tr style="">
                        <td style="text-align: left;" class="style1" colspan="2">
                           <span style="font-size:14px;"> Enter the thought </span>
                        </td>
                    </tr>
                  
                      <tr style ="height :50px;">
                        <td style="text-align: center;" class="style1" colspan="2">
                         <cc1:Editor ID="txtThought" runat="server"  Width="99%" height="200px"/>
                           
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td colspan="2">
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

