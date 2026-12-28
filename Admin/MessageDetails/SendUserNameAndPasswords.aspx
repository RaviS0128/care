<%@ Page Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="SendUserNameAndPasswords.aspx.vb" Inherits="Main_Admin_ManageMessage_SendUserNameAndPasswords" title="Send User Name And Passwords" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    <style type="text/css">
        .style3
        {
            width: 223px;
        }
        .style4
        {
            width: 130px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">

    <script type="text/javascript" language="javascript">

    //  register for our events
    Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequest);
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequest);    
    
    function beginRequest(sender, args){
        // show the popup
        $find('ctl00_ContentPlaceHolder1_mdlPopup').show();        
    }

    function endRequest(sender, args) {
        //  hide the popup
        $find('ctl00_ContentPlaceHolder1_mdlPopup').hide();
    }

    </script>

   

    <script>
     function ShowHide(i)
    {
  
     
      if(i == 0 )
        {
       document.getElementById("DivST").style.display ='none';
        }
     if(i == 1 )
        {
       
        document.getElementById("DivST").style.display ='';
      
        }
    }
    </script>

    <%--<script language="javascript">      
        function textCounter(field,cntfield,maxlimit) {      
            var nr;      
            if (field.value.length > maxlimit)       
            {      
                field.value = field.value.substring(0, maxlimit);      
            }      
            else       
            {      
                nr = maxlimit -field.value.length;      
                document.getElementById(cntfield).innerHTML= nr + " Left:"      
            }   
            }   
 </script>--%>

    <script language="Javascript">
/**
 * DHTML textbox character counter script. Courtesy of SmartWebby.com (http://www.smartwebby.com/dhtml/)
 */

maxL=160;
var bName = navigator.appName;
function taLimit(taObj) {
	if (taObj.value.length==maxL) return false;
	return true;
}

