<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="See-All-Question.aspx.vb" Inherits="Student_See_All_Question" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
   See All Question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    
      
        <br /><br />
        <div style="float: left; margin-left: 0px; margin-top: 1px; padding-bottom: 20px;
            width:100%; border: 1px solid #D8D8D8;">
            <div class="ChildPageContainerHeadingAdmin" style="background-image:none; border:0px;">
                <table width="100%" cellpadding="0" cellspacing="0" border="0"  >
                    <tr>
                        <td style="width: 40%;">
                            <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                            &nbsp;
                        </td>
                        <td style="width: 60%; text-align: right;">
                            <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 40%;">
                            <asp:Label ID="LBLMessage" runat="server" Text=""></asp:Label>
                        </td>
                        <td style="width: 60%; text-align: right;">
                        </td>
                    </tr>
                </table>
            </div>
            <div>
                <div style="width: 98%; float: left; padding: 10px; border: dotted 0px black;">
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <div style="border-style: solid; border-color: #DADADA; border-width:1px;
                                float: left; width: 97.5%; margin-top: 20px; padding: 1%; background-color:#F0F0F0;">
                                <div style="float: left; width: 100%; border: solid 0px green;">
                                    <div style="float: left; width: 147px; height: 103px; background: url('../../images/bubble.png') no-repeat;
                                       margin-right: 7px; padding:11px 0px 0px 0px;">
                                        
                                            <asp:Label ID="LBLImageSender" runat="server" Text=""></asp:Label>
                                        
                                    </div>
                                    On
                                    <asp:Label ID="LBLDate" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "QDate")%>'> </asp:Label>
                                    <br />
                                    <asp:Label ID="LBLQid" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "Qid")%>'> </asp:Label>
                                    <asp:Label ID="LBLName" runat="server" Visible="true"> </asp:Label>
                                    asks ...
                                    <br />
                                    <asp:Label ID="LBLBody" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "Question")%>'> </asp:Label>
                                    <div style="float: left; width: 100%; border: solid 0px green;">
                                        <b>Answers</b>
                                        <hr size="1" style="color: #D7D7D7;" />
                                        <asp:Repeater ID="Repeater2" runat="server" OnItemCommand="Repeater2_ItemCommand">
                                            <ItemTemplate>
                                                <div style="float: left; width: 99%; background-color:#fff; border: solid 1px #E7E7E7; padding:1% .5% 1% .5%; margin-top: 5px;">
                                                    <%--<div style="float: left; width: 92px; height: 120px; background-image: url('/images/images/says_foto_bg.gif');
                                                        margin-right: 7px;">--%>
                                                    <div style='float: left; width: 50px; margin-left: 7px; *margin-left: 3px; margin-right: 7px;
                                                        *margin-right: 3px; height: auto; border: dotted 0px gray;'>
                                                        <asp:Label ID="LBLImageAnswerer" runat="server" Text=""></asp:Label>
                                                    </div>
                                                    <%-- </div>--%>
                                                    On
                                                    <asp:Label ID="LBLAnswerDate" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "AnsDate")%>'> </asp:Label>
                                                    <asp:Label ID="LBLAnsID" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "AnsId")%>'> </asp:Label>
                                                    <asp:Label ID="LBLAnsweruserID" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "Userid")%>'> </asp:Label>
                                                    <asp:Label ID="LBLQid2" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "Qid")%>'> </asp:Label>
                                                    <br />
                                                    <asp:Label ID="LBLAnswererUserName" runat="server" Visible="true"> </asp:Label>
                                                    Answerd
                                                    <br />
                                                   <%-- <asp:LinkButton ID="LBLDelAns" runat="server" CommandName="LBLDelAns" ForeColor="Red"
                                                        Text="Delete Answer" OnClientClick="return confirm('Are you sure you want to delete this record?')"></asp:LinkButton>
                                                    <br />--%>
                                                    <asp:Label ID="LBLAnswerBody" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "Ans")%>'> </asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                               
                                             
                                             
                                <div style="border-style: solid; border-width: 1px; border-color: #D7D7D7;
                                    float: left; width: 98%; background-color:#E2E2E2; padding:1% 1% 1% 1%;  margin-top: 10px;">
                                 <b>  Add your answer</b><br />
                                    <asp:TextBox ID="TxtComment" runat="server" Width="99%" TextMode="MultiLine" Height="50"></asp:TextBox><br />
                                  <center>  <asp:Button ID="Button1" runat="server" Text="Save Answer" CommandName="SaveComment"
                                        UseSubmitBehavior="false"  /></center>
                                    <%--   <asp:LinkButton ID="LBSaveComment" runat="server" CommandName="SaveComment" ForeColor="Black" 
                                                        Text="Save Answer"></asp:LinkButton>--%>
                                </div>
                               
                                
                            </div>
                           <center> <img src="../../images/divider_line.jpg" /></center>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    
</asp:Content>

