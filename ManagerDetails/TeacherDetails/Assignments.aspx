<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Assignments.aspx.vb" Inherits="TeacherDetails_Assignments" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Assignment
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <div>

        <div>
            <div style="width: 96%; float: left; padding: 2%; background-color: #E9F3E2; border: 1px solid #C4E2AF; margin-TOP: 10PX;">

                <table width="100%" cellpadding="3" border="0" cellspacing="0">
                    <tr style="display: none; height: 50px;">
                        <th style="text-align: right; color: #4A800D;">Select Teacher
                        </th>
                        <td>
                            <asp:DropDownList ID="LstTeacher" runat="server" Width="250px" CssClass="form-control"
                                >
                            </asp:DropDownList>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th align="right">Select Class
                        </th>
                        <td>
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" CssClass="form-control"
                                
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th align="right">Select Subject
                        </th>
                        <td>
                            <asp:DropDownList ID="LstSubject" runat="server" Width="250px" CssClass="form-control"
                                >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th align="right">Date
                        </th>
                        <td>
                            <asp:TextBox ID="TxtDate" runat="server" Width="250px" CssClass="form-control" onfocus="this.className='textboxfocus'"
                                onblur="this.className='form-control'"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th align="right">Title
                        </th>
                        <td>
                            <asp:TextBox ID="TxtTitle" runat="server" Width="250px" CssClass="form-control"
                                ></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th align="right">Show Alert
                        </th>
                        <td>
                            <asp:CheckBox ID="CHKShowAlert" runat="server" Text="" />
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th align="right">File Upload
                        </th>
                        <td>
                            <asp:FileUpload ID="FUForDownload" runat="server" Width="214px" CssClass="form-control"
                                 />
                            <asp:Label ID="LBLFileName" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 50px;">
                        <th colspan="2" style="text-align: center"></th>
                    </tr>
                    <tr style="background-color: Silver;">
                        <th colspan="2" style="text-align: center">

                            <b style="font-size: 14PX; color: #000;">ENTER ASSIGNMENT HERE</b>
                        </th>
                    </tr>
                    <tr>
                        <td style="text-align: center; padding: 0PX;" class="style1" colspan="2">
                            <cc1:Editor ID="txtThought" runat="server" Width="100%" Height="300px" />
                            <%-- <asp:TextBox ID="txtThought" runat="server" Width="367px" Height="124px" 
                                TextMode="MultiLine"></asp:TextBox>--%>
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
        <div class="ChildPageContainerHeadingAdmin">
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
        <div class="ChildPageContainerDetailsAdmin">

            <table cellpadding="5" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0; border-collapse: collapse; padding-bottom: 5px;">
                <headertemplate>
                       <tr bgcolor="Gainsboro">
                           <th align="left" width="10%">
                                  Date</th>
                             <th align="left" width="10%">
                                 Class 
                           </th>
                                <th align="left" width="10%">
                                 Subject 
                           </th>  
                           <th align="left" width="10%">
                                 Assignment By 
                           </th>                        
                              <th align="left" width="10%">
                                 Assignment Title
                           </th>
                            <th align="left" width="10%">
                                 Attachment
                           </th>
                            <th  align="center" width="10%">
                               Edit
                           </th>
                             <th  align="center" width="10%">
                               Delete
                           </th> 
                            
                       </tr>
                    </headertemplate>
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <tr bgcolor="#FFFFFF" onmouseover="this.bgColor='#DAF1C0';" onmouseout="this.bgColor='#FFFFFF';">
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
                                <a href="/DownLoadData/<%#DataBinder.Eval(Container.DataItem, "AssignmentFile")%>" target="_blank">Show File</a>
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
            </table>

        </div>
    </div>
</asp:Content>

