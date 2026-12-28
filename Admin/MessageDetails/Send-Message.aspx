<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Send-Message.aspx.vb" Inherits="Admin_MessageDetails_Send_Message" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Send Message
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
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

        maxL = 160;
        var bName = navigator.appName;
        function taLimit(taObj) {
            if (taObj.value.length == maxL) return false;
            return true;
        }

        function taCount(taObj, Cnt) {
            objCnt = createObject(Cnt);
            objVal = taObj.value;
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

    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div>

        <div>
            <div style="width: 68%; float: left; padding: 1%; margin-top: 10px; float: left;">
                <table width="100%" cellpadding="2" cellspacing="0PX" style="float: left;">
                    <tr>
                        <td style="width: 150px; text-align: right;">Send By:&nbsp;
                        </td>
                        <td>
                            <asp:DropDownList ID="LstSenders" runat="server" Width="250px" CssClass="form-control">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 150px; text-align: right;"></td>
                        <td>
                            <asp:CheckBox ID="chkallno" runat="server" Text="Send on all Mob.No." />
                            <asp:RadioButtonList ID="rdomobilelist" runat="server" Visible="false">
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: left;" colspan="2">Message ( <span id="myCounter">160</span> characters remaining)
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <center>
                                <asp:TextBox ID="Txtmsg" runat="server" Height="100px" Width="400px" onKeyPress="return taLimit(this)"
                                    onKeyUp="return taCount(this,'myCounter')" TextMode="MultiLine" CssClass="form-control"
                                    ></asp:TextBox>
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 150px; text-align: right;">Send To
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
                        <td style="text-align: left;" colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstSenders"
                                Display="None" ErrorMessage="Select Sender" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="Txtmsg"
                                Display="None" ErrorMessage="Message is Blank" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right;" colspan="2">
                            <div id="div" style="float: left; width: 100%; border: solid 0px red;">
                                <table width="100%" border="0">
                                    <tr>
                                        <td style="text-align: right;" class="style4">Select Wings
                                        </td>
                                        <td style="width: 150px; text-align: left;">
                                            <asp:DropDownList ID="LstWing" runat="server" Width="200px" AutoPostBack="true" CssClass="form-control">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                                <div id="DivST" style="float: left; width: 100%; overflow: scroll; overflow-x: hidden; height: 150px; padding-bottom: 10px;">
                                    <table width="100%">
                                        <tr>
                                            <td>
                                                <%-- <table id="Tblclass" cellpadding="0" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0; border-collapse: collapse;">
                                                    <headertemplate>
                                                    <tr style ="background-color :#428bca; color :#fff;">
                       
                                                      <th align="left" style="padding-left:5px;" width="10%">
                                                               <asp:CheckBox ID="ChkSelectAllclass" runat="server"   onclick="ColorAll(this);"  />
                                                               Select                  
                                                       </th>
                                                            
                                                        <th align="left" style="padding-left:5px;" width="10%">
                                                               Class                  
                                                       </th>
                                                            
                                                       </tr>
                                                    </headertemplate>--%>
                                                <table class="table" id="Tblclass">
                                                    <thead class="thead-inverse">
                                                        <tr>
                                                            <th>
                                                                <asp:CheckBox ID="ChkSelectAllclass" runat="server" onclick="ColorAll(this);" />
                                                                Select    </th>
                                                            <th>Class         </th>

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
                                                                        <asp:Label ID="LBLCLass" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ClassName")%>'
                                                                            Visible="true"> </asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <center>
                                    <asp:Button ID="Button1" runat="server" Text="Get Details" ValidationGroup="a" CssClass="btn btn-primary"/>
                                </center>
                            </div>
                            <%--<div id="DivT" style="float: left; width: 100%; border: solid 1px green;">
                                    </div>
                                    &nbsp;--%>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right;" colspan="2">&nbsp; &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
            <div style="width: 29%; height: 300px; margin-top: 10px; overflow: scroll; overflow-x: hidden; float: right; border: solid 1px #DADBDD;">
                <div>
                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td style="width: 95%;">Messages
                                <asp:DropDownList ID="LstMgMSt" runat="server" AutoPostBack="true" CssClass="form-control">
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
                        <div id="msg" style="float: left; width: 90%; height: auto; margin-left: 3%; padding: 5px; margin-top: 5px; font-weight: normal;">
                            <%--<asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword"
                                        Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>'></asp:LinkButton>--%>
                            <asp:Label ID="LBLMsgMst" runat="server" CssClass="MSGMASTER" onclick="settext(this)"></asp:Label>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td style="width: 75%;">Select&nbsp; Receivers
                        <asp:Label ID="TotalRec" runat="server"></asp:Label>
                        &nbsp;<asp:Label ID="TotalSelected" runat="server" Text=" Total Selected : 0"></asp:Label>
                    </td>
                    <td style="width: 25%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>

                </tr>
            </table>
        </div>
        <div>
            <%--<div style="width: 98%; float: left; padding: 1%; border: solid 1px #DADBDD; overflow: scroll; overflow-x: hidden; height: 300px;">
                <table id="TblReceivers" cellpadding="3" cellspacing="0" width="100%" border="1"
                    style="border: 1px solid #C0C0C0; border-collapse: collapse;">
                    <headertemplate>
                       <tr style ="background-color :#428bca; color :#fff;">
                       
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
            --%>
            <div style="width: 98%; float: left; padding: 1%;  overflow: scroll;
                    overflow-x: hidden; height: 300px;">
                <table class="table">
                    <thead class="thead-inverse">
                        <tr>
                            <th>S.No. 
                                <asp:CheckBox ID="ChkSelectAll" runat="server" onclick="ColorAll1(this);"></asp:CheckBox>
                            </th>
                            <th>
                                <asp:Label ID="lbl1" runat="server" Text=""></asp:Label>
                            </th>


                            <th>
                                <asp:Label ID="LBL2" runat="server" Text=""></asp:Label>
                            </th>
                            <th>
                                <asp:Label ID="LBL3" runat="server" Text=""></asp:Label></th>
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
                                        <asp:CheckBox ID="chkselect" runat="server" onclick="highlightRow1('TblReceivers');" />
                                        <asp:Label ID="LlbId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginId")%>'
                                            Visible="false"> </asp:Label>
                                        <asp:Label ID="LblDnd" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "isdnd")%>'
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
                    </tbody>
                </table>
            </div>
            <br />
            <div style="float: left;">
                <asp:CheckBox ID="chkmsg" runat="server" Text="Send Message To Inbox" />
            </div>
            <center>
                <div style ="margin-top :50px; float :left ; margin-left :20px;">

               
                    <br />
                    <asp:Button ID="BtnPreview" runat="server" Text="Preview"  CssClass="btn btn-primary"/>
                    &nbsp;
                    <asp:Button ID="SaveButton" runat="server" Text="Send" CssClass="btn btn-primary"/>
                    <br />
                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                     </div>
                </center>
        </div>

    </div>

</asp:Content>

