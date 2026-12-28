<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="Assignments.aspx.vb" Inherits="Student_Assignments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Assignment
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    
      <script language=javascript>
          function CallPrint(strid) {
              var prtContent = document.getElementById(strid);
              var WinPrint = window.open('', '', 'letf=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0');
              WinPrint.document.write(prtContent.innerHTML);
              WinPrint.document.close();
              WinPrint.focus();
              WinPrint.print();
              WinPrint.close();
              prtContent.innerHTML = strOldOne;
          }
</script>
  
  <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
  <div>
        
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                 
                    
                      <td style="width: 40%;">
                      
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align:right ;">
                       <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <div style="width: 98%; float: left; padding: 1%; border: solid 1px #E8E7E7;">
                <table cellpadding="5" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                    border-collapse: collapse;">
                    <headertemplate>
                       <tr bgcolor="Gainsboro">
                           <th align="left" width="10%">
                                  Date</th>
                           
                                <th align="left" width="10%">
                                 Subject 
                           </th>  
                           <th align="left" width="10%">
                                 Assignment By 
                           </th>                        
                              <th align="left" width="10%">
                                 Assignment Title
                           </th>
                           
                      
                            
                       </tr>
                    </headertemplate>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr bgcolor="#FFFFFF" onmouseover="this.bgColor='#DAF1C0';" onmouseout="this.bgColor='#FFFFFF';">
                                <td align="left">
                                    <asp:Label ID="LBlDate" runat="server" 
                                        Visible="true"> </asp:Label>
                                         <asp:Label ID="LBlID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "assignId")%>'
                                        Visible="false"> </asp:Label>
                                </td>
                            
                                <td align="left">
                                    <asp:Label ID="LBLSubjectName" runat="server" 
                                        Visible="true"> </asp:Label>
                                </td>
                                                                <td align="left">
                                    <asp:Label ID="LBLBy" runat="server" 
                                        Visible="true"> </asp:Label>
                                </td>
                                                                 <td align="left">
                                  <%--  <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Title")%>'
                                        Visible="true"> </asp:Label>--%>
                                         <asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword"
                                            ></asp:LinkButton>
                                             <asp:Label ID="LBLMsg" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Assignment")%>'
                                        Visible="false"> </asp:Label>
                                        <asp:Label ID="LBLDload" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "AssignmentFile")%>'
                                        Visible="false"> </asp:Label>
                                </td> 
                                
                              
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
            </div>
        </div>
    </div>
     
            <div style="display: none">
                <asp:Label ID="Dummy4" runat="server"></asp:Label></div>
            <ajaxToolkit:ModalPopupExtender ID="MPPhotosUpload" runat="server" TargetControlID="Dummy4"
                PopupControlID="pnlPhotosUpload" BackgroundCssClass="modalBackground" CancelControlID="btnCancel">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnlPhotosUpload" runat="server" Style="display: none" Width="600"
                Height="400" BackColor="White" BorderColor="#F3DB56" BorderWidth="6" BorderStyle="Solid">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <div style="float: right; text-align: right;">
                            <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="~/StudentImages/close.png"
                                ToolTip="Close" />
                        </div>
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/StudentImages/Printer_Icon.png"
                            OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" />
                        <asp:Label ID="LblDownload" runat="server" Text=""></asp:Label>
                        <center>
                            <b>Assigment</b></center>
                        <div id="areaToPrint" style="height: 340px; float: left; width: 590px; overflow: scroll;
                            padding: 5PX;">
                            <asp:Label ID="LBLMsgshow" runat="server" Text="Label"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>
        </ContentTemplate>
      <Triggers>
          <asp:AsyncPostBackTrigger ControlID="Repeater1" EventName="ItemCommand" />
          <asp:AsyncPostBackTrigger ControlID="Repeater1" EventName="ItemCommand" />
      </Triggers>
  </asp:UpdatePanel>
</asp:Content>

