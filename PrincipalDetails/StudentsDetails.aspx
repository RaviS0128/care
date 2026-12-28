<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="StudentsDetails.aspx.vb" Inherits="PrincipalDetails_StudentsDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Student   Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <div class="ChildPageContainerAdmin">
   <div class="ChildPageContainerHeadingAdmin">
        <table cellpadding="0" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                    border-collapse: collapse;">
                <tr>
                                      
                       <td style="width: 40%;">
                         
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                    </td>
                    <td style="width: 60%; text-align:right ; padding-right:10px;">
                        
               
                    </td>
                    
                </tr>
            </table>
        </div>
    
      <div class="ChildPageContainerDetailsAdmin">
      <div style=" margin-right:5px; text-align:center;"> 
       <asp:Image ID="Image1" runat="server" BorderColor="Gold" BorderWidth="5"  /><br />
      <span style="font-size:13px; font-weight:bold; margin-top:5px;">  <asp:Label ID="LBLNAme" runat="server" Text="Label"></asp:Label> 
          <br />
          <br /><asp:Label ID="LBLSendSMS" runat="server" Text="Label"></asp:Label></span>
      </div>
       <div style="float: left; margin-right: 5px; width: 100%;">
                <table cellpadding="3" cellspacing="0" width="100%" border="0" style="border: 0px solid #C0C0C0;
                    border-collapse: collapse;">
                    <tr class="styler1">
                        <td class="style3">
                            Admission No :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLAdmissionNo" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler2">
                        <td class="style3">
                            Gender :</td>
                        <td style="text-align: left" class="style4">
                          <asp:Label ID="LblGender" runat="server" Text=""></asp:Label>
                            </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style3">
                           Blood Group :</td>
                        <td style="text-align: left" class="style4">
                            <asp:Label ID="LblBloodGroup" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler2">
                        <td class="style3">
                            Relegion :</td>
                        <td style="text-align: left" class="style4">
                            <asp:Label ID="LBLRlegion" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style3">
                           Nationality :</td>
                        <td style="text-align: left" class="style4">
                           <asp:Label ID="LblNtionality" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler2">
                        <td class="style3">
                            Tranport :</td>
                        <td style="text-align: left" class="style4">
                           <asp:Label ID="LblTransport" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler1">
                        <td class="style3">
                            Sibling :</td>
                        <td style="text-align: left" class="style4">
                            <asp:Label ID="Lblsibling" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler2">
                        <td class="style1">
                            Address :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLAddress" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            Date Of Birth :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLDOB" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Date Of Admission :
                        </td>
                        <td>
                            <asp:Label ID="LBLDOA" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            &nbsp;</td>
                        <td style="text-align: left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Father Name :
                        </td>
                        <td>
                            <asp:Label ID="LBLFatherName" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            Father&#39;s Profession :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LblFatherProfession" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Father's Designation :</td>
                        <td>
                           <asp:Label ID="LblFdesig" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                           Father&#39;s Date of Birth :</td>
                        <td style="text-align: left">
                           <asp:Label ID="LblFdob" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Father&#39;s Residential Address :</td>
                        <td>
                           <asp:Label ID="LblFrAddress" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            Father&#39;s Office Address :</td>
                        <td style="text-align: left">
                           <asp:Label ID="LblFOAddress" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Father&#39;s Email 1 :</td>
                        <td>
                            <asp:Label ID="LBLFatherEmail" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            Father&#39;s Email 2 :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LblFEmail2" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Father's Mobile 1 : </td>
                        <td>
                            <asp:Label ID="LBLFatherMobile" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            Father's Mobile 2 : </td>
                        <td style="text-align: left">
                            <asp:Label ID="LblFMobile2" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler2">
                        <td class="style2">
                            &nbsp;</td>
                        <td style="text-align: left">
                            &nbsp;</td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            Mother's Name :
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LblMotherName" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Mother&#39;s Designation :</td>
                        <td>
                           <asp:Label ID="LblMdesig" runat="server" Text=""></asp:Label>
                            </td>
                    </tr>
                          <tr class="styler1">
                        <td class="style1">
                            Mother&#39;s Date of Birth :</td>
                        <td style="text-align: left">
                      <asp:Label ID="LblMDob" runat="server" Text=""></asp:Label>
                            </td>
                    </tr>
                          <tr>
                        <td class="style1">
                            Mother&#39;s Residential Address :</td>
                        <td>
                            <asp:Label ID="LblMRAddress" runat="server" Text=""></asp:Label>
                            </td>
                    </tr>
                          <tr class="styler1">
                        <td class="style1">
                            Mother&#39;s Office Address :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LblMOAddress" runat="server" Text=""></asp:Label>
                            </td>
                    </tr>
                          <tr>
                        <td class="style1">
                            Mother&#39;s Email 1 :</td>
                        <td>
                            <asp:Label ID="LBLMotherEmail" runat="server" Text=""></asp:Label>
                            </td>
                    </tr>
                          <tr class="styler1">
                        <td class="style1">
                            Mother&#39;s Email 2 :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LblMEmail2" runat="server" Text=""></asp:Label>
                            </td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Mother&#39;s Mobile 1 : </td>
                        <td>
                            <asp:Label ID="LblmotherMobile" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            Mother&#39;s Mobile 2 : </td>
                        <td style="text-align: left">
                         <asp:Label ID="LblMmobile2" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Parent Anniversary Date :</td>
                        <td>
                            <asp:Label ID="LblPADate" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style1">
                            Contact Person :</td>
                        <td style="text-align: left">
                            <asp:Label ID="LblContactPerson" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="styler1">
                        <td class="style1">
                           Contact Mobile No : 
                        </td>
                        <td style="text-align: left">
                            <asp:Label ID="LBLMob" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="style1">
                          Contact Email : 
                        </td>
                        <td>
                           <asp:Label ID="LblConEmail" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="styler1">
                        <td class="style2">
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                            </td>
                    </tr>
                    <tr class="styler2">
                        <td class="style2" colspan="2">
                            <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
      </div> 
 </div> 
</asp:Content>

