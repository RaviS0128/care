<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Admin_SchoolDetails_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    School
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-hub">
  <a href="Acadmic_Year.aspx"><i>📅</i><b>Academic Year</b><small>Create and activate academic years</small></a>
  <a href="Add-Classes.aspx"><i>🏫</i><b>Classes</b><small>Add classes and sections</small></a>
  <a href="Main-Subject.aspx"><i>📘</i><b>Main Subject</b><small>Add main subjects</small></a>
  <a href="Add-Subjects.aspx"><i>📗</i><b>Subjects</b><small>Add subjects under a main subject</small></a>
  <a href="Add-Teachers.aspx"><i>👩‍🏫</i><b>Teachers</b><small>Add and edit teachers</small></a>
  <a href="Add-Operation-Man-Details.aspx"><i>💻</i><b>IT Executive</b><small>Add operation staff details</small></a>
  <a href="Transfer-Acadmic-Session.aspx"><i>⏩</i><b>Transfer Academic Year</b><small>Promote students to a new year</small></a>
  <a href="Add-Class-Teachers.aspx"><i>🧑‍🏫</i><b>Class Teachers</b><small>Assign a teacher to each class</small></a>
  <a href="Transfer-Class.aspx"><i>🔀</i><b>Transfer Class</b><small>Move students between classes</small></a>
  <a href="Subject_CLass_Relation.aspx"><i>🔗</i><b>Subject-Class Relation</b><small>Assign subjects to a class</small></a>
  <a href="Teacher_Class_Subject.aspx"><i>🧩</i><b>Teacher-Class-Subject</b><small>Relate teacher, subject and class</small></a>
</div>
</div>
</asp:Content>
