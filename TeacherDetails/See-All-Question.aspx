<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="See-All-Question.aspx.vb" Inherits="TeacherDetails_See_All_Question" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    See All Question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div><asp:Label CssClass="osr-msg" ID="LBLMessage" runat="server" Text=""></asp:Label></div>
<asp:Repeater ID="Repeater1" runat="server">
<ItemTemplate>
<div class="osr-card">
  <div class="osr-qa">
    <div class="osr-qa-av"><asp:Label ID="LBLImageSender" runat="server" Text=""></asp:Label></div>
    <div>
      <div class="osr-qmeta">On <asp:Label ID="LBLDate" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "QDate")%>'> </asp:Label><asp:Label ID="LBLQid" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "Qid")%>'> </asp:Label> &nbsp; <b><asp:Label ID="LBLName" runat="server" Visible="true"> </asp:Label></b> asks ...</div>
      <div class="osr-qbody"><asp:Label ID="LBLBody" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "Question")%>'> </asp:Label></div>
      <h3 class="osr-h" style="margin:0 0 4px;font-size:13px">Answers</h3>
      <asp:Repeater ID="Repeater2" runat="server" OnItemCommand="Repeater2_ItemCommand">
<ItemTemplate>
<div class="osr-ans"><div class="osr-qa">
  <div class="osr-qa-av"><asp:Label ID="LBLImageAnswerer" runat="server" Text=""></asp:Label></div>
  <div>
    <div class="osr-qmeta">On <asp:Label ID="LBLAnswerDate" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "AnsDate")%>'> </asp:Label><asp:Label ID="LBLAnsID" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "AnsId")%>'> </asp:Label><asp:Label ID="LBLAnsweruserID" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "Userid")%>'> </asp:Label><asp:Label ID="LBLQid2" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "Qid")%>'> </asp:Label> &nbsp; <b><asp:Label ID="LBLAnswererUserName" runat="server" Visible="true"> </asp:Label></b> answered</div>
    <div class="osr-qbody" style="margin-bottom:0"><asp:Label ID="LBLAnswerBody" runat="server" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem, "Ans")%>'> </asp:Label></div>
  </div>
</div></div>
</ItemTemplate>
</asp:Repeater>
      <h3 class="osr-h" style="margin:16px 0 6px;font-size:13px">Add your answer</h3>
      <asp:TextBox CssClass="form-control" ID="TxtComment" runat="server" TextMode="MultiLine" Height="50"></asp:TextBox>
      <div class="osr-actions" style="margin-top:10px"><asp:Button CssClass="btn btn-primary" ID="Button1" runat="server" Text="Save Answer" CommandName="SaveComment" UseSubmitBehavior="false" /></div>
    </div>
  </div>
</div>
</ItemTemplate>
</asp:Repeater>
</div>
</asp:Content>
