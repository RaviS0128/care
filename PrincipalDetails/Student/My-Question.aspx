<%@ Page Title="" Language="VB" MasterPageFile="~/Student/MasterPage.master" AutoEventWireup="false" CodeFile="My-Question.aspx.vb" Inherits="Student_My_Question" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     My Question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
      
        <div style="float: left; margin-left: 0px; margin-top: 10px; padding-bottom: 20px;
            width: 100%;border: 1px solid #D8D8D8;">
            <div style="background-image:none; border:0px;">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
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
                            <div style="border-style: solid; border-color: #CCCCCC; border-width: 1px 1px 1px 1px;
                                float: left; width: 95%; margin-left: auto; margin-right: auto; margin-top: 10px;
                                padding: 10px;">
                                <div style="float: left; width: 100%; border: solid 0px green;">
                                    <div style="float: left; width: 92px; height: 120px; background-image: url('/images/images/says_foto_bg.gif');
                                        margin-right: 7px;">
                                        <div style='float: left; width: 75px; margin-left: 7px; *margin-left: 3px; margin-top: 10px;
                                            height: auto; border: dotted 0px gray;'>
                                            <asp:Label ID="LBLImageSender" runat="server" Text=""></asp:Label>
                                        </div>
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
                                        <hr style="color: Gray; border: dotted 1px;" />
                                        <asp:Repeater ID="Repeater2" runat="server" OnItemCommand="Repeater2_ItemCommand">
                                            <ItemTemplate>
                                                <div style="float: left; width: 100%; border: dotted 0px Gray; margin-top: 5px;">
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
                                <%--  <ajaxToolkit:Accordion ID='Accordion1' runat='server' Width='100%'  SelectedIndex="-1"  RequireOpenedPane="false"  >
                                    <Panes>
                                        <ajaxToolkit:AccordionPane runat="server"  >
                                            <Header>
                                               Add an Answer
                                            </Header>
                                            <Content>--%>
                                             <b>  Add your answer</b>
                                <div style="border-style: solid; border-width: 0px 0px 0px 0px; border-color: gray;
                                    float: left; width: 95%; height: 90px; margin-top: 10px;">
                                 
                                    <asp:TextBox ID="TxtComment" runat="server" Width="95%" TextMode="MultiLine" Height="50"></asp:TextBox><br />
                                    <asp:Button ID="Button1" runat="server" Text="Save Answer" CommandName="SaveComment"
                                        UseSubmitBehavior="false" />
                                    <%--   <asp:LinkButton ID="LBSaveComment" runat="server" CommandName="SaveComment" ForeColor="Black" 
                                                        Text="Save Answer"></asp:LinkButton>--%>
                                </div>
                                <%--</Content>
                                        </ajaxToolkit:AccordionPane>
                                        </Panes>
                                        </ajaxToolkit:Accordion>--%>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
</asp:Content>

