<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message.aspx.vb" Inherits="Student_Send_Message" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
       Send Message
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <script type="text/javascript" language="javascript">

        //  register for our events
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequest);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequest);

        function beginRequest(sender, args) {
            // show the popup
            $find('ctl00_ContentPlaceHolder1_mdlPopup').show();
        }

        function endRequest(sender, args) {
            //  hide the popup
            $find('ctl00_ContentPlaceHolder1_mdlPopup').hide();
        }

    </script>

    <%-- <script>
    function settext(id)
    {
//      var elm = document.getElementById(id) 
//       elm.style.color = "red"
      //document.getElementById(<% %>)= (id.innerHTML)
      document.getElementById('<%=Txtmsg.ClientID%>').value = "aaaa";
      alert("hi");
    }
    
    </script>--%>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div >
               
                <br /><br />
                <div>
                    <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader'
                        FadeTransitions="true" ContentCssClass='accordionContent' RequireOpenedPane="false"
                        SelectedIndex="-1">
                        <Panes>
                            <ajaxToolkit:AccordionPane ID="AccordionPane1" runat="server">
                                <Header>
                                    Message Templates (click here to see templates)</Header>
                                <Content>
                                    <div id="Templates" style="width:99%; height: 320px; *height: 275px; overflow: scroll;
                                        overflow-x: hidden; float: left; margin-left: 0px;  padding: 3px; background-color:#E6E6E6; border: solid 1px #6A6B6A;">
                                        <div class="ChildPageContainerHeadingAdmin">
                                            <table width="90%" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td style="width: 75%;">
                                                        Messages
                                                        <asp:DropDownList ID="LstMgMSt" runat="server" AutoPostBack="true">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 25%; text-align: right;">
                                                        <asp:Label ID="lblPageCountTop1" runat="server" Text=" "></asp:Label>
                                                    </td>
                                                     
                                                </tr>
                                            </table>
                                        </div>
                                        <asp:Repeater ID="Repeater2" runat="server">
                                            <ItemTemplate>
                                                <div class="text-back" style="float: left;   width: 98%; height: auto; padding: 1%;
                                                    margin-top: 5px;" >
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
                        <table width="100%" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                                <td style="width: 75%;">
                                    Your Message
                                </td>
                                <td style="width: 25%; text-align: right;">
                                </td>
                                
                            </tr>
                        </table>
                    </div>
                    <div class="ChildPageContainerDetailsAdmin" >
                        <div style="width: 98%; float: left; border: solid 1px #E5E5E4; border-top:00px; background:#F0F0F0; padding:1%; ">
                            <table width="100%" cellpadding="5" cellspacing="0PX">
                                <tr>
                                    <td style="width: 150px; text-align: left ;" class="style1" colspan="2">
                                    <center>
                                       <b style="color:#508117"> SUBJECT :</b>
                                   
                                        <asp:TextBox ID="txtSubject" runat="server" Width="276px" CssClass="form-control"
                                            ></asp:TextBox>
                                            </center>
                                    </td>
                                </tr>
                                <tr style="background-color:#EBF5E0; ">
                                    <td style="text-align: center;border:1px solid #E3E3E3" class="style3" colspan="2">
                                       <b style="color:#508117;">~ COMPOSE MESSAGE ~</b>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style1" colspan="2">
                                        <cc1:Editor ID="Txtmsg" runat="server" Width="100%" Height="200px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style1" colspan="2">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtSubject"
                                            Display="None" ErrorMessage="Please Enter Subject" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                        <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                            TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="ChildPageContainerHeadingAdmin">
                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td style="width: 75%;">
                                Select&nbsp; Receivers
                                <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="TotalSelected" runat="server" Text=" Total Selected : 0"></asp:Label>
                            </td>
                            <td style="width: 25%; text-align: right;">
                                <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                            </td>
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="ChildPageContainerDetailsAdmin">
                    <div style="width: 100%; float: left;  border:1px solid #E3E3E3; border-top:0px; border-right:0px;">
                        <div style="width: 98%; float: left; padding:1%;  overflow: scroll;
                            overflow-x: hidden; height: 300px;">
                            <table id="TblReceivers" cellpadding="5" cellspacing="0" width="100%" border="1"
                                style="border: 1px solid #C0C0C0; border-collapse: collapse;">
                                <headertemplate>
                       <tr bgcolor="Gainsboro">
                           <th align="left" width="5%">
                                 <asp:CheckBox ID="ChkSelectAll" runat="server"   Checked="false"  onclick="ColorAll1(this);" ></asp:CheckBox>                 
                       
                              Sl.No.              
                           </th>
                       
                           <th align="left" width="5%">
                               Teacher's Name                   
                           </th>
                          
                            
                       </tr>
                    </headertemplate>
                                <asp:Repeater ID="Repeater1" runat="server">
                                    <ItemTemplate>
                                        <tr bgcolor="#FFFFFF" onmouseover="this.bgColor='#DAF1C0';" onmouseout="this.bgColor='#FFFFFF';">
                                            <td align="left">
                                                <asp:CheckBox ID="chkselect" runat="server" Checked="false" onclick="highlightRow1('TblReceivers');" />
                                                <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginID")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LblName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </table>
                        </div>
                        <br />
                        <center>
                            <asp:Button ID="SaveButton" runat="server" Text="Send" CssClass="btn btn-primary"/>
                            <br />
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </center>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ChkSelectAll" EventName="CheckedChanged" />
            <asp:AsyncPostBackTrigger ControlID="SaveButton" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    <ajaxToolkit:ModalPopupExtender ID="mdlPopup" runat="server" TargetControlID="pnlPopup"
        PopupControlID="pnlPopup" BackgroundCssClass="modalBackground" />
    <asp:Panel ID="pnlPopup" runat="server" Style="display: none">
        <div style="width: 99%; margin: 0px auto">
            <center>
                <img src="/images/waiting.gif" /></center>
        </div>
    </asp:Panel>
</asp:Content>

