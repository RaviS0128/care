<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Email-Sender.aspx.vb" Inherits="Admin_MessageDetails_Email_Sender" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
       Compose Email
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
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

 
    <div>
       
        <div>
          
                <table width="100%" cellpadding="4" cellspacing="0" style="float: left;">
                    <tr style ="height :50px;">
                        <td style="width: 150px; text-align: right;" >
                            Send Email:&nbsp;
                        </td>
                        <td>
                            <asp:DropDownList ID="LstSenders" runat="server" Width="200px" CssClass="form-control"
                                >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr  style ="height :50px;">
                        <td style="width: 150px; text-align: right;" >
                            Select Subject:&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="txtSubject" runat="server" Width="95%" CssClass="form-control"
                                ></asp:TextBox>
                        </td>
                    </tr>
                    <tr  style ="height :50px;">
                        <td style="text-align: left ;"  colspan="2">
                           Write your message:&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td  colspan="2">
                            <cc1:Editor ID="Txtmsg" runat="server" Width="100%" Height="300px" />
                        </td>
                    </tr>
                    <tr  style ="height :50px;">
                        <td  style="width: 150px; text-align: right;">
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
                    <tr  style ="height :50px;">
                        <td  style="text-align: right;" colspan="2">
                            <div id="div" style="float: left; width: 100%; border: solid 0px red;">
                                <table width="100%" border="0">
                                    <tr>
                                        <td style="text-align: right;" >
                                            Select Wings:&nbsp;
                                        </td>
                                        <td  style="width: 150px; text-align: left;">
                                            <asp:DropDownList ID="LstWing" runat="server" Width="200px" AutoPostBack="true" CssClass="form-control"
                                                >
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                                <div id="DivST" style="float: left; width: 100%;  overflow: scroll;
                                    display: block; overflow-x: hidden; height: 150px; padding-bottom: 10px;">
                                    <table width="100%" >
                                        <tr>
                                            <td>
                                           <%--     <table id="Tblclass" cellpadding="0" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                                                    border-collapse: collapse;">
                                                    <headertemplate>
                                                    <tr>
                       
                                                        <th align="left" style="padding-left:5px;" width="10%">
                                                               <asp:CheckBox ID="ChkSelectAllclass" runat="server"   onclick="ColorAll(this);" ></asp:CheckBox>                  Select                  
                                                       </th>
                                                      <th align="left" style="padding-left:5px;" width="10%">
                                                               Class                  
                                                       </th>
                                                            
                                                       </tr>
                                                     </headertemplate>--%>
                                                   <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th> <asp:CheckBox ID="ChkSelectAllclass" runat="server"   onclick="ColorAll(this);" ></asp:CheckBox> Select</th>
                        <th> Class   </th>


                       
                    </tr>
                </thead>
                                                    <asp:Repeater ID="RPTCLass" runat="server">
                                                        <ItemTemplate>
                                                            <tr id="Ctr1">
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
                                    <asp:Button ID="Button1" runat="server" Text="Get Details" ValidationGroup="a" CssClass="btn btn-primary"/>
                                </center>
                            </div>
                            <%--<div id="DivT" style="float: left; width: 100%; border: solid 1px green;">
                                    </div>
                                    &nbsp;--%>
                        </td>
                    </tr>
                    <tr>
                        <td  style="text-align: right;" colspan="2">
                            &nbsp; &nbsp;
                        </td>
                    </tr>
                </table>
           
        </div>
        <div>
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
        <div>
           
                <div style="width: 98%; float: left; padding: 1%; border: solid 1px #DADBDD; overflow: scroll;
                    overflow-x: hidden; height: 300px;">
                <%--    <table id="TblReceivers" cellpadding="3" cellspacing="0" width="100%" border="1"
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
                          <th align="left" width="5%">
                                  <asp:Label ID="LBL5" runat="server" Text=""></asp:Label>      
                           </th>
                            
                       </tr>
                      
                       
                    </headertemplate>--%>
                        <%-- </table>--%>
                        <%--  <table cellpadding="0" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                            border-collapse: collapse;">--%>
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
                <br />
                <center>
                    <asp:Button ID="BtnPreview" runat="server" Text="Preview" CssClass="btn btn-primary" />
                    &nbsp;
                    <asp:Button ID="SaveButton" runat="server" Text="Send" CssClass="btn btn-primary"/>
                    <br />
                    <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                </center>
            
        </div>
    </div>
   
</asp:Content>

