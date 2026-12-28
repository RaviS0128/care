<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="All-Notice.aspx.vb" Inherits="Notice1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Notice
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
<link href="/js/news.css" rel="stylesheet" type="text/css" />
<div class="osr-page">
<div class="d-card pd-news">
  <asp:Label ID="lblnoticedays" runat="server" Text=""></asp:Label>
</div>
</div>
</asp:Content>
