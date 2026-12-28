<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Ask-A-Question.aspx.vb" Inherits="TeacherDetails_Ask_A_Question" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      Ask a question
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<div class="osr-page">
<div class="osr-info"><b>Note:</b> “Dear Teacher, You can ask questions, which you wish to share with all. Any one can answer it. It will be displayed within a day or two after the approval. Thanks.”</div>
<div class="osr-card">
  <h3 class="osr-h">Write a question</h3>
  <div class="osr-editor"><cc1:Editor ID="txtThought" runat="server" Height="200px" /></div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Submit" CssClass="btn btn-primary"/>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
</div>
</div>
</asp:Content>
