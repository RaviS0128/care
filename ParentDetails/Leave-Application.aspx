<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Leave-Application.aspx.vb" Inherits="ParentDetails_Leave_Application" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Leave Application Form
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <div>
      
        <div>
             <div>
                 <table width="500px" style="margin-left: auto; margin-right: auto;" cellpadding="4" cellspacing="0">
                 <tr style ="height :50px;">
                        <td >
                            Student&#39;s Name :</td>
                        <td>
                           <b> <asp:Label ID="LBlStudentName" runat="server" Text=""></asp:Label></b>
                        &nbsp;Class&nbsp;<b>
                            <asp:Label ID="LBlClass" runat="server" Text=""></asp:Label><b>
                        &nbsp;<asp:Label ID="LBlClassId" runat="server" Visible="false"   Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td >
                            Total no. of Days                         :                         </td>
                        <td>
                            <asp:TextBox ID="TxtTotalNoOfDays" runat="server" Width="50px" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td>
                            Leave from Date :</td>
                        <td>
                            <asp:TextBox ID="TxtFromDate" runat="server" Width="266px" CssClass="form-control"></asp:TextBox>
                                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtFromDate"
                                FirstDayOfWeek="Monday">
                            </ajaxToolkit:CalendarExtender>
                          
                            
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td>
                            Leave to Date :</td>
                        <td>
                            <asp:TextBox ID="TxtToDate" runat="server" Width="266px" CssClass="form-control"
                              ></asp:TextBox>
                                  <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="TxtToDate"
                                FirstDayOfWeek="Monday"   CssClass="MyCalendar">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr >
                        <td >
                            &nbsp;</td>
                        <td>
                             Reason ( <SPAN id="myCounter">400</SPAN></B> characters remaining)</td>
                    </tr>
                    <tr style ="height :50px;">
                        <td >
                            Reason&nbsp; for Leave :</td>
                        <td>
                            <asp:TextBox ID="TxtReason" runat="server" Width="266px" 
                                CssClass="form-control"  Height="67px" TextMode="MultiLine" 
                                MaxLength="400" ></asp:TextBox>
                           
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td >
            Submitted By :
                        </td>
                        <td>
                            <asp:TextBox ID="TxtSubmitedby" runat="server" Width="266px" CssClass="form-control"
                                ></asp:TextBox>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td >
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td >
                            &nbsp;</td>
                        <td>
                                <asp:Button ID="SaveButton" runat="server" Text="Submit" CssClass="btn btn-primary"/>
                        </td>
                    </tr>
                    <tr style ="height :50px;">
                        <td colspan="2">
                        
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TxtTotalNoOfDays"
                                Display="None" ErrorMessage="Enter No. of Days" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1"
                                TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
                           <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TxtFromDate"
                                Display="None" ErrorMessage="Enter From Date" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType"
                                TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
                       
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TxtToDate"
                                Display="None" ErrorMessage="Enter To Date" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2"
                                TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
                       
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TxtReason"
                                Display="None" ErrorMessage="Enter Reason for leave" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender3"
                                TargetControlID="RequiredFieldValidator4" HighlightCssClass="validatorCalloutHighlight" />
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="TxtSubmitedby"
                                Display="None" ErrorMessage="Enter Submited by" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender4"
                                TargetControlID="RequiredFieldValidator5" HighlightCssClass="validatorCalloutHighlight" />
                          
                          <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="TxtADate"
                                Display="None" ErrorMessage="Enter Application Date" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender5"
                                TargetControlID="RequiredFieldValidator6" HighlightCssClass="validatorCalloutHighlight" />
                       --%>
                       <asp:RegularExpressionValidator ID="RegularExpressionValidatorTxtPin1" runat="server"
                                ControlToValidate="TxtFromDate" Display="None" ErrorMessage="Invalid Date (Please use calendar to select the date or type in mm/dd/yyyy format.eg 06/17/1976)"
                                ValidationExpression="^\d{1,2}/\d{1,2}/\d{4}$" Height="16px" Width="179px"></asp:RegularExpressionValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderTxtPin1"
                                TargetControlID="RegularExpressionValidatorTxtPin1" HighlightCssClass="validatorCalloutHighlight" />
                            
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                ControlToValidate="TxtToDate" Display="None" ErrorMessage="Invalid Date (Please use calendar to select the date or type in mm/dd/yyyy format.eg 06/17/1976)"
                                ValidationExpression="^\d{1,2}/\d{1,2}/\d{4}$" Height="16px" Width="179px"></asp:RegularExpressionValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender6"
                                TargetControlID="RegularExpressionValidator1" HighlightCssClass="validatorCalloutHighlight" />
                            
                     
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <center>
                                <asp:Label ID="LBLMsg" runat="server" Text=""></asp:Label>
                            </center>
                        </td>
                    </tr>
                    <tr>
                      
                    </tr>
                </table>
            </div>
        </div>
        <br />
        <%--  <div>
               <table width="100%" cellpadding="0" cellpadding="0" border="0">
                   <tr>
                       <td style="width: 90%;">
                           Terms and Conditions
                 
                       </td>
                       <td style="width: 10%;">
                           
                       </td>
                   </tr>
               </table>
           </div>
      <div style="width: 654px; margin-left: auto; margin-right: auto; padding: 10px; border: dotted 0px black;
          margin-top: 10px;">
          1)	Acceptance of application is subject to School management and can be rejected. Communication portal will not be 
          <br />
&nbsp;&nbsp;&nbsp;&nbsp; held responsible for it. <br />
          2)	You will be intimated about the acceptance/rejection of the leave application through SMS, mail or phone call.<br />
          3)	The leave application of the day will be accepted only if submitted, before school begins.<br />
          4)	Leave application has to be applied only by the parents or authorized guardian, In case of doubt the application will be 
          <br />
&nbsp;&nbsp;&nbsp;&nbsp; rejected.<br />
          <br />
            <span class="style2">IMPORTANT NOTE:</span><br />
            Kindly make sure that students do not misuse the facility. Such student will be penalized heavily and strict actions will be 
          <br />
          taken against the student by the school management.<br />

      </div> --%>

        </div>
</asp:Content>

