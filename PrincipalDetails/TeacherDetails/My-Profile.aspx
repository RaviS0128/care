<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="My-Profile.aspx.vb" Inherits="TeacherDetails_My_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    My Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <div>
      <div style=" margin-right:5px; text-align:center;"> 
       <asp:Image ID="Image1" runat="server" BorderColor="gray" BorderWidth="5"  /><br />
      <span style="font-size:13px; font-weight:bold; margin-top:5px;">  <asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label></span>
      </div>
      <div style="float:left ; margin-right:5px; width:100%;"> 
           <table cellpadding="3" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                    border-collapse: collapse;">
              
              <tr>
              <td colspan=2 style="text-align: right">
             
              </td>
              </tr>
             
              <tr >
                  <td style="text-align: right">
                      Address :</td>
                  <td style="text-align: left" >
                      <asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      Permanent Address :</td>
                  <td style="text-align: left" >
                     <asp:Label ID="LBLPaddress" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      Date Of Birth :</td>
                  <td style="text-align: left" >
                      <asp:Label ID="LBLDob" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      First Name : </td>
                  <td style="text-align: left" >
                      <asp:Label ID="LBLFname" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      Middle Name :</td>
                  <td style="text-align: left" >
                    <asp:Label ID="LBLMidName" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                 <td  style="text-align: right">
                      Last Name :</td>
                  <td style="text-align: left" >
                   <asp:Label ID="LblLastName" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      Gender :</td>
                  <td style="text-align: left" >
                      <asp:Label ID="LBLGender" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                 <td  style="text-align: right">
                      Father / Husband Name :</td>
                  <td style="text-align: left" >
                     <asp:Label ID="LBLHFNAME" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      Marital Status:</td>
                  <td style="text-align: left" >
                      <asp:Label ID="LblM_UM" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                 <td  style="text-align: right">
                     Date of Join :</td>
                  <td style="text-align: left" >
                      <asp:Label ID="LblDOJ" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      Date of Anniversary :</td>
                  <td style="text-align: left" >
                     <asp:Label ID="LBLDO_A" runat="server" Text=""></asp:Label></td>
              </tr>
             
              <tr >
                  <td  style="text-align: right">
                      Home Phone :</td>
                  <td style="text-align: left" >
                      <asp:Label ID="LBLHomePhone" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr >
                 <td  style="text-align: right">
                      Mobile 1 :</td>
                  <td style="text-align: left">
                     <asp:Label ID="LBLMob" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr >
                  <td  style="text-align: right">
                      Mobile 2 :</td>
                  <td style="text-align: left">
                      <asp:Label ID="LBLmob2" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr >
                 <td  style="text-align: right">
                      Emergency Mobile No. :</td>
                  <td style="text-align: left">
                     <asp:Label ID="LBLEmer" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr >
                  <th  style="text-align: right">
                      Father / Husband's Mobile No :</th>
                  <td style="text-align: left">
                      <asp:Label ID="LBLHFmobno" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr >
                  <td  style="text-align: right">
                      Email 1 :</td>
                  <td style="text-align: left">
                     <asp:Label ID="LBLEmail" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr >
                  <td  style="text-align: right">
                      Email 2 :</td>
                  <td style="text-align: left">
                     <asp:Label ID="LBLemail2" runat="server" Text=""></asp:Label></td>
              </tr>
              <tr >
                  <td  colspan="2" style=" text-align:center;">
                       <asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label></td>
                                        
              </tr>
             
             
          </table>
        </div>
      </div> 
 </div> 
</asp:Content>

