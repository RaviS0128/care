<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message-Single.aspx.vb" Inherits="PrincipalDetails_Send_Message_Single" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Send Single Message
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

    <script>
        function ShowHide(i) {


            if (i == 0) {
                document.getElementById("DivST").style.display = 'none';



            }
            if (i == 1) {

                document.getElementById("DivST").style.display = '';

            }
        }
    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="ChildPageContainerAdmin">
                <div class="ChildPageContainerHeadingAdmin">
                    <table width="100%" cellpadding="0" cellpadding="0" border="0">
                        <tr>
                            <td style="width: 90%;">
                               
                            </td>
                            <td style="width: 10%;">
                                <%--<a href="Default.aspx" style="text-decoration: none; color: white;">Menu </a>--%>
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="ChildPageContainerDetailsAdmin">
                  <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader'
                        FadeTransitions="true" ContentCssClass='accordionContent' RequireOpenedPane="false"
                        SelectedIndex="-1">
                        <Panes>
                            <ajaxToolkit:AccordionPane ID="AccordionPane1" runat="server">
                                <Header>
                                    Message Templates (click here to see templates)</Header>
                                <Content>
                                    <div id="Templates" style="width: 99%;  height: 320px; *height: 275px; overflow: scroll;
                                        overflow-x: hidden; float: left; margin-left: 0px; padding: 2px; border: dotted 1px black;">
                                        <div class="ChildPageContainerHeadingAdmin">
                                            <table width="90%" cellpadding="5" cellpadding="0" border="0">
                                                <tr>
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
                            <tr>
                                <td style="width: 75%;">
                                    Your Message
                                </td>
                                <td style="width: 25%; text-align: right;">
                                </td>
                                </td>
                            </tr>
                        </table>
                    </div>
                
                    <div style="width: 100%; float: left;  border: dotted 1px black;float:left;">
                        <table width="100%" cellpadding="0" cellspacing="5PX" style="float:left;">
                            <tr>
                                <td colspan="2" class="style1">
                                    To : <asp:Label ID="LBLToName" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" class="style1">
                                    Select Subject :  <asp:TextBox ID="txtSubject" runat="server" Width="208px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center;" class="style3" colspan="2">
                                    Message
                                </td>
                            </tr>
                            <tr>
                                <td class="style1" colspan="2">
                                    <cc1:Editor ID="Txtmsg" runat="server" Width="99%" Height="200px" />
                                </td>
                            </tr>
                         
                            <tr>
                                <td class="style1" style="text-align: right;" colspan="2">
                                    <div id="div" style="float: left; width: 100%; border: solid 0px red;">
                                      
                                      
                                           <center>
                                           <center>
                            <asp:Button ID="SaveButton" runat="server" Text="Send" style="height: 26px" />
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
          
            <asp:AsyncPostBackTrigger ControlID="SaveButton" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
   
</asp:Content>

