<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="New_Request.aspx.vb" Inherits="Admin_StudentDetails_New_Request" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
      New request 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th> Ticket No </th>
                        <th> Student Name  </th>
                        <th> Father Name</th>
                        <th>Accepted</th>
                        <th>Show</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tktNo")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                 <td align="left">
                                     <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "accepted")%>' />  
                                </td>
                                <td align="center">
                                    <a href="Show_Modification_Requests.aspx?Tkt=<%# DataBinder.Eval(Container.DataItem, "tktNo")%>&Id=<%# DataBinder.Eval(Container.DataItem, "stid")%>">
                                        Show</a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                      </tbody>
                </table>
</div>
</div>
</asp:Content>
