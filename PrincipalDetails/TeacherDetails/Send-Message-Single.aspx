<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message-Single.aspx.vb" Inherits="TeacherDetails_Send_Message_Single" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Send Message
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">

  

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>
               
           
                <div>
                
                  <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader'
                        FadeTransitions="true" ContentCssClass='accordionContent' RequireOpenedPane="false"
                        SelectedIndex="-1">
                        <Panes>
                            <ajaxToolkit:AccordionPane ID="AccordionPane1" runat="server">
                                <Header>
                                    Message Templates (click here to see templates)</Header>
                                <Content>
                                    <div id="Templates" style="width: 99%;  height: 320px; *height: 275px; overflow: scroll;
                                        overflow-x: hidden; float: left; margin-left: 0px; padding: 2px; border: solid 1px #6A6B6A;">
                                        <div class="ChildPageContainerHeadingAdmin">
                                            <table width="90%" cellpadding="0" cellspacing="0" border="0">
                                                <tr style ="height :50px;">
                                                    <td style="width: 75%;">
                                                        Messages
                                                        <asp:DropDownList ID="LstMgMSt" runat="server" AutoPostBack="true">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 25%; text-align: right;">
                                                        <asp:Label ID="lblPageCountTop1" runat="server" Text=" "></asp:Label>
                                                    </td>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                        <asp:Repeater ID="Repeater2" runat="server">
                                            <ItemTemplate>
                                                <div style="float: left; border: solid 1px black; width: 90%; height: auto; padding: 5px;
                                                    margin-top: 5px;">
                                                    <asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword"
                                                        Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>' ValidationGroup="no"></asp:LinkButton>
                                                    <%-- <asp:Label ID="LBLMsgMst" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>' ></asp:Label>--%>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </Content>
                            </ajaxToolkit:AccordionPane>
                        </Panes>
                    </ajaxToolkit:Accordion>
                    <br />
                    <div class="ChildPageContainerHeadingAdmin">
                        <table width="100%" cellpadding="0" cellpadding="0" border="0">
                            <tr style ="height :50px;">
                                <td style="width: 75%;">
                                    Your Message
                                </td>
                                <td style="width: 25%; text-align: right;">
                                </td>
                                </td>
                            </tr>
                        </table>
                    </div>
                
                    <div style="width: 100%; float: left;  border: solid 1px #E8E7E7;float:left;">
                        <table width="100%" cellpadding="5" cellspacing="5PX" style="float:left;">
                            <tr style ="height :50px;">
                                <td colspan="2" class="style1">
                                   <b> To :</b> <asp:Label ID="LBLToName" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr style ="height :50px;">
                                <td colspan="2" class="style1" >
                                    <b>Select Subject :</b>  <asp:TextBox ID="txtSubject" runat="server" Width="208px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr style ="height :50px;">
                                <td  style="text-align: center; background-color:Silver; color:#fff; font-weight:bold;" class="style3" colspan="2">
                                    MESSAGE
                                </td>
                            </tr>
                            <tr style ="height :50px;">
                                <td class="style1" colspan="2">
                                    <cc1:Editor ID="Txtmsg" runat="server" Width="99%" Height="200px" />
                                </td>
                            </tr>
                         
                            <tr style ="height :50px;">
                                <td class="style1" style="text-align: right;" colspan="2">
                                    <div id="div" style="float: left; width: 100%; border: solid 0px red;">
                                      
                                      
                                           <center>
                                           <center>
                            <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                            <br />
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </center>
                                        </center>
                                    </div>
                                    <%--<div id="DivT" style="float: left; width: 100%; border: solid 1px green;">
                                    </div>
                                    &nbsp;--%>
                                </td>
                            </tr>
                            <tr>
                                <td class="style1" style="text-align: right;" colspan="2">
                                    &nbsp; &nbsp;
                                </td>
                            </tr>
                        </table>
                    </div>
                    
                </div>
               
            </div>
        </ContentTemplate>
        <Triggers>
          
            <asp:AsyncPostBackTrigger ControlID="btnsave" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
   
</asp:Content>

