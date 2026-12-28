<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Sms.aspx.vb" Inherits="TeacherDetails_Send_Sms" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Send Sms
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
<script>
         function settext(id) {
             var elm = document.getElementById(id)
             //       elm.style.color = "red"
             //document.getElementById(<% %>)= (id.innerHTML)
        document.getElementById('<%=Txtmsg.ClientID%>').value = id.innerHTML;

        //alert(id.innerHTML);
    }

    </script>
<script  language="javascript">
        function ShowHide(i) {
            if (i == 0) {
                document.getElementById("DivST").style.display = 'none';
            }
            if (i == 1) {

                document.getElementById("DivST").style.display = '';

            }
        }
    </script>
<script language = "Javascript">
    
     maxL = 320;
     var bName = navigator.appName;
     function taLimit(taObj) {

         if (taObj.value.length == maxL) return false;
         return true;
     }

     function taCount(taObj, Cnt) {
         objCnt = createObject(Cnt);
         objVal = taObj.value;

         if (objVal.length >= 160) {
             document.getElementById("ctl00_ContentPlaceHolder1_Lblsms2").textContent = "SMS 2 Started....";
             document.getElementById("ctl00_ContentPlaceHolder1_Lblsms2").innerText = "SMS 2 Started....";
             taObj.style.background = '#eeeeee';
         }
         if (objVal.length < 160) {
             document.getElementById("ctl00_ContentPlaceHolder1_Lblsms2").textContent = "";
             document.getElementById("ctl00_ContentPlaceHolder1_Lblsms2").innerText = "";
             taObj.style.background = '#FFFF99';
         }
         if (objVal.length > maxL) objVal = objVal.substring(0, maxL);
         if (objCnt) {
             if (bName == "Netscape") {
                 objCnt.textContent = maxL - objVal.length;
             }
             else { objCnt.innerText = maxL - objVal.length; }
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
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
<div class="osr-page">
<div class="osr-split">
<div class="osr-card">
  <h3 class="osr-h">Compose SMS</h3>
  <div class="osr-form">
    <div class="osr-f">
      <label>Send By</label>
      <asp:DropDownList ID="LstSenders" runat="server" Enabled="false" > </asp:DropDownList>
    </div>
    <div class="osr-f full">
      <label>Message <span class="osr-count">(<span id="myCounter">320</span> characters remaining)</span></label>
      <asp:TextBox ID="Txtmsg" runat="server" onKeyPress="return taLimit(this)" onKeyUp="return taCount(this,'myCounter')"  CssClass="form-control"    TextMode="MultiLine"></asp:TextBox>
      <asp:Label ID="Lblsms2" ForeColor="red"  runat="server" Text=""></asp:Label>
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
                                                                            <asp:CheckBox ID="Chkclass" runat="server"  onclick="highlightRow('Tblclass');"></asp:CheckBox>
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
    <asp:Button ID="Button1" runat="server" Text="Get List" CssClass="btn btn-primary" ValidationGroup="" />
  </div>
</div>
<div class="osr-card">
  <h3 class="osr-h">Saved messages</h3>
  <asp:DropDownList CssClass="form-control" ID="LstMgMSt" runat="server" AutoPostBack="true"   > </asp:DropDownList>
  <div class="osr-bar" style="margin:6px 0 0"><div></div><div class="osr-pager"><asp:Label ID="lblPageCountTop1" runat="server" Text=" "></asp:Label></div></div>
  <div class="osr-msglist">
  <asp:Repeater ID="Repeater2" runat="server">
    <ItemTemplate>
      <div class="osr-msgitem"><asp:Label  ID="LBLMsgMst" runat="server" CssClass="MSGMASTER" onclick="settext(this)"   ></asp:Label></div>
    </ItemTemplate>
  </asp:Repeater>
  </div>
</div>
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
                                        S.No.  </th>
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
                                     <th>
                                        <asp:Label ID="LBL5" runat="server" Text=""></asp:Label>
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                        <asp:Repeater ID="Repeater1" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td align="left">
                                        <asp:CheckBox ID="chkselect" runat="server"  onclick="highlightRow1('TblReceivers');"  />
                                        <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginId")%>'
                                            Visible="false"> </asp:Label>
                                            <asp:Label ID="LblDnd" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "IsDnd")%>'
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
                                     <td align="left">
                                        <asp:Label ID="LBLdtl5" runat="server" Visible="true"> </asp:Label>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                                </tbody>
                    </table>
</div>
<div class="osr-actions" style="margin-top:0">
  <asp:CheckBox ID="chkmsg" runat="server" Text="Send Message To Inbox" />
  <asp:Button ID="SaveButton" runat="server" Text="Send" CssClass="btn btn-primary"/>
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
       
    </asp:Panel>
</asp:Content>
