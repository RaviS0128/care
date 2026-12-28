<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Class-Test.aspx.vb" Inherits="ParentDetails_Class_Test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Class Test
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
                         </td>
                    <td style="width: 60%; text-align:right ;">
                       <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div >
          <div style="width: 98%; float: left; padding: 1%; border: solid 1px #E8E7E7;">
               <table class="table">
  <thead class="thead-inverse">
    <tr>
      <th>Test Name </th>
      <th>Subject </th>
      <th>  Teacher Name </th>
       <th>Date</th>
        <th>
            Max. Marks
        </th>
        <th> Min. Marks</th>
        <th >
                                 Marks Obt.
                           </th>
                        <th>
                                Percentage
                           </th>
    </tr>
  </thead>
  <tbody>
              
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ExamName")%>'  Visible="true"> </asp:Label>
                                         
                                </td>
                            
                              <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'  Visible="true"> </asp:Label>
                                         
                                </td>
                                <td align="left">
                                    <asp:Label ID="LBLTeacher" runat="server"   Visible="true"> </asp:Label>
                                         
                                </td>
                                 <td align="left">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ExamDate")%>'  Visible="true"> </asp:Label>
                                         
                                </td>
                                 <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "MaxMarks")%>'  Visible="true"> </asp:Label>
                                         
                                </td>
                                 <td align="left">
                                    <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "PassMarks")%>'  Visible="true"> </asp:Label>
                                         
                                </td>
                                 <td align="left">
                                 <b>
                                    <asp:Label ID="lblMarks" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Mark")%>'  Visible="true"> </asp:Label>
                                    </b>     
                                </td>
                                 <td align="left">
                                 <b>
                                    <asp:Label ID="LBLPer" runat="server"   Visible="true"> </asp:Label>
                                    </b>     
                                </td>
                                
                              
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
               </tbody>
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
                Height="400" BackColor="White" BorderColor="#F3DB56" BorderWidth="1" BorderStyle="Solid">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <div style="float: right; text-align: right;">
                            <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="~/Images/Icons/close.png"
                                ToolTip="Close" />
                        </div>
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/close.png"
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

