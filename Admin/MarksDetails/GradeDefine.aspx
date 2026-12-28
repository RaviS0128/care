<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="GradeDefine.aspx.vb" Inherits="Admin_MarksDetails_GradeDefine" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Grade Define
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
    <div>
      
        <div>
            <div>
                <table width="300px" style="margin-left: auto; margin-right: auto;" cellpadding="4" cellspacing="0">
                 <tr style ="height :60px;">
                        <td align="right" >
                            Lower Limit : </td>
                        <td>
                             <asp:TextBox ID="TXTGradeLL" runat="server" CssClass="form-control"  
                               ></asp:TextBox>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td align="right" >
                            Upper Limit : </td>
                        <td>
                        <asp:TextBox ID="TXTGradeUL" runat="server" CssClass="form-control" ></asp:TextBox>
                           
                            </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td align="right" >
                            Grade Name : </td>
                        <td>
                            <asp:TextBox ID="TXTGradeName" runat="server" CssClass="form-control"  
                                ></asp:TextBox>
                            </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td colspan="2">
                            <center>
                               <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                            </center>
                        </td>
                    </tr>
                    <tr style ="height :60px;">
                        <td colspan="2">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TXTGradeUL"
                                Display="None" ErrorMessage="Enter Upper Limit" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TXTGradeLL"
                                Display="None" ErrorMessage="Enter Lower Limit" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TXTGradeName"
                                Display="None" ErrorMessage="Enter Grade Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table cellpadding="0" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                border-collapse: collapse;" >
                <tr style ="height :60px;">
                    <td style="width: 40%;">
                       
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align:right ;">
                       <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
              
            </table>
        </div>
        <div>
        
<%--                <table cellpadding="3" cellspacing="0" width="100%" border="1" style="border: 1px solid #C0C0C0;
                    border-collapse: collapse;">
                    <headertemplate>
                       <tr style ="height :60px;">
                           <th align="left" width="5%">
                               Slno
                           </th>
                             <th align="left" width="15%">
                               Lower Limit
                           </th>
                             <th align="left" width="15%">
                               Upper Limit
                           </th>
                             <th align="left" width="30%">
                               Grade Name
                           </th>
                           
                            <th  align="center" width="5%">
                               Edit
                           </th>
                             <th  align="center" width="5%">
                               Delete
                           </th> 
                            
                       </tr>
                    </headertemplate>--%>
             <table class="table">
                <thead class="thead-inverse">
                    <tr>
                        <th>S.No. </th>
                        <th>  Lower Limit </th>
                        <th>   Upper Limit </th>
                         <th>    Grade Name </th>
                        <th>Edite</th>
                        <th>Delete</th>
                    </tr>
                </thead>

                <tbody>

                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Rowno")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "lowerLimit")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "UpperLimit")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                 <td align="left">
                                    <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "GradeName")%>'
                                        Visible="true"> </asp:Label>
                                </td>
                                <td align="center">
                                    <a href="GradeDefine.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "Gid")%>&Page=<%#PageNo %>"><img width="17px" height="17px" src='../../Images/Edite.png' /></a>
                                </td>
                                <td align="center">
                                    <a href="GradeDefine.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "Gid")%>&Page=<%#PageNo %>" onclick="return confirm('Are you sure you want to delete this record?')">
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

