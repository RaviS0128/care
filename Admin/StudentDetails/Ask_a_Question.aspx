<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Ask_a_Question.aspx.vb" Inherits="Admin_StudentDetails_Ask_a_Question" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Ask a question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Write a question</h3>
  <div class="osr-form">
    <div class="osr-f full">
      <label>Question</label>
      <div class="osr-editor"><cc1:Editor ID="txtThought" runat="server" Height="200px" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Submit" CssClass="btn btn-primary" />
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
</div>
</div>
</asp:Content>
