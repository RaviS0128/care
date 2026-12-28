<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="All-Search.aspx.vb" Inherits="PrincipalDetails_All_Search" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    All Search
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <script type="text/javascript" language="javascript">

         function ShowHide(i) {


             if (i == 1) {
                 document.getElementById("DivStudent").style.display = '';
                 document.getElementById("DivTeacher").style.display = 'none';

             }
             if (i == 2) {

                 document.getElementById("DivStudent").style.display = 'none';
                 document.getElementById("DivTeacher").style.display = '';


             }
         }

    </script>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--BIG_CONTAINER----------------------------------------------------------------START--%>
    <div class="ChildPageContainerHeadingAdmin">
        
        <asp:RadioButton ID="rdostudent" runat="server" Text="Student" Checked="true" GroupName="a"
            onclick="return ShowHide(1)" />
        <asp:RadioButton ID="rdoteacher" runat="server" Text="Teacher" GroupName="a" onclick="return ShowHide(2)" />
    </div>
   
        <div id="DivStudent" style="margin-left: auto; margin-right: auto; width: 98%; float:left;
             margin-bottom: 10px;  background-color:#F2F2F2; border:1px solid #E8E7E7; padding:1%;">
            <div style="float: left; width: 100%">
                <table style="float: left; width: 100%; border: solid 0px gray;">
                    <tr>
                        <td style="text-align: center;">
                           <b> Class :</b>
                            <asp:DropDownList ID="LstClass" runat="server" Width="100">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </div>
            <div style="float: left; width: 100%;">
                <table style="float: left; width: 100%; border: solid 0px gray;">
                    <tr>
                        <td>
                            <asp:CheckBox ID="ChkName" runat="server" Checked="true" Text="Name" />
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkAddress" runat="server" Text="Address" />
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkFatherName" runat="server" Text="Father Name" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBox ID="ChkMotherName" runat="server" Text="Mother Name" />
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkPhone" runat="server" Text="Phone [Any]" />
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkUserID" runat="server" Text="UserId[Any]" />
                        </td>
                    </tr>
                </table>
            </div>
            <div style="float: left; width: 100%">
                <table style="float: left; width: 100%; border: solid 0px gray;">
                    <tr>
                        <td style="text-align: center;">
                            <asp:TextBox ID="TXTSEARCH" runat="server" Width="361px" Height="25px"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" TargetControlID="TXTSEARCH"
                                ServiceMethod="GetDocumentInfo" MinimumPrefixLength="1" CompletionInterval="1"
                                EnableCaching="true" ServicePath="/AutocompleteNames.asmx" />
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                            <asp:Button ID="BtnSearch" runat="server" Text="Search" />
                            <asp:Label ID="LBLMsg" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div id="DivTeacher" style="margin-left: auto; margin-right: auto; width: 500px;
            height: 140px; margin-top: 10px; border: solid 1px gray; padding: 10px; display: none;">
            <div style="float: left; width: 100%">
                <table style="float: left; width: 100%; border: solid 0px gray;">
                    <tr>
                        <td>
                            <asp:CheckBox ID="ChkTeacherName" runat="server" Checked="true" Text="Name" />
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkTeacherAddress" runat="server" Text="Address" />
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkTeacherFather" runat="server" Text="Father / Husband Name" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBox ID="ChkTeacherPhone" runat="server" Text="Phone [Any]" />
                        </td>
                        <td>
                            <asp:CheckBox ID="ChkTeacherUserId" runat="server" Text="UserId[Any]" />
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </div>
            <div style="float: left; width: 100%">
                <table style="float: left; width: 100%; border: solid 0px gray;">
                    <tr>
                        <td style="text-align: center;">
                            <asp:TextBox ID="TxtSearch1" runat="server" Width="361px" Height="25px"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" TargetControlID="TXTSEARCH"
                                ServiceMethod="GetDocumentInfo" MinimumPrefixLength="1" CompletionInterval="1"
                                EnableCaching="true" ServicePath="/AutocompleteNames.asmx" />
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                            <asp:Button ID="BtnTeacherSearch" runat="server" Text="Search" />
                            <br />
                            <asp:Label ID="LBLMsg1" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
 
    <div class="ChildPageContainerHeadingAdmin">
        Search Result
    </div>
    
        <div class="ChildPageContainerHeadingAdmin" style="background-image:none;">
            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td style="width: 40%;">
                        <asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label>
                        &nbsp;
                    </td>
                    <td style="width: 60%; text-align: right;">
                        <asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div class="ChildPageContainerDetailsAdmin">
           
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <div style="border-style: solid; border-color: #CCCCCC; border-width: 1px 1px 1px 1px;
                            float: left; width: 95%; margin-left: auto; margin-right: auto; margin-top: 10px;
                            padding: 10px;">
                            <div style="float: left; width: 92px; height: 120px; background-image: url('/images/images/gets_foto_bg.gif');
                                background-repeat: no-repeat;">
                                <div style='float: left; width: 75px; margin-left: 7px; margin-top: 10px; height: auto;
                                    border: dotted 0px gray;'>
                                    <asp:Label ID="LBLImage" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                           
                                <table style="width: 100%; border: solid 1px gray;" border="0">
                                    <tr>
                                        <th style="width: 20%; text-align: right;">
                                            Name :
                                        </th>
                                        <td style="width: 30%; text-align: left;">
                                            <asp:Label ID="LBLName" runat="server" Visible="true"> </asp:Label>
                                        </td>
                                        <th style="width: 20%; text-align: right;">
                                            <asp:Label ID="LBLfld1" runat="server" Visible="true"> </asp:Label>
                                        </th>
                                        <td style="width: 30%; text-align: left;">
                                            <asp:Label ID="LBLVal1" runat="server" Visible="true"> </asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th style="text-align: right;">
                                            <asp:Label ID="LBLfld2" runat="server" Visible="true"> </asp:Label>
                                        </th>
                                        <td style="text-align: left;">
                                            <asp:Label ID="LBLVal2" runat="server" Visible="true"> </asp:Label>
                                        </td>
                                        <th style="text-align: right;">
                                            <asp:Label ID="LBLfld3" runat="server" Visible="true"> </asp:Label>
                                        </th>
                                        <td style="text-align: left;">
                                            <asp:Label ID="LBLVal3" runat="server" Visible="true"> </asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th style="text-align: right;">
                                            <asp:Label ID="LBLfld4" runat="server" Visible="true"> </asp:Label>
                                        </th>
                                        <td style="text-align: left;">
                                            <asp:Label ID="LBLVal4" runat="server" Visible="true"> </asp:Label>
                                        </td>
                                        <th style="text-align: right;">
                                            <asp:Label ID="LBLfld5" runat="server" Visible="true"> </asp:Label>
                                        </th>
                                        <td style="text-align: left;">
                                            <asp:Label ID="LBLVal5" runat="server" Visible="true"> </asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" style="text-align: center;">
                                            <asp:Label ID="LBLLink" CssClass="button" runat="server" Visible="true"> </asp:Label>
                                        </td>
                                    </tr>
                                </table>
                           
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
             
        </div>
</asp:Content>

