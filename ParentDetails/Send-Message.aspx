<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message.aspx.vb" Inherits="ParentDetails_Send_Message" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Send Message
                         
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
   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
   <ContentTemplate >
    <div>
        
         <div>
          <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader' FadeTransitions="true"
           ContentCssClass='accordionContent' RequireOpenedPane="false" SelectedIndex=-1  >
             <Panes>
            <ajaxToolkit:AccordionPane id="AccordionPane1" runat="server"  >
            <Header>  Click here to see message templates</Header>
                <Content>
              <div id="Templates" style="width:99%;height:320px; *height:275px; overflow:scroll; overflow-x:hidden; float: left; margin-left: 0px; padding: 2px; border: dotted 1px black;">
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
                         <div class="text-back" style="float: left;   width: 98%; height: auto; padding: 1%;
                                                    margin-top: 5px;" >
                             <asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword"
                                           Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>' ValidationGroup="no" ></asp:LinkButton>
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
         <div>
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
    <div>
                        <div style="width: 98%; float: left; border: solid 1px #E5E5E4; border-top:00px; background:#F0F0F0; padding:1%; ">
                            <table width="100%" cellpadding="5" cellspacing="0PX">
                                <tr>
                                    <td style="width: 150px; text-align: left ;"  colspan="2">
                                   
                                      <span style ="color :#336699;" >Subject</span>
                                   
                                        <asp:TextBox ID="txtSubject" runat="server" Width="276px" CssClass="form-control" ></asp:TextBox>
                                           
                                    </td>
                                </tr>
                                <tr style="background-color:#EBF5E0; ">
                                    <td style="text-align: left ;border:1px solid #E3E3E3" class="style3" colspan="2">
                                       <span style ="color :#336699;" > Compose Message</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td  colspan="2">
                                        <cc1:Editor ID="Txtmsg" runat="server" Width="100%" Height="200px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td  colspan="2">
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
       <div>
                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td style="width: 25%;">
                                Select&nbsp; Receivers
                                <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="TotalSelected" runat="server" Text=" Total Selected : 0"></asp:Label>
                            </td>
                            <td style="width: 75%; text-align: right;">
                                <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                            </td>
                            </td>
                        </tr>
                    </table>
                </div>
                <div>
                    <div style="width: 100%; float: left;  border:1px solid #E3E3E3; border-top:0px; border-right:0px;">
                        <div style="width: 98%; float: left; padding:1%;  overflow: scroll;
                            overflow-x: hidden; height: 300px;">
                              <table class="table">
  <thead class="thead-inverse">
    <tr>
      <th>
          <asp:CheckBox ID="ChkSelectAll" runat="server"   Checked="false"  onclick="ColorAll1(this);" ></asp:CheckBox>  
          S.No. </th>
      <th>Teacher Name    </th>
      
    </tr>
  </thead>
  <tbody>
                       
                    </headertemplate>
                                <asp:Repeater ID="Repeater1" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkselect" runat="server" Checked="false" onclick="highlightRow1('TblReceivers');" />
                                                <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginID")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="LblName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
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
</asp:Content>

