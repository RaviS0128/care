<%@ Page Title="" Language="VB" Debug ="true"  MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Message.aspx.vb" Inherits="Admin_MessageDetails_Add_Message" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" 
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Add Message
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    
<div>
       
        <div>
            <div style="width: 600px; margin-left:auto; margin-right:auto; padding: 10px; ">
                <table width="100%" cellpadding="0" cellspacing="5PX">
                   
                    <tr style ="height :50px;">
                        <td style="width: 100px; text-align: right;">
                            Message Ttitle: &nbsp;</td>
                        <td>
                            <asp:TextBox ID="TXTMsgTitle" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="width: 100px; text-align: right;">
                            Subject:&nbsp;</td>
                        <td>
                            <asp:TextBox ID="TXTSubject" runat="server" Width="250px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="width: 100px; text-align: right;">
                            Message&nbsp;</td>
                        <td>
                            <asp:Label ID="LblMsgLength" runat="server" ></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: center;" colspan="2">
                            <asp:TextBox ID="txtmsg" runat="server" Width="328px" CssClass="form-control"  Height="155px" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Shown to &nbsp;</td>
                        <td>
                             <asp:CheckBox ID="chkTeacher" runat="server" Text="Teacher" />
                             <asp:CheckBox ID="CHKStudents" runat="server" Text="Students" />
                             <asp:CheckBox ID="chkparents" runat="server" Text="Parents" />
                             
                             </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                             <center>
                               <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                             </center>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                          <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                ControlToValidate="TXTMsgTitle" Display="None" ErrorMessage="Enter Message Title"
                                SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                ControlToValidate="TXTSubject" Display="None" ErrorMessage="Enter Subject"
                                SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                                ControlToValidate="txtmsg" Display="None" ErrorMessage="Enter Message"
                                SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                       
                        </td>
                    </tr>
                </table>
            </div>
        </div>
          <div>
          
                        Total  Messages
                   
        </div>
        <%-- <div>
           
                 <table cellpadding="3" cellspacing="0" width="100%" border=1 
                            style="border: 1px solid #C0C0C0; border-collapse: collapse; ">
                     <headertemplate>
                       <tr>
                           <th align="left" width="5%">
                                  Slno               
                           </th>
                             <th align="left" width="50%">
                               Message Title 
                           </th>
                              <th align="left" width="5%">
                                 Show (P)
                           </th>
                              <th align="left" width="5%">
                                 Show (T)
                           </th>
                              <th align="left" width="5%">
                                 Show (S)
                           </th>
                            <th  align="center" width="10%">
                               Msg. Len
                           </th>
                            <th  align="center" width="10%">
                               Edit
                           </th>
                             <th  align="center" width="10%">
                               Delete
                           </th> 
                            
                       </tr>
                    </headertemplate>--%>
    <div>
            <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>S.No. </th>
                        <th>Message Title   </th>


                        <th>Show (P)</th>
                        <th>Show (T)</th>
                        <th>Show (S)</th>
                          <th>
                               Message Lenth
                           </th>
                            <th>
                               Edit
                           </th>
                             <th>
                               Delete
                           </th> 
                    </tr>
                </thead>

                <tbody>
                     <asp:Repeater ID="Repeater1" runat="server">
                  <ItemTemplate>
                      <tr>
                          <td align="left">
                              <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>'
                                  Visible="true"> </asp:Label>
                          </td>
                          <td align="left">
                              <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MessageTitle")%>'
                                  Visible="true"> </asp:Label>
                          </td>
                          <td align="left">
                              <asp:CheckBox ID="CheckBox2" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "Parents")%>' />
                          </td>
                          <td align="left">
                              <asp:CheckBox ID="CheckBox3" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "ForTeachers")%>' />
                          </td>
                          <td align="left">
                              <asp:CheckBox ID="CheckBox4" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "forStudents")%>' />
                          </td>
                           <td align="left">
                              <asp:Label ID="Label2" runat="server" Text='<%# GetLength(DataBinder.Eval(Container.DataItem, "Message"))%>'
                                  Visible="true"> </asp:Label>
                          </td>
                          <td align="center">
                              <a href="Add-Message.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "MID")%>"> <img width="17px" height="17px" src='../../Images/Edite.png' /></a>
                          </td>
                          <td align="center">
                              <a href="Add-Message.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "MID")%>"
                                  onclick="return confirm('Are you sure you want to delete this record?')"><img width="17px" height="17px" src='../../Images/deletes.png' /></a>
                          </td>
                      </tr>
                  </ItemTemplate>
              </asp:Repeater>
                    </tbody>
          </table>
         
        </div> 
    </div>
</asp:Content>

