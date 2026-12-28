<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Mark-List.aspx.vb" Inherits="Admin_MarksDetails_Mark_List" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Mark List
    <script language="javascript">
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    <%--  <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div>
       
        <div>
               <div>
                 <table width="400px" style="margin-left: auto; margin-right: auto;" cellpadding="4" cellspacing="0">
                 <tr style ="height :50px;">
                        <td style="text-align: right; width: 40%;">
                            Select Class&nbsp; :</td>
                        <td style="text-align: left; width: 60%;">
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" 
                                CssClass="form-control" >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            &nbsp;
                        </td>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" Width="100px" CssClass="btn btn-primary"/>
                        </td>
                    </tr>
                </table>
                
                  <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Icons/printButton.png"
                            OnClientClick="javascript:CallPrint('areaToPrint');" ToolTip="Print" />
            </div>
        </div>
        <div>
            <div id="areaToPrint" style="width: 700px;  margin:0px auto; ">
                <div style="width: 310px;  border: solid 1px black; float:left;">
                    <table cellpadding="2" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;font-size: 12px; font-family: Arial;
                        border-collapse: collapse;">
                          <tr>
                            <td colspan="2" style="text-align: center">
                            
                             <b> <asp:Label ID="LBLSchoolName" runat="server" Text="School"></asp:Label></b>
                            </td>
                        </tr>
                          <tr>
                           <td colspan="2" style="text-align: center">
                             <b >   Mark List </b>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Class :
                            <asp:Label ID="LBLClass" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Subject :
                            </td>
                        </tr>
                         <tr>
                            <td>
                                Test / Exam:                              </td>
                            <td>
                                Date :
                            </td>
                        </tr>
                         <tr>
                            <td>
                                Pass Marks:                             </td>
                            <td>
                                Max Mark :
                            </td>
                        </tr>
                    </table>
                    <table cellpadding="2" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;font-size: 12px; font-family: Arial;
                        border-collapse: collapse;">
                        <headertemplate>
                       <tr>
                       
                       <th align="left" width="10%">
                                 RollNo </th>
                     
                       
                             <th align="left"  >
                                 Name</th>
                     
                              
                                 
                           <th align="left" width="25%"> 
                               Marks
                           </th>
                       </tr>
                    </headertemplate>
                        <asp:Repeater ID="Repeater2" runat="server">
                            <ItemTemplate>
                                <tr >
                                    <td align="left">
                                        <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                            Visible="true"> </asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                            Visible="true"> </asp:Label>
                                    </td>
                                    <td align="left">
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                    <br />
                  <b>  Teacher Sign :</b>
                </div>
                <div style="width: 310px; border: solid 1px black; float:right;">
                    <table cellpadding="2" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;font-size: 12px; font-family: Arial;
                        border-collapse: collapse;">
                          <tr>
                            <td colspan="2" style="text-align: center">
                            
                             <b> <asp:Label ID="LBLSchool2" runat="server" Text="School"></asp:Label></b>
                            </td>
                        </tr>
                          <tr>
                           <td colspan="2" style="text-align: center">
                             <b >   Mark List </b>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Class :<asp:Label ID="lblclass2" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Subject :
                            </td>
                        </tr>
                         <tr>
                            <td>
                                Test / Exam:                              </td>
                            <td>
                                Date :
                            </td>
                        </tr>
                         <tr>
                            <td>
                                Pass Marks:                             </td>
                            <td>
                                Max Mark :
                            </td>
                        </tr>
                    </table>
                    <table cellpadding="2" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                        border-collapse: collapse;font-size: 12px; font-family: Arial;">
                        <headertemplate>
                       <tr>
                       
                       <th align="left" width="10%">
                                 RollNo </th>
                     
                       
                             <th align="left"  >
                                 Name</th>
                     
                              
                                 
                           <th align="left" width="25%"> 
                               Marks
                           </th>
                       </tr>
                    </headertemplate>
                        <asp:Repeater ID="Repeater1" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td align="left">
                                        <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RollNo")%>'
                                            Visible="true"> </asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                            Visible="true"> </asp:Label>
                                    </td>
                                    <td align="left">
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                    <br />
                  <b>  Teacher Sign :</b>
                </div>
            </div>
        </div>
    </div>
   
</asp:Content>

