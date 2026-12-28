<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message.aspx.vb" Inherits="TeacherDetails_Send_Message" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Send Message
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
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
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Message templates</h3>
<ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%' HeaderCssClass='accordionHeader'
                        FadeTransitions="true" ContentCssClass='accordionContent' RequireOpenedPane="false"
                        SelectedIndex="-1">
<Panes>
<ajaxToolkit:AccordionPane ID="AccordionPane1" runat="server">
<Header>Message Templates (click here to see templates)</Header>
<Content>
<div class="osr-form" style="grid-template-columns:1fr"><asp:DropDownList CssClass="form-control" ID="LstMgMSt" runat="server" AutoPostBack="true"> </asp:DropDownList></div>
<div class="osr-bar" style="margin:6px 0 0"><div></div><div class="osr-pager"><asp:Label ID="lblPageCountTop1" runat="server" Text=" "></asp:Label></div></div>
<div class="osr-msglist" id="Templates">
<asp:Repeater ID="Repeater2" runat="server">
<ItemTemplate>
<div class="osr-msgitem"><asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword" Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>' ValidationGroup="no"></asp:LinkButton></div>
</ItemTemplate>
</asp:Repeater>
</div>
</Content>
</ajaxToolkit:AccordionPane>
</Panes>
</ajaxToolkit:Accordion>
</div>
<div class="osr-card">
  <h3 class="osr-h">Your message</h3>
  <div class="osr-form">
    <div class="osr-f full">
      <label>Subject</label>
      <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f full">
      <label>Write Message</label>
      <div class="osr-editor"><cc1:Editor ID="Txtmsg" runat="server" Height="200px" /></div>
    </div>
    <div class="osr-f">
      <label>Send To</label>
      <div class="osr-chk"><asp:RadioButton ID="RDOTeacher" runat="server" Text="Teachers" GroupName="a" Checked="true" onclick="return ShowHide(0)" />
        <asp:RadioButton ID="RDOParent" runat="server" Text="Parents" GroupName="a" onclick="return ShowHide(1)" />
        <asp:RadioButton ID="RDOStudent" runat="server" Text="Students" GroupName="a" onclick="return ShowHide(1)" /></div>
    </div>
    <div class="osr-f">
      <label>Select Wing</label>
      <asp:DropDownList ID="LstWing" runat="server" AutoPostBack="true" Visible="false"> </asp:DropDownList>
    </div>
    <div class="osr-f full">
      <label>Select Class</label>
      <div id="DivST" class="osr-scroll">
<table class="table" id="Tblclass">
                                                            <thead>
                                                    <tr style ="background-color :#428bca; color :#fff;">
                                                        <th>
                                                               <asp:CheckBox ID="ChkSelectAllclass" runat="server"    onclick="ColorAll(this);"></asp:CheckBox>                  Select                  
                                                       </th>
                                                      <th>
                                                               Class                  
                                                       </th>
                                                       </tr>
                                                    </thead>
                                                            <tbody>
<asp:Repeater ID="RPTCLass" runat="server">
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td align="left" style="padding-left: 5px;">
                                                                            <asp:CheckBox ID="Chkclass" runat="server" onclick="highlightRow('Tblclass');"></asp:CheckBox>
                                                                        </td>
                                                                        <td align="left" style="padding-left: 5px;">
                                                                            <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CLassID")%>'
                                                                                Visible="false"> </asp:Label>
                                                                            <asp:Label ID="LBLCLass" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                                                                Visible="true"> </asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                            </asp:Repeater>
</tbody>
                                                        </table>
      </div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="Button1" runat="server" Text="Get List" ValidationGroup="" CssClass="btn btn-primary" />
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtSubject" Display="None" ErrorMessage="Please Enter Subject" SetFocusOnError="true" ValidationGroup="g1"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div>Select Receivers <asp:Label ID="TotalRec" runat="server"></asp:Label> <asp:Label ID="TotalSelected" runat="server" Text=" Total Selected : 0"></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw osr-scroll" style="max-height:340px">
<table class="table">
                            <thead>
                                <tr>
                                    <th>
                                        <asp:CheckBox ID="ChkSelectAll" runat="server" onclick="ColorAll1(this);"></asp:CheckBox>
                                        Sl.No.  </th>
                                    <th>
                                        <asp:Label ID="lbl1" runat="server" Text=""></asp:Label>
                                    </th>
                                    <th>
                                        <asp:Label ID="LBL2" runat="server" Text=""></asp:Label>
                                    </th>
                                    <th>
                                        <asp:Label ID="LBL3" runat="server" Text=""></asp:Label>
                                    </th>
                                    <th>
                                        <asp:Label ID="LBL4" runat="server" Text=""></asp:Label>
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="Repeater1" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td align="left">
                                                <asp:CheckBox ID="chkselect" runat="server" onclick="highlightRow1('TblReceivers');" />
                                                <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginId")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:Label ID="lblName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "UserName")%>'
                                                    Visible="false"> </asp:Label>
                                                <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>'
                                                    Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LBLdtl1" runat="server" Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LBLdtl2" runat="server" Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LBLdtl3" runat="server" Visible="true"> </asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:Label ID="LBLdtl4" runat="server" Visible="true"> </asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:Button ID="SaveButton" runat="server" Text="Send" ValidationGroup="g1" CssClass="btn btn-primary"/>
  <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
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
        </div>
    </asp:Panel>
</asp:Content>
