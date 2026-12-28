<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Circulars.aspx.vb" Inherits="TeacherDetails_Circulars" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Circular
      <style type="text/css">
        .style2
        {
            width: 134px;
        }
    </style>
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
<div class="osr-page">
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>Sl.No.</th><th>Date</th><th>Read Circular</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                      <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlTitle" runat="server" 
                                        Visible="true"> </asp:Label>
                                          <asp:Label ID="LblID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CircularId")%>'
                                        Visible="false" > </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="LblDate" runat="server" 
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                   <asp:LinkButton ID="lbChangePassword" runat="server" CommandName="ChangePassword"
                                            Text='<%#DataBinder.Eval(Container.DataItem, "Title")%>'></asp:LinkButton>
                                             <asp:Label ID="LBLMsg" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Message")%>'
                                        Visible="false"> </asp:Label>
                                        <asp:Label ID="LBLDload" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DownloadFile")%>'
                                        Visible="false"> </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
  </tbody>
</table>
</div>
</div>
<asp:Label ID="Dummy4" runat="server"></asp:Label>
    <ajaxToolkit:ModalPopupExtender ID="MPPhotosUpload" runat="server" TargetControlID="Dummy4"
        PopupControlID="pnlPhotosUpload" BackgroundCssClass="modalBackground" CancelControlID="btnCancel">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel ID="pnlPhotosUpload" runat="server" Style="display: none" Width="600"
        Height="400" BackColor="White" BorderColor="#2DD4A7" BorderWidth="6" BorderStyle="Solid">
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
             <div style="float: right; text-align: right;">
              <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="~/StudentImages/close.png"   ToolTip="Close" />
               </div>
          
               <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/StudentImages/Printer_Icon.png" OnClientClick="javascript:CallPrint('areaToPrint');"  ToolTip="Print" />
               <asp:Label ID="LblDownload" runat="server" Text=""></asp:Label>
              <center><b>Circular</b>  </center>
              
              <div id="areaToPrint" class="osr-paper" style="height:340px; float:left; width:590px; overflow:scroll; padding:5PX;">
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
