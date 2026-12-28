<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Admin_LoginDetails_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Create Login
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-hub">
  <a href="Create_Login_For_All_Student.aspx"><i>🎓</i><b>All Students</b><small>Create student and parent logins for everyone</small></a>
  <a href="Create_Login_For_All_Teachers.aspx"><i>👩‍🏫</i><b>All Teachers</b><small>Create logins for every teacher</small></a>
  <a href="Create_Logins_For_Class_wize.aspx"><i>🏫</i><b>Class Wise</b><small>Create logins for selected students of a class</small></a>
  <a href="Create_Users.aspx"><i>➕</i><b>Create Users</b><small>Add a single user and assign roles</small></a>
  <a href="Delete_Users.aspx"><i>🗑️</i><b>Delete Users</b><small>Remove a user by user id</small></a>
</div>
</div>
</asp:Content>
