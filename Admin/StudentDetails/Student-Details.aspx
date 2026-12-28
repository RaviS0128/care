<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Student-Details.aspx.vb" Inherits="Admin_StudentDetails_Student_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Student Registration
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
<script type="text/javascript" src="/js/jquery-1.2.6.min.js"></script>

    <script type="text/javascript">
        var $j = jQuery.noConflict(); //set no conflict so you can use with MS AJAX.

        $j(document).ready(function () {
            // Make the AJAX call to the WebMethod when the textbox loses focus
            $j("#<%=TxtadmnNo.ClientID %>").blur(function () {
                var usr = document.getElementById('<%=TxtadmnNo.ClientID%>').value;

                if (usr == '') {
                    return;
                }

                document.getElementById("status").innerHTML = "<img src='loader.gif' align='absmiddle' height='16px' width='16px'>&nbsp;Checking..";

                $j.ajax({
                    type: "POST",
                    url: "CascadingDataService.asmx/CheckUserName",
                    data: "{'userName':'" + $j("#<%=TxtadmnNo.ClientID %>").val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (message) {
                        //Set the spanChecking text letting user know if the uname is available
                        if (message.d == true) {
                            $j("#status").css({
                                "color": "red", "font-family": "Arial", "font-weight": "normal", "font-size": "11px",
                                "padding-left": "0px"
                            });
                            $j("#status").text("Username unavailable")
                        }
                        else {
                            //                            $j("#status").css({ "color": "green", "font-family": "Arial", "font-weight": "normal", "font-size": "11px",
                            //                                "padding-left": "0px"
                            //                            });
                            //                            $j("#status").text("Username available")
                            document.getElementById("status").innerHTML = "<img src='tick.gif' align='absmiddle' height='16px' width='16px'>&nbsp;Done..";

                        }

                    },

                    error: function (errormessage) {
                        //you would not show the real error to the user - this is just to see if everything is working
                        $j("#status").text(errormessage.responseText);

                    }
                });
            });
        });


    </script>
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Student details</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-sec">Student</div>
    <div class="osr-f">
      <label>Class</label>
      <asp:DropDownList ID="LstClass" runat="server" AutoPostBack="true" CssClass="form-control" > </asp:DropDownList>
      <asp:Label ID="Lblid" runat="server" Visible="False"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Admission No.</label>
      <asp:TextBox ID="TxtadmnNo" runat="server" CssClass="form-control" ></asp:TextBox>
      <span id="status"></span>
    </div>
    <div class="osr-f">
      <label>Name</label>
      <asp:TextBox ID="TxtName" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Gender</label>
      <div class="osr-chk"><asp:RadioButton ID="RadioButton1" runat="server" Text="Male" GroupName="sex" Checked="true" />
      <asp:RadioButton ID="RadioButton2" runat="server" Text="Female" GroupName="sex" /></div>
    </div>
    <div class="osr-f">
      <label>Date of Birth</label>
      <asp:TextBox ID="TXTDATEOFBIRTH" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TXTDATEOFBIRTH" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Date of Admission</label>
      <asp:TextBox ID="txtdateofadm" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtdateofadm" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Address</label>
      <asp:TextBox ID="TxtAddress" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Phone No.</label>
      <asp:TextBox ID="TxtContactNo" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Blood Group</label>
      <asp:DropDownList ID="LstBloodGroup" runat="server" CssClass="form-control" > <asp:ListItem Text=" " Value=" "></asp:ListItem> <asp:ListItem Text="A+" Value="A+"></asp:ListItem> <asp:ListItem Text="B+" Value="B+"></asp:ListItem> <asp:ListItem Text="AB+" Value="AB+"></asp:ListItem> <asp:ListItem Text="O+" Value="O+"></asp:ListItem> <asp:ListItem Text="A-" Value="A-"></asp:ListItem> <asp:ListItem Text="B-" Value="B-"></asp:ListItem> <asp:ListItem Text="AB-" Value="AB-"></asp:ListItem> <asp:ListItem Text="O-" Value="O-"></asp:ListItem> </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Religion</label>
      <asp:TextBox ID="TxtRelegion" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Nationality</label>
      <asp:TextBox ID="TxtNationality" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Medical History</label>
      <asp:TextBox ID="TxtMedical" runat="server" Height="62px" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-sec">Contact</div>
    <div class="osr-f">
      <label>Contact Person</label>
      <asp:TextBox ID="TxtContactPerson" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Contact Mobile No</label>
      <asp:TextBox ID="TxtContactMobile" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Contact Email</label>
      <asp:TextBox ID="TxtContactEmail" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-sec">Father</div>
    <div class="osr-f">
      <label>Father Name</label>
      <asp:TextBox ID="Txtfathername" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Profession</label>
      <asp:TextBox ID="TxtfatherProfession" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Designation</label>
      <asp:TextBox ID="TxtFatherDesignation" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Date of Birth</label>
      <asp:TextBox ID="TxtFaterDob" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="TxtFaterDob" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Address</label>
      <asp:TextBox ID="TxtFatherRadress" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Office Address</label>
      <asp:TextBox ID="TxtfatherOaddress" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Email</label>
      <asp:TextBox ID="TxtFatherEmail1" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Email 2</label>
      <asp:TextBox ID="TxtFatherEmail2" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Mobile No</label>
      <asp:TextBox ID="TxtFatherPhone" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Mobile 2</label>
      <asp:TextBox ID="TxtFatherMob2" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-sec">Mother</div>
    <div class="osr-f">
      <label>Mother Name</label>
      <asp:TextBox ID="TxtMotherName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Profession</label>
      <asp:TextBox ID="TxtMotherProfession" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Designation</label>
      <asp:TextBox ID="TxtmotherDesignation" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Date of Birth</label>
      <asp:TextBox ID="TxtMotherdob" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="TxtMotherdob" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Address</label>
      <asp:TextBox ID="TxtMotherRadd" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Office Address</label>
      <asp:TextBox ID="TxtMotherOadd" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Email</label>
      <asp:TextBox ID="TxtMotherEmail1" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Email 2</label>
      <asp:TextBox ID="TxtMotherEmail2" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Mobile</label>
      <asp:TextBox ID="TxtMotherPhone" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Mobile 2</label>
      <asp:TextBox ID="TxtMotherMob2" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-sec">Login and other details</div>
    <div class="osr-f">
      <label><asp:Label ID="lblstuser" runat="server" Text="Student User :"></asp:Label></label>
      <asp:TextBox ID="TxtStudentUser" runat="server" CssClass="form-control" Enabled="true"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label><asp:Label ID="lblstpassword" runat="server" Text="Student Password:"></asp:Label></label>
      <asp:TextBox ID="TxtStudentPassword" runat="server" CssClass="form-control" Enabled="true"></asp:TextBox>
    </div>
    <div class="osr-f">
      <label><asp:Label ID="lblpuser" runat="server" Text="Parent User :"></asp:Label></label>
      <asp:TextBox ID="TxtParentUser" runat="server"  CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label><asp:Label ID="lblPPassword" runat="server" Text="Parent Password :"></asp:Label></label>
      <asp:TextBox ID="TxtParentPassword" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Transport</label>
      <div class="osr-chk"><asp:RadioButton ID="rdotrans1" runat="server" Text="Self" GroupName="trans" Checked="true" />
      <asp:RadioButton ID="rdotrans2" runat="server" Text="School" GroupName="trans" /></div>
    </div>
    <div class="osr-f">
      <label>Sibling</label>
      <div class="osr-chk"><asp:RadioButton ID="rdoSibling1" runat="server" Text="Yes" GroupName="sib" />
      <asp:RadioButton ID="rdoSibling2" runat="server" Text="No" GroupName="sib" Checked="true" /></div>
    </div>
    <div class="osr-f">
      <label>Parent Anniversary Date</label>
      <asp:TextBox ID="TxtAnniversary" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender5" runat="server" TargetControlID="txtAnniversary" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Photo</label>
      <asp:FileUpload ID="FUForDownload" runat="server" />
      <asp:Label ID="LblPhotoshow" runat="server" Text=""></asp:Label>
      <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Active</label>
      <div class="osr-chk"><asp:CheckBox ID="Chkactive" runat="server" Checked="True" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" />
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label ID="LblMsg" runat="server" CssClass="osr-msg"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="LstClass" Display="None" ErrorMessage="Select Class" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TxtName" Display="None" ErrorMessage="Enter Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtenderListPropertType" TargetControlID="RequiredFieldValidator1" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead class="thead-inverse">
    <tr>
      <th>Class </th>
      <th>  Student Name</th>
      <th>   Father Name</th>
      <th> User Id</th>
         <th>  Password </th>
        <th>Edit</th>
        <th> Delete</th>
    </tr>
  </thead>
                          <tbody>
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td align="left">
                                <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Class")%>'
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
                                <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "STLoginId")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "StPassword")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td align="center">
                                <a href="Student-Details.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "StID")%>&Page=<%#PageNo %>"><span class="osr-ico osr-e" title="Edit">✏️</span></a>
                            </td>
                            <td align="center">
                                <a href="Student-Details.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "StID")%>&Page=<%#PageNo %>&Img=<%# DataBinder.Eval(Container.DataItem, "StID")%>"
                                    onclick="return confirm('Are you sure you want to delete this record?')"><span class="osr-ico osr-d" title="Delete">🗑️</span></a>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
           </tbody>
</table>
</div>
</div>
</asp:Content>
