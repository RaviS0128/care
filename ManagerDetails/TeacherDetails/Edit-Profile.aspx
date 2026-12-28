<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Edit-Profile.aspx.vb" Inherits="TeacherDetails_Edit_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Edit Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <div>
            <div>
                <table width="100%" cellpadding="0" cellspacing="5PX">
                   
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Name
                        </td>
                        <td>
                            <asp:TextBox ID="TXTName" runat="server" Width="203px" CssClass="form-control"  onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Address
                        </td>
                        <td>
                            <asp:TextBox ID="TXTAddress" runat="server" Width="203px" CssClass="form-control"  onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Mobile
                        </td>
                        <td>
                            <asp:TextBox ID="TXTMobile" runat="server" Width="203px" CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Dob
                        </td>
                        <td>
                            <asp:TextBox ID="txtdateofadm" runat="server" Width="203px" CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtdateofadm"
                                FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            First Name</td>
                        <td>
                            <asp:TextBox ID="TXTFirstName" runat="server" Width="203px" CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            &nbsp;Middle Name
                        </td>
                        <td>
                            <asp:TextBox ID="TXTMidName" runat="server" Width="203px" CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            &nbsp;
                            Last Name</td>
                        <td>
                           <asp:TextBox ID="TXTLastName" runat="server" Width="203px" CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Gender</td>
                        <td>
                            <asp:RadioButton ID="RdoMale" runat="server" Checked="true" Text="Male" GroupName="G" />
                            <asp:RadioButton ID="RdoFemale" runat="server" Text="Female" GroupName="G" />
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            &nbsp;
                            Marital Status</td>
                        <td>
                            <asp:RadioButton ID="RdoMarried" runat="server" GroupName="M" Text="Married" Checked="true"  />
                             <asp:RadioButton ID="RdoUnmarried" runat="server" GroupName="M" Text="Unmarried" /></td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            &nbsp;
                            Date of Aniversary</td>
                        <td>
                            <asp:TextBox ID="TxtdateOfAniversary" runat="server" Width="203px" CssClass="form-control"  onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                             <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="TxtdateOfAniversary"
                                FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Date of join</td>
                        <td>
                            <asp:TextBox ID="TxtDateOfJoin" runat="server" Width="203px" CssClass="form-control"  onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                             <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtDateOfJoin"
                                FirstDayOfWeek="Monday" CssClass="MyCalendar" Format="dd-MMM-yyyy">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            &nbsp;
                            Mobile2</td>
                        <td>
                           <asp:TextBox ID="TxtMobile2" runat="server" Width="203px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Home Phone&nbsp;
                        </td>
                        <td>
                           <asp:TextBox ID="TxtHomePhone" runat="server" Width="203px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Email 1&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TxtEmail1" runat="server" Width="203px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Email 2&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TxtEmail2" runat="server" Width="203px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Permanent Address&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="TxtPaddress" runat="server" Width="203px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Father/Husband&#39;s Name</td>
                        <td>
                            <asp:TextBox ID="TxtFHName" runat="server" Width="203px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox></td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Father / Husband&#39;s Mobile No&nbsp;
                        </td>
                        <td>
                          <asp:TextBox ID="TxtFHMob" runat="server" Width="203px"  CssClass="form-control" onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox></td>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Emergency Mobile No.</td>
                        <td>
                            <asp:TextBox ID="TxtEmergencyMob" runat="server" Width="203px"  CssClass="form-control"  onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'"></asp:TextBox></td>
                        </td>
                    </tr>
                       <tr style ="height :50px;">
                        <td style="text-align: right;" >
                            Religion</td>
                        <td>
                            
                            <asp:DropDownList ID="LstRelegion" runat="server" Width="203px"  CssClass="form-control"  onfocus="this.className='textboxfocus'"  onblur="this.className='form-control'">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    
                    <tr style ="height :50px;">
                        <td style="text-align: right;" class="style1">
                        </td>
                        <td class="style2">
                            <asp:Label ID="LblPhotoshow" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td colspan="2">
                            <asp:Label ID="LblMsg" runat="server" ForeColor="#009900"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td colspan="2">
                            <center>
                                <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary"/>
                                 <button type="reset" class="btn btn-default">Reset</button>
                                <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false"></asp:Label>
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
 
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TXTName"
                                Display="None" ErrorMessage="Enter Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TXTAddress"
                                Display="None" ErrorMessage="Enter Address" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TXTMobile"
                                Display="None" ErrorMessage="Enter Mobile" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender3"
                                TargetControlID="RequiredFieldValidator4" HighlightCssClass="validatorCalloutHighlight" />
                        
                         
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="LstRelegion"
                                Display="None" ErrorMessage="Select Relegion" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender5"
                                TargetControlID="RequiredFieldValidator6" HighlightCssClass="validatorCalloutHighlight" />
                                     
                        
                        </td>
                    </tr>
                </table>
            </div>
        </div>
</asp:Content>

