<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Edite-Profile.aspx.vb" Inherits="ParentDetails_Edite_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Edit Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
 
<div>
            <div style="width: 98%;  padding: 1%; border: solid 1px #E8E8E8; background:#F1F1F1;">
                 <table width="550px" style="margin-left: auto; margin-right: auto;" cellpadding="4" cellspacing="0">
                 <tr>
                        <th  align="right">
                            Name :</th>
                        <td>
                            <asp:TextBox ID="TxtName" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            <asp:Label ID="Lblyrid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Admission No :.
                        </th>
                        <td>
                            <asp:TextBox ID="TxtadmnNo" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            <span id="status"></span>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Gender :
                        </th>
                        <td>
                            &nbsp;
                            <asp:RadioButton ID="RadioButton1" runat="server" Text="Male" GroupName="sex" Checked="true" />
                            <asp:RadioButton ID="RadioButton2" runat="server" Text="Female" GroupName="sex" />
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Blood Group&nbsp; :</th>
                        <td>
                            <asp:DropDownList ID="LstBloodGroup" runat="server" Width="253px"  CssClass="form-control" >
                               <asp:ListItem Text=" " Value=" "></asp:ListItem>
                                <asp:ListItem Text="A+" Value="A+"></asp:ListItem>
                                <asp:ListItem Text="B+" Value="B+"></asp:ListItem>
                                <asp:ListItem Text="AB+" Value="AB+"></asp:ListItem>
                                <asp:ListItem Text="O+" Value="O+"></asp:ListItem>
                                <asp:ListItem Text="A-" Value="A-"></asp:ListItem>
                                <asp:ListItem Text="B-" Value="B-"></asp:ListItem>
                                <asp:ListItem Text="AB-" Value="AB-"></asp:ListItem>
                                <asp:ListItem Text="O-" Value="O-"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                       <tr>
                        <th  align="right">
                            Religion&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtRelegion" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Nationality&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtNationality" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                     <tr>
                       <th  align="right">
                            Transport :</th>
                        <td>
                            <asp:RadioButton ID="rdotrans1" runat="server"  Text="Self" GroupName="trans" Checked="true"/>
                            <asp:RadioButton ID="rdotrans2" runat="server"  Text="School" GroupName="trans"/>
                        </td>
                    </tr>
                    <tr>
                       <th  align="right">
                            Sibling :</th>
                        <td>
                            
                            <asp:RadioButton ID="rdoSibling1" runat="server"  Text="Yes" GroupName="sib" />
                            <asp:RadioButton ID="rdoSibling2" runat="server"  Text="No" GroupName="sib" Checked="true"/>
                            
                            </td>
                    </tr>
                    <tr>
                        <th  align="right">
                                Address&nbsp; :</th>
                        <td>
                                <asp:TextBox ID="TxtAddress" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            </td>
                    </tr>
                   
                    <tr>
                       <th  align="right">
                            Date of Birth&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TXTDATEOFBIRTH" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TXTDATEOFBIRTH"
                                FirstDayOfWeek="Monday" CssClass="MyCalendar"  Format="MM/dd/yyyy">
                            </ajaxToolkit:CalendarExtender>
                           <%--  <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                                ControlToValidate="TXTDATEOFBIRTH" Display="None" ErrorMessage="Invalid Date (Please use calendar to select the date or type in mm/dd/yyyy format.eg 06/17/1976)"
                                ValidationExpression="^\d{1,2}/\d{1,2}/\d{4}$" Height="16px" Width="179px"></asp:RegularExpressionValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                TargetControlID="RegularExpressionValidator1" HighlightCssClass="validatorCalloutHighlight" />
                            --%>
                        </td>
                        <tr>
                            <th  align="right">
                                Date of Admission&nbsp; :</th>
                            <td>
                                <asp:TextBox ID="txtdateofadm" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtdateofadm"
                                    FirstDayOfWeek="Monday" CssClass="MyCalendar"  Format="mm/dd/yyyy">
                                </ajaxToolkit:CalendarExtender>
                                 <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                ControlToValidate="txtdateofadm" Display="None" ErrorMessage="Invalid Date (Please use calendar to select the date or type in mm/dd/yyyy format.eg 06/17/1976)"
                                ValidationExpression="^\d{1,2}/\d{1,2}/\d{4}$" Height="16px" Width="179px"></asp:RegularExpressionValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender6"
                                TargetControlID="RegularExpressionValidator1" HighlightCssClass="validatorCalloutHighlight" />--%>
                            </td>
                        </tr>
                        <tr>
                            <td >
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr>
                          <th  align="right">
                                Father&#39;s Name :
                            </th>
                            <td>
                                <asp:TextBox ID="Txtfathername" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            </td>
                        </tr>
                    </tr>
                    <tr>
                       <th  align="right">
                            Father&#39;s Profession&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtfatherProfession" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Father&#39;s Designation&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtFatherDesignation" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Father&#39;s Date of Birth&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtFaterDob" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="TxtFaterDob"
                                FirstDayOfWeek="Monday" CssClass="MyCalendar"  Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                            
                            
                        </td>
                    </tr>
                    <tr>
                       <th  align="right">
                            Father&#39;s Residential Address :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtFatherRadress" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Father&#39;s Office Address&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtfatherOaddress" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Father&#39;s Email 1&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtFatherEmail1" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                       <th  align="right">
                            Father&#39;s Email 2&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtFatherEmail2" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Father&#39;s Mobile 1&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtFatherPhone" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Father&#39;s Mobile 2&nbsp; :</th>
                        <td>
                            <asp:TextBox ID="TxtFatherMob2" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td >
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                       <th  align="right">
                            Mother&#39;s Name :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherName" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Mother&#39;s Profession :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherProfession" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Mother&#39;s Designation :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtmotherDesignation" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Mother&#39;s Date of Birth :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherdob" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="TxtMotherdob"
                                FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr>
                       <th  align="right">
                            Mother&#39;s Residential Address :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherRadd" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Mother&#39;s Office Address :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherOadd" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Mother&#39;s Email 1 :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherEmail1" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                       <th  align="right">
                            Mother&#39;s Email 2 :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherEmail2" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Mother&#39;s Mobile 1 :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherPhone" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Mother&#39;s Mobile 2 :
                        </th>
                        <td>
                            <asp:TextBox ID="TxtMotherMob2" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td >
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Contact Person
                        </th>
                        <td>
                            <asp:TextBox ID="TxtContactPerson" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Contact Mobile No
                        </th>
                        <td>
                            <asp:TextBox ID="TxtContactMobile" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <th  align="right">
                            Contact Email
                        </th>
                        <td>
                            <asp:TextBox ID="TxtContactEmail" runat="server" Width="253px" CssClass="form-control" ></asp:TextBox>
                        </td>
                    </tr>
                 
                   
                    <tr>
                        <th  align="right">
                            Date Of Parent Marriage Anniversary</td>
                        <th>
                         <asp:TextBox ID="TxtAnniversary" runat="server" Width="253px"  CssClass="form-control" ></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender5" runat="server" TargetControlID="txtAnniversary"
                                FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                            </td>
                    </tr>
                    <tr>
                        <td >
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="LblPhotoshow" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <center>
                                <asp:Button ID="SaveButton" runat="server" Text="Send Request" CssClass="btn btn-primary"/>
                                                             <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false"></asp:Label>
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                   
                           
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TxtName"
                                Display="None" ErrorMessage="Enter Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />

                        </td>
                    </tr>
                </table>
            </div>
        </div>
</asp:Content>

