<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Question.aspx.vb" Inherits="ParentDetails_Question" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
      <div style="width: 1000px; margin-left: auto; margin-right: auto;">
        
        <div style="float: left; margin-left: 0px; margin-top: 1px; padding-bottom: 20px;
            width: 99%; ">
            <div>
                <table width="100%" cellpadding="0" cellpadding="0" border="0">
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
            <div >
                <div style="width: 100%; float: left; padding: 10px;">
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <div >
                                <div style="float: left; width: 100%; border: solid 0px green;">
                                    <div style="float: left; width: 92px; height: 180px; background-image: url('/images/images/says_foto_bg.gif');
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
                                                 
                                                    <asp:Label ID="LBLAnswerBody" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "Ans")%>'> </asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                              
                                             <b style ="width :100%; float :left ;">  Add your answer</b>
                                <div style="border-style: solid; border-width: 0px 0px 0px 0px; border-color: gray;
                                    float: left; width: 95%; height: 120px; margin-top: 10px;">
                                 
                                    <asp:TextBox ID="TxtComment" runat="server" Width="95%" CssClass="form-control" TextMode="MultiLine" Height="50"></asp:TextBox><br />
                                    <asp:Button ID="Button1" runat="server" Text="Save Answer" CommandName="SaveComment"
                                        UseSubmitBehavior="false" CssClass="btn btn-primary"/><br />
                                    <br />
                                  
                                </div>
                             
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

