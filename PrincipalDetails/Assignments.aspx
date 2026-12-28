<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Assignments.aspx.vb" Inherits="PrincipalDetails_Assignments" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
       Assignment
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
      <div>
       
        <div>
           <div style="width: 96%;  float:left; padding:2%; background-color:#E9F3E2; border: 1px solid #C4E2AF; margin-TOP:10PX;">
            
                <table width="100%" cellpadding="3" border="0" cellspacing="0">
                    <tr style="display: none; height :60px;">
                        <td style="text-align: right; color:#4A800D;" >
                            Select Teacher:
                        </td>
                        <td>
                            <asp:DropDownList ID="LstTeacher" runat="server" Width="250px" AutoPostBack="true"  CssClass="form-control"   >
                            </asp:DropDownList>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style=" height :60px;">
                        <td align="right">
                            Select Class:
                        </td>
                        <td>
                            <asp:DropDownList ID="LstClass" runat="server" Width="250px" AutoPostBack="true"  CssClass="form-control"   >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style=" height :60px;">
                        <td align="right">
                            Select Subject:</td>
                        <td>
                            <asp:DropDownList ID="LstSubject" runat="server" Width="250px"  CssClass="form-control"   
                                >
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style=" height :60px;">
                         <td align="right">
                            Date:</td>
                        <td>
                            <asp:TextBox ID="TxtDate" runat="server" Width="250px"  CssClass="form-control"    ></asp:TextBox>
                               <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDate"
                                FirstDayOfWeek="Monday"  Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>                         </td>
                    </tr>
                    <tr style=" height :60px;">
                        <td align="right">
                            Title:</td>
                        <td>
                            <asp:TextBox ID="TxtTitle" runat="server" Width="250px"  CssClass="form-control"   ></asp:TextBox>
                                                        </td>
                    </tr>
                    <tr style=" height :60px;">
                         <td align="right">
                            Show Alert:</td>
                        <td>
                            <asp:CheckBox ID="CHKShowAlert" runat="server" Text="" /></td>
                    </tr>
                    <tr style=" height :60px;">
                         <td align="right">
                            File Upload:</td>
                        <td>
                            <asp:FileUpload ID="FUForDownload" runat="server" Width="214px" />
                            <asp:Label ID="LBLFileName" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                  <tr style="background-color:Silver;">
                        <th colspan="2" style="text-align: center">
                        
                            <b style="font-size:14PX; color:#000;"> Enter Assignment </b>
                        </th>
                    </tr>
                    <tr>
                        <td style="text-align: center;"   colspan="2">
                        <cc1:Editor ID="txtThought" runat="server"   Width="100%" Height="300px"/>
                        
                           <%-- <asp:TextBox ID="txtThought" runat="server" Width="367px" Height="124px" 
                                TextMode="MultiLine"></asp:TextBox>--%>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td colspan="2">
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Save" CssClass="btn btn-primary" />
                            </center>
                        </td>
                    </tr>
                    <tr>
                      
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                 
                    
                      <td style="width: 40%;">
                        Total Assignment
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align:right ;">
                       <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div>
               <table class="table">
  <thead class="thead-inverse">
    <tr>
      <th>S.No. </th>
      <th>Date </th>
      <th> Subject</th>
       <th> Assignment By </th>
         <th> Assignment Title</th>
         <th> Attachment</th>
         <th> Edit</th>
        <th> Delete</th>
    </tr>
  </thead>
  <tbody>
            
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                 <td >
                                    <asp:Label ID="Label5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "assignId")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Date")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "SubjectName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Title")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                  <td >
                                    <a href="/DownLoadData/<%#DataBinder.Eval(Container.DataItem, "AssignmentFile")%>" target="_blank" > Show File</a>
                                       
                                </td>
                                <td >
                                    <a href="Assignments.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "assignId")%>&Page=<%#PageNo %>"> <img width="17px" height="17px" src='../../Images/Edite.png' /></a>
                                </td>
                                <td >
                                    <a href="Assignments.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "assignId")%>&Page=<%#PageNo %>"
                                        onclick="return confirm('Are you sure you want to delete this record?')"><img width="17px" height="17px" src='../../Images/deletes.png' /></a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
              </tbody>
</table>
           
        </div>
    </div>
</asp:Content>

