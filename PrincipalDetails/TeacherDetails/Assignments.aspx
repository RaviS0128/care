<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Assignments.aspx.vb" Inherits="TeacherDetails_Assignments" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Assignment
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div>

        <div>
            <div>

                <table width="100%" cellpadding="3" border="0" cellspacing="0">
                    <tr style="display: none; height: 50px;">
                        <td style="text-align: right; color: #4A800D;">Select Teacher:&nbsp;
                        </td>
                        <td>
                            <asp:DropDownList ID="LstTeacher" runat="server" Width="250px" CssClass="form-control">
                            </asp:DropDownList>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td align="right">Select Class:&nbsp;
                        </td>
                        <td>
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" CssClass="form-control"
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td align="right">Select Subject:&nbsp;
                        </td>
                        <td>
                            <asp:DropDownList ID="LstSubject" runat="server" Width="250px" CssClass="form-control">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td align="right">Date:&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TxtDate" runat="server" Width="250px" CssClass="form-control" onfocus="this.className='textboxfocus'"
                                onblur="this.className='form-control'"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td align="right">Title:&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TxtTitle" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td align="right">Show Alert:&nbsp;
                        </td>
                        <td>
                            <asp:CheckBox ID="CHKShowAlert" runat="server" Text="" />
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <td align="right">File Upload
                        </td>
                        <td>
                            <asp:FileUpload ID="FUForDownload" runat="server" Width="214px" CssClass="form-control" />
                            <asp:Label ID="LBLFileName" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th colspan="2" style="text-align: center"></th>
                    </tr>
                    <tr style="background-color: Silver;">
                        <td colspan="2" style="text-align: left">Enter Assignment
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center; padding: 0PX;" class="style1" colspan="2">
                            <cc1:Editor ID="txtThought" runat="server" Width="100%" Height="300px" />

                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" Text="." ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary"/>
                            </center>
                        </td>
                    </tr>
                    <tr>
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table width="100%" cellspacing="0" cellpadding="0" border="0">
                <tr>
                    <td style="width: 40%;">

                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>Date </th>
                        <th>Class</th>
                        <th>Subject</th>
                        <th>Assignment By </th>
                        <th>Assignment Title
                        </th>
                        <th>Attachment </th>
                        <th>Edite</th>
                        <th>Delete</th>
                    </tr>
                </thead>

                <tbody>

                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%# GetFormatDate(DataBinder.Eval(Container.DataItem, "Date"))%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Title")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <a href="/DownLoadData/<%#DataBinder.Eval(Container.DataItem, "AssignmentFile")%>" target="_blank">View File</a>
                                </td>
                                <td align="center">
                                    <a href="Assignments.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "assignId")%>&Page=<%#PageNo %>">
                                        <img width="17px" height="17px" src='../../Images/Edite.png' /></a>
                                </td>
                                <td align="center">
                                    <a href="Assignments.aspx?Dlete=<%# DataBinder.Eval(Container.DataItem, "assignId")%>&Page=<%#PageNo %>"
                                        onclick="return confirm('Are you sure you want to delete this record?')">
                                        <img width="17px" height="17px" src='../../Images/deletes.png' /></a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

        </div>
    </div>
</asp:Content>