function taCount(taObj,Cnt) { 
	objCnt=createObject(Cnt);
	objVal=taObj.value;
	if (objVal.length>maxL) objVal=objVal.substring(0,maxL);
	if (objCnt) {
		if(bName == "Netscape"){	
			objCnt.textContent=maxL-objVal.length;}
		else{objCnt.innerText=maxL-objVal.length;}
	}
	return true;
}
function createObject(objId) {
	if (document.getElementById) return document.getElementById(objId);
	else if (document.layers) return eval("document." + objId);
	else if (document.all) return eval("document.all." + objId);
	else return eval("document." + objId);
}
    </script>

    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div class="ChildPageContainerAdmin">
        <div class="ChildPageContainerHeadingAdmin">
            <table width="100%" cellpadding="0" cellpadding="0" border="0">
                <tr>
                    <td style="width: 90%;">
                        Send Username and passwords
                    </td>
                    <td style="width: 10%;">
                        <%--<a href="Default.aspx" style="text-decoration: none; color: white;">Menu </a>--%>
                    </td>
                </tr>
            </table>
        </div>
        <div class="ChildPageContainerDetailsAdmin">
            <div style="width: 95%; float: left; padding: 10px; border: dotted 1px black; float: left;">
                <table width="100%" cellpadding="0" cellspacing="5PX" style="float: left;">
                    <tr>
                        <td style="width: 150px; text-align: right;" class="style1">
                            Send By
                        </td>
                        <td>
                            <asp:DropDownList ID="LstSenders" runat="server" Width="200px" CssClass="Textboxnormal"
                                onfocus="this.className='textboxfocus'" onblur="this.className='Textboxnormal'">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="style1" style="width: 150px; text-align: right;">
                        </td>
                        <td>
                            <asp:CheckBox ID="chkallno" runat="server" Text="Send on all Mob.No." />
                            <asp:RadioButtonList ID="rdomobilelist" runat="server" Visible="false">
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" class="style3" colspan="2">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style1" colspan="2">
                            <center>
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td class="style1" style="width: 150px; text-align: right;">
                            Send To
                        </td>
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
                        <td class="style1" style="text-align: left;" colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstSenders"
                                Display="None" ErrorMessage="Select Sender" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                           
                        </td>
                    </tr>
                    <tr>
                        <td class="style1" style="text-align: right;" colspan="2">
                            <div id="div" style="float: left; width: 100%; border: solid 0px red;">
                                <table width="100%" border="0">
                                    <tr>
                                        <td style="text-align: right;" class="style4">
                                            Select Wings
                                        </td>
                                        <td class="style1" style="width: 150px; text-align: left;">
                                            <asp:DropDownList ID="LstWing" runat="server" Width="200px" AutoPostBack="true" CssClass="Textboxnormal"
                                                onfocus="this.className='textboxfocus'" onblur="this.className='Textboxnormal'">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                                <div id="DivST" style="float: left; width: 100%; border: solid 1px gray; overflow: scroll;
                                    overflow-x: hidden; height: 150px; padding-bottom: 10px;">
                                    <table width="100%" border="1" style="border: 1px solid #C0C0C0; border-collapse: collapse;">
                                        <tr>
                                            <td>
                                                <table id="Tblclass" cellpadding="0" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                                                    border-collapse: collapse;">
                                                    <headertemplate>
                                                    <tr bgcolor="Gainsboro">
                       
                                                      <th align="left" style="padding-left:5px;" width="10%">
                                                               <asp:CheckBox ID="ChkSelectAllclass" runat="server"   onclick="ColorAll(this);"  />
                                                               Select                  
                                                       </th>
                                                            
                                                        <th align="left" style="padding-left:5px;" width="10%">
                                                               Class                  
                                                       </th>
                                                            
                                                       </tr>
                                                    </headertemplate>
                                                    <asp:Repeater ID="RPTCLass" runat="server">
                                                        <ItemTemplate>
                                                            <tr bgcolor="#FFFFFF" onmouseover="this.bgColor='#FFFF99';" onmouseout="this.bgColor='#FFFFFF';">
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
                        <td class="style1" style="text-align: right;" colspan="2">
                            &nbsp; &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="ChildPageContainerHeadingAdmin">
            <table width="100%" cellpadding="0" cellpadding="0" border="0">
                <tr>
                    <td style="width: 75%;">
                        Select&nbsp; Receivers
                        <asp:Label ID="TotalRec" runat="server"></asp:Label>
                        &nbsp;<asp:Label ID="TotalSelected" runat="server" Text=" Total Selected : 0"></asp:Label>
                    </td>
                    <td style="width: 25%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                    </td>
                </tr>
            </table>
        </div>
        <div class="ChildPageContainerDetailsAdmin">
            <div style="width: 98%; float: left; padding: 10px; border: dotted 1px black;">
                <div style="width: 98%; float: left; padding: 10px; border: dotted 1px black; overflow: scroll;
                    overflow-x: hidden; height: 300px;">
                    <table id="TblReceivers" cellpadding="0" cellspacing="0" width="100%" border="1"
                        style="border: 1px solid #C0C0C0; border-collapse: collapse;">
                        <headertemplate>
                       <tr bgcolor="Gainsboro">
                       
                           <th align="left" width="5%">
                                 <asp:CheckBox ID="ChkSelectAll" runat="server"    onclick="ColorAll1(this);"></asp:CheckBox>                 
                       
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
                           <th align="left" width="5%">
                                  <asp:Label ID="LBL5" runat="server" Text=""></asp:Label>      
                           </th>
                            
                       </tr>
                      
                       
                    </headertemplate>
                        <%-- </table>--%>
                        <%--  <table cellpadding="0" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                            border-collapse: collapse;">--%>
                        <asp:Repeater ID="Repeater1" runat="server">
                            <ItemTemplate>
                                <tr bgcolor="#FFFFFF" onmouseover="this.bgColor='#FFFF99';" onmouseout="this.bgColor='#FFFFFF';">
                                    <td align="left">
                                        <asp:CheckBox ID="chkselect" runat="server" onclick="highlightRow1('TblReceivers');" />
                                        <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginId")%>'
                                            Visible="false"> </asp:Label>
                                        <asp:Label ID="LBLPassword" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Password")%>'
                                            Visible="false"> </asp:Label>
                                        <asp:Label ID="lblUserName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "UserName")%>'
                                            Visible="false"> </asp:Label>
                                        <asp:Label ID="LBLRName" runat="server" Visible="false"> </asp:Label>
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
                                    <td align="left">
                                        <asp:Label ID="LBLdtl5" runat="server" Visible="true"> </asp:Label>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </div>
                <br />
                <center>
                    <asp:CheckBox ID="chkmsg" runat="server" Text="Send Message To Inbox" />
                    <br />
                    <asp:Button ID="BtnPreview" runat="server" Text="Preview" />
                    &nbsp;
                    <asp:Button ID="SaveButton" runat="server" Text="Send" />
                    <br />
                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                </center>
            </div>
        </div>
    </div>
    <%--</ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ChkSelectAll" EventName="CheckedChanged" />
            <asp:AsyncPostBackTrigger ControlID="SaveButton" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    <ajaxToolkit:ModalPopupExtender ID="mdlPopup" runat="server" TargetControlID="pnlPopup"
        PopupControlID="pnlPopup" BackgroundCssClass="modalBackground" />
    <asp:Panel ID="pnlPopup" runat="server" Style="display: none">
        <div style="width: 99%; margin: 0px auto">
            <img src="/images/waiting.gif" />
        </div>
    </asp:Panel>--%>
</asp:Content>

