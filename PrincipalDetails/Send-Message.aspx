<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message.aspx.vb" Inherits="PrincipalDetails_Send_Message" %>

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


        function ShowHide(i) {


            if (i == 0) {
                document.getElementById("DivST").style.display = 'none';

            }
            if (i == 1) {

                document.getElementById("DivST").style.display = '';

            }
        }

    </script>

    <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div class="ChildPageContainerAdmin">
      
        <div class="ChildPageContainerDetailsAdmin">
             <div style="width: 68%; float: left; padding: 1%; background:#F1F1F1; margin-top:10px;border: solid 1px #DADBDD; float: left;">
                <table width="100%" cellpadding="2" cellspacing="0PX" style="float: left;">
                    <tr>
                        <th style="width: 150px; text-align: right;"  >
                            Send By
                        </th>
                        <td>
                            <asp:DropDownList ID="LstSenders" runat="server" Width="200px" CssClass="form-control"
                                >
                            </asp:DropDownList>
                            
                            &nbsp;
                            
                            <asp:CheckBox ID="ChkMe" runat="server" Text="Me" Checked="false"  />
                            
                        </td>
                    </tr>
                    <tr>
                        <th style="width: 150px; text-align: right;"  >
                            Select Subject
                        </th>
                        <td>
                            <asp:TextBox ID="txtSubject" runat="server" Width="276px" CssClass="form-control"
                                ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th style="text-align: center;" class="style3" colspan="2">
                            Message
                        </th>
                    </tr>
                    <tr>
                        <td   colspan="2">
                            <cc1:Editor ID="Txtmsg" runat="server" Width="99%" Height="200px" />
                        </td>
                    </tr>
                    <tr>
                        <th   style="width: 150px; text-align: right;">
                            Send To
                        </th>
                        <td>
                            <asp:RadioButton ID="RDOTeacher" runat="server" Text="Teachers" GroupName="a" Checked="true"
                                onclick="return ShowHide(0)" />
                            &nbsp;
                            <asp:RadioButton ID="RDOParent" runat="server" Text="Parents" GroupName="a" onclick="return ShowHide(1)" />
                            &nbsp;
                            <asp:RadioButton ID="RDOStudent" runat="server" Text="Students" GroupName="a" onclick="return ShowHide(1)" />
                        </td>
                    </tr>
                    <tr>
                        <td   style="text-align: right;" colspan="2">
                            <div id="div" style="float: left; width: 100%; border: solid 0px red;">
                                <table width="100%" border="0">
                                    <tr>
                                        <th style="text-align: right;"  >
                                            Select Wings
                                        </th>
                                        <td   style="width: 150px; text-align: left;">
                                            <asp:DropDownList ID="LstWing" runat="server" Width="200px" AutoPostBack="true" CssClass="form-control"
                                                >
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                                <div id="DivST" style="float: left; width: 100%; border: solid 1px gray; overflow: scroll;
                                    display: block; overflow-x: hidden; height: 150px; padding-bottom: 10px;">
                                    <table width="100%" border="1" style="border: 1px solid #C0C0C0; border-collapse: collapse;">
                                        <tr>
                                            <td>
                                                <table id="Tblclass" cellpadding="0" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                                                    border-collapse: collapse;">
                                                    <headertemplate>
                                                    <tr style ="background-color :#428bca; color :#fff;">
                       
                                                        <th align="left" style="padding-left:5px;" width="10%">
                                                               <asp:CheckBox ID="ChkSelectAllclass" runat="server"   onclick="ColorAll(this);" ></asp:CheckBox>                  Select                  
                                                       </th>
                                                      <th align="left" style="padding-left:5px;" width="10%">
                                                               Class                  
                                                       </th>
                                                            
                                                       </tr>
                                                     </headertemplate>
                                                    <asp:Repeater ID="RPTCLass" runat="server">
                                                        <ItemTemplate>
                                                            <tr bgcolor="#FFFFFF" id="Ctr1">
                                                                <td align="left" style="padding-left: 5px;">
                                                                    <asp:CheckBox ID="Chkclass" runat="server" onclick="highlightRow('Tblclass');"></asp:CheckBox>
                                                                </td>
                                                                <td align="left" style="padding-left: 5px;">
                                                                    <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CLassID")%>'
                                                                        Visible="false"> </asp:Label>
                                                                    <asp:Label ID="LBLCLass" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ClassName")%>'
                                                                        Visible="true"> </asp:Label>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <center>
                                    <asp:Button ID="Button1" runat="server" Text="Get Details" ValidationGroup="a" />
                                </center>
                            </div>
                            <%--<div id="DivT" style="float: left; width: 100%; border: solid 1px green;">
                                    </div>
                                    &nbsp;--%>
                        </td>
                    </tr>
                    <tr>
                        <td   style="text-align: right;" colspan="2">
                            &nbsp; &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
             <div style="width: 29%; height: 430px; margin-top:10px;  overflow: scroll; overflow-x: hidden;
                float: right;   border: solid 1px #DADBDD;">
                <div class="ChildPageContainerHeadingAdmin">
                    <table width="100%" cellpadding="0"  cellspacing="0" border="0">
                        <tr>
                            <td style="width: 95%;">
                                MSG
                                <asp:DropDownList ID="LstMgMSt" runat="server" AutoPostBack="true" CssClass="form-control"
                                    >
                                </asp:DropDownList>
                            </td>
                            <td style="width: 5%; text-align: right;">
                                <asp:Label ID="lblPageCountTop1" runat="server" Text=" "></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
                <asp:Repeater ID="Repeater2" runat="server">
                    <ItemTemplate>
                       <div id="msg" style="float: left; border: solid 1px #E8E8E8; width: 90%; height: auto; margin-left:3%;
                            padding: 5px; margin-top: 5px; font-weight:normal;" onmouseover="this.style.background='#E0F3C0'"
                            onmouseout="this.style.background='#F1F1F1'">
                            <asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword"
                                Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>'></asp:LinkButton>
                            <%-- <asp:Label ID="LBLMsgMst" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>' ></asp:Label>--%>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
        <div class="ChildPageContainerHeadingAdmin">
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td style="width: 75%;">
                        Select&nbsp; Receivers
                        <asp:Label ID="TotalRec" runat="server"></asp:Label>
                        &nbsp;<asp:Label ID="TotalSelected" runat="server" Text=" Total Selected : 0"></asp:Label>
                    </td>
                    <td style="width: 25%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div class="ChildPageContainerDetailsAdmin">
            
               <div style="width: 98%; float: left; padding: 1%; border: solid 1px #DADBDD; overflow: scroll;
                    overflow-x: hidden; height: 300px;">
                    <table id="TblReceivers" cellpadding="3" cellspacing="0" width="100%" border="1"
                        style="border: 1px solid #C0C0C0; border-collapse: collapse;">
                        <headertemplate>
                       <tr style ="background-color :#428bca; color :#fff;">
                           <th align="left" width="5%">
                                 <asp:CheckBox ID="ChkSelectAll" runat="server"   onclick="ColorAll1(this);" ></asp:CheckBox>                 
                       
                              Sl.No.              
                           </th>
                       <th align="left" width="5%">
                                <asp:Label ID="lbl1" runat="server" Text=""></asp:Label>                         
                           </th>
                             <th align="left" width="5%">
                                <asp:Label ID="LBL2" runat="server" Text=""></asp:Label>                         
                           </th>
                           <th align="left" width="5%">
                            <asp:Label ID="LBL3" runat="server" Text=""></asp:Label>        
                                                  
                           </th>
                           <th align="left" width="5%">
                                  <asp:Label ID="LBL4" runat="server" Text=""></asp:Label>      
                           </th>
                          
                            
                       </tr>
                      
                       
                    </headertemplate>
                        <%-- </table>--%>
                        <%--  <table cellpadding="0" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                            border-collapse: collapse;">--%>
                        <asp:Repeater ID="Repeater1" runat="server">
                            <ItemTemplate>
                                <tr bgcolor="#FFFFFF" onmouseover="this.bgColor='#E0F3C0';" onmouseout="this.bgColor='#FFFFFF';">
                                    <td align="left">
                                        <asp:CheckBox ID="chkselect" runat="server" onclick="highlightRow1('TblReceivers');" />
                                        <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginId")%>'
                                            Visible="false"> </asp:Label>
                                        <asp:Label ID="lblUserName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "UserName")%>'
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
                    </table>
                </div>
                <br />
                <center>
                    <asp:Button ID="BtnPreview" runat="server" Text="Preview" />
                    &nbsp;<asp:Button ID="SaveButton" runat="server" Text="Send" />
                    <br />
                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                </center>
            
        </div>
    </div>
   
</asp:Content>

