<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Specified-Email-Sender.aspx.vb" Inherits="Admin_MessageDetails_Specified_Email_Sender" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Compose Email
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
        function ShowHide(lst) {


            if (lst.selectedIndex == 1) {
                document.getElementById("DivST").style.display = 'none';
                document.getElementById("DivRoute").style.display = 'none';

            }

            if (lst.selectedIndex == 2) {
                document.getElementById("DivST").style.display = 'none';
                document.getElementById("DivRoute").style.display = 'none';
            }



            if (lst.selectedIndex == 3) {
                document.getElementById("DivST").style.display = 'none';
                document.getElementById("DivRoute").style.display = 'none';
            }
            if (lst.selectedIndex == 4) {

                document.getElementById("DivST").style.display = '';
                document.getElementById("DivRoute").style.display = 'none';
            }
            if (lst.selectedIndex == 5) {

                document.getElementById("DivST").style.display = '';
                document.getElementById("DivRoute").style.display = 'none';
            }
            if (lst.selectedIndex == 6) {

                document.getElementById("DivST").style.display = 'none';
                document.getElementById("DivRoute").style.display = '';
            }
        }
    </script>


    <script language="Javascript">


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
            <div style="width: 98%; float: left; padding: 1%; float: left;">
                <table width="100%" cellpadding="0" cellspacing="5PX" style="float: left;">
                    <tr style="height: 50px;">
                        <td style="width: 150px; text-align: right;">Send By:&nbsp;</td>
                        <td>
                            <asp:DropDownList ID="LstSenders" runat="server" Width="200px" CssClass="form-control">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td style="width: 150px; text-align: right;">Select Message Type:&nbsp;</td>
                        <td>
                            <asp:DropDownList ID="LstMessageType" runat="server" Width="200px" onclick="ShowHide(this)" CssClass="form-control">
                                <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                <asp:ListItem Text="Present" Value="Present"></asp:ListItem>
                                <asp:ListItem Text="Absenties" Value="Absenties"></asp:ListItem>
                                <asp:ListItem Text="Leave" Value="Leave"></asp:ListItem>
                                <asp:ListItem Text="Birthday" Value="Birthday"></asp:ListItem>
                                <asp:ListItem Text="Aniversary" Value="Aniversary"></asp:ListItem>
                                <asp:ListItem Text="BusRoute" Value="Bus Route"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td style="width: 150px; text-align: right;">Date:&nbsp;</td>
                        <td>
                            <asp:TextBox ID="Txtdate" runat="server" Width="200px" CssClass="form-control"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="Txtdate"
                                FirstDayOfWeek="Monday" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td style="width: 150px; text-align: right;">Subject:&nbsp;</td>
                        <td>
                            <asp:TextBox ID="txtSubject" runat="server" Width="95%" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td colspan="2">
                            <div id="DivRoute" style="float: left; width: 100%; border: solid 0px gray; padding-bottom: 10px;">
                                <table>
                                    <tr>
                                        <td style="width: 150px; text-align: right;">Select Rute No&nbsp;                                             </td>
                                        <td>
                                            <asp:DropDownList ID="LstRoutes" runat="server">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div id="DivST" style="float: left; width: 100%; border: solid 0px gray; padding-bottom: 10px;">
                                <table>
                                    <tr>
                                        <td style="width: 150px; text-align: right;">Select User Type:&nbsp;
                                        </td>
                                        <td>
                                            <asp:RadioButton ID="RDOMother" runat="server" Checked="true" GroupName="a" Text="Mother" />
                                            &nbsp; &nbsp;<br />
                                            <asp:RadioButton ID="RDOFather" runat="server" GroupName="a" Text="Father" />
                                            <br />
                                            <asp:RadioButton ID="RDOTeacher" runat="server" GroupName="a" Text="Teachers" />
                                            <br />
                                            <asp:RadioButton ID="RDOStudent" runat="server" GroupName="a" Text="Students" />

                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>

                    <tr style="height: 50px;">
                        <td colspan="2">
                            <center>
                                           <cc1:Editor ID="Txtmsg" runat="server" Width="99%" Height="300px" />
                                     </center>
                        </td>
                    </tr>

                    <tr style="height: 50px;">
                        <td style="text-align: right;" colspan="2">
                            <div id="div" style="float: left; width: 100%; border: solid 0px red;">
                                <center>
                                            <asp:Button ID="Button1" runat="server" Text="Get Details" CssClass="btn btn-primary"/>
                                        </center>
                            </div>
                            <%--<div id="DivT" style="float: left; width: 100%; border: solid 1px green;">
                                    </div>
                                    &nbsp;--%>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: left;" colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="LstSenders"
                                Display="None" ErrorMessage="Select Sender" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LstMessageType"
                                Display="None" ErrorMessage="Select Message Type" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender3"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="Txtdate"
                                Display="None" ErrorMessage="Select Date" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="Txtmsg"
                                Display="None" ErrorMessage="Message is Blank" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender4"
                                TargetControlID="RequiredFieldValidator4" HighlightCssClass="validatorCalloutHighlight" />


                        </td>
                    </tr>
                </table>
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

            <div style="width: 100%; float: left; overflow: scroll; overflow-x: hidden; height: 300px;">
                <%-- <table  id="TblReceivers" cellpadding="3" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                        border-collapse: collapse;">
                        <headertemplate>
                       <tr style ="background-color :#428bca; color :#fff;">
                           <th align="left" width="5%">
                                 <asp:CheckBox ID="ChkSelectAll" runat="server"  onclick="ColorAll1(this);" ></asp:CheckBox>                 
                       
                              S.No.              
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
                      
                       
                    </headertemplate>--%>
                <table class="table" id="TblReceivers">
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
            <table width="97%">
                <tr>
                    <td colspan="2" align="center">&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="BtnPreview" runat="server" Text="Preview" CssClass="btn btn-primary" />
                    </td>
                    <td>&nbsp;<asp:Button ID="SaveButton" runat="server" Text="Send" CssClass="btn btn-primary" />
                    </td>
                </tr>
                <td colspan="2" align="center">
                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                </td>
            </table>

        </div>
    </div>

</asp:Content>

