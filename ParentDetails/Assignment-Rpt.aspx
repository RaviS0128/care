<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Assignment-Rpt.aspx.vb" Inherits="ParentDetails_Assignment_Rpt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Assignment Report of  Child
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
       <div>
        <table width="100%" cellpadding="0" cellpadding="5" border="0">
            <tr>
                <td style="width: 40%;">
                    
                </td>
                <td style="width: 60%; text-align: right;">
                </td>
            </tr>
        </table>
    </div>
    <div>
        <div style="float: left; width: 100%; height: auto;">
            <table width="100%">
               
               <tr style="display:none; height :50px;">
                        <th height="20px" align="right" valign="top" class="style2">
                            Select Class
                        </th>
                        <td>
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"
                                CssClass="form-control" >
                            </asp:DropDownList>
                        </td>
                    </tr>
                <tr style ="height :50px;">
                    <th height="20px" align="right" class="style2">
                        Select Subject:
                    </th>
                    <td>
                        <asp:DropDownList ID="LstSubject" runat="server" Width="250px" AutoPostBack="true">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <th height="20px" align="right" class="style2">
                        Select Assignment:
                    </th>
                    <td>
                        <asp:DropDownList ID="ddlAssignName" runat="server" Width="250px" AutoPostBack="true">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <th height="20px" align="right" class="style2">
                        Date of Assignment:
                    </th>
                    <td>
                        <asp:Label ID="lblAssignDate" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <th height="20px" align="right" class="style2">
                        Submission Date:
                    </th>
                    <td>
                        <asp:Label ID="lblSubDate" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
            <table cellpadding="2" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                border-collapse: collapse;">
                <headertemplate>
                       <tr style ="height :30px;">
                     
                             <th style="display:none;" align="left" width="25%">
                                 Name</th>
                              <th style="display:none;" align="left" width="25%">
                                 Father Name</th>
                                 <th align="Center" width="35%">
                                Submission status</th>
                           <th align="Center" width="10%">
                               Grade</th>
                       </tr>
                    </headertemplate>
                <asp:Repeater ID="Repeater2" runat="server">
                    <ItemTemplate>
                        <tr bgcolor="#FFFFFF" onmouseover="this.bgColor='#FFFF99';" onmouseout="this.bgColor='#FFFFFF';">
                           
                            <td style="display:none;" align="left">
                                <asp:Label ID="lblStID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StId")%>'
                                    Visible="false"> </asp:Label>
                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StName")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td style="display:none;"align="Left">
                                <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FatherName")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="Center">
                                <asp:RadioButton ID="rdbSub" runat="server" Text="Submit" GroupName="Status" Enabled="false" />
                                <asp:RadioButton ID="rdbNotSub" runat="server" Text="Not Submit" GroupName="Status"
                                    Enabled="false" />
                                <asp:RadioButton ID="rdbLate" runat="server" Text="Late" GroupName="Status" Enabled="false" />
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddlGrade" runat="server" Enabled="false">
                                    <asp:ListItem Value="0">Grade</asp:ListItem>
                                    <asp:ListItem Value="1">A</asp:ListItem>
                                    <asp:ListItem Value="2">B </asp:ListItem>
                                    <asp:ListItem Value="3">C</asp:ListItem>
                                    <asp:ListItem Value="4">D </asp:ListItem>
                                    <asp:ListItem Value="5">E</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
        </div>
    </div>
</asp:Content>

