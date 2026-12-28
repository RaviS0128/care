<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Add-Operation-Man-Details.aspx.vb" Inherits="Admin_SchoolDetails_Add_Operation_Man_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Add Operation Details
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">
<div class="osr-page">
<div class="osr-card">
  <h3 class="osr-h">Add Operation Details</h3>
  <div class="osr-form osr-form-3">
    <div class="osr-f">
      <label>Name</label>
      <asp:TextBox ID="TXTName" runat="server" CssClass="form-control"></asp:TextBox>
      <asp:Label ID="LBLID" runat="server" Text="" Visible="false"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Address</label>
      <asp:TextBox ID="TXTAddress" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Mobile</label>
      <asp:TextBox ID="TXTMobile" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Dob</label>
      <asp:TextBox ID="txtdateofadm" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtdateofadm" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy" CssClass="MyCalendar"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Photo</label>
      <asp:FileUpload ID="FUForDownload" runat="server" />
      <asp:Label ID="LblPhotoshow" runat="server" Text=""></asp:Label>
      <asp:Label ID="LblPhoto" runat="server" Text="" Visible="false"></asp:Label>
    </div>
    <div class="osr-f">
      <label>Login Id</label>
      <asp:TextBox ID="TxtLoginId" runat="server" Enabled="false" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>First Name</label>
      <asp:TextBox ID="TXTFirstName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Middle Name</label>
      <asp:TextBox ID="TXTMidName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Last Name</label>
      <asp:TextBox ID="TXTLastName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Gender</label>
      <div class="osr-chk"><asp:RadioButton ID="RdoMale" runat="server" Checked="true" Text="Male" GroupName="G" />
      <asp:RadioButton ID="RdoFemale" runat="server" Text="Female" GroupName="G" /></div>
    </div>
    <div class="osr-f">
      <label>Marital Status</label>
      <div class="osr-chk"><asp:RadioButton ID="RdoMarried" runat="server" GroupName="M" Text="Married" Checked="true" />
      <asp:RadioButton ID="RdoUnmarried" runat="server" GroupName="M" Text="Unmarried" /></div>
    </div>
    <div class="osr-f">
      <label>Date of Anniversary</label>
      <asp:TextBox ID="TxtdateOfAniversary" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtdateOfAniversary" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy" CssClass="MyCalendar"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Date of join</label>
      <asp:TextBox ID="TxtDateOfJoin" runat="server" CssClass="form-control" ></asp:TextBox>
      <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="TxtDateOfJoin" FirstDayOfWeek="Monday" Format="dd-MMM-yyyy" CssClass="MyCalendar"> </ajaxToolkit:CalendarExtender>
    </div>
    <div class="osr-f">
      <label>Other Mobile</label>
      <asp:TextBox ID="TxtMobile2" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Home Phone</label>
      <asp:TextBox ID="TxtHomePhone" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>EmailId</label>
      <asp:TextBox ID="TxtEmail1" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Others Email</label>
      <asp:TextBox ID="TxtEmail2" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Permanent Address</label>
      <asp:TextBox ID="TxtPaddress" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Father/Husband's Name</label>
      <asp:TextBox ID="TxtFHName" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Father / Husband's Mobile No</label>
      <asp:TextBox ID="TxtFHMob" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Emergency Mobile No.</label>
      <asp:TextBox ID="TxtEmergencyMob" runat="server" CssClass="form-control" ></asp:TextBox>
    </div>
    <div class="osr-f">
      <label>Religion</label>
      <asp:DropDownList ID="LstRelegion" runat="server" CssClass="form-control" > </asp:DropDownList>
    </div>
    <div class="osr-f">
      <label>Active</label>
      <div class="osr-chk"><asp:CheckBox ID="chkActive" runat="server" /></div>
    </div>
  </div>
  <div class="osr-actions">
    <asp:Button ID="SaveButton" runat="server" Text="Save"  CssClass="btn btn-primary"/>
    <button type="reset" class="btn btn-default">Reset</button>
    <asp:Label CssClass="osr-msg" ID="LblMsg" runat="server"></asp:Label>
  </div>
  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TXTName" Display="None" ErrorMessage="Enter Name" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator2" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TXTAddress" Display="None" ErrorMessage="Enter Address" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender2" TargetControlID="RequiredFieldValidator3" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TXTMobile" Display="None" ErrorMessage="Enter Mobile" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender3" TargetControlID="RequiredFieldValidator4" HighlightCssClass="validatorCalloutHighlight" />
  <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="LstRelegion" Display="None" ErrorMessage="Select Relegion" SetFocusOnError="true"></asp:RequiredFieldValidator>
  <ajaxToolkit:ValidatorCalloutExtender runat="Server" ID="ValidatorCalloutExtender5" TargetControlID="RequiredFieldValidator6" HighlightCssClass="validatorCalloutHighlight" />
</div>
<div class="osr-bar">
  <div><asp:Label ID="TotalRec" runat="server" Text=" "></asp:Label></div>
  <div class="osr-pager"><asp:Label ID="lblPageCountTop" runat="server" Text=" "></asp:Label></div>
</div>
<div class="osr-card osr-tw">
<table class="table">
  <thead><tr><th>S.No.</th><th>Name</th><th>Address</th><th>Login</th><th>Password</th><th>Edit</th><th>Delete</th></tr></thead>
  <tbody>
<asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td>
                                <asp:Label ID="LBlTitle" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rowNo")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Name")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Address")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "LoginID")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Password")%>'
                                    Visible="true"> </asp:Label>
                            </td>
                            <td>
                                <a href="Add-Operation-Man-Details.aspx?Edite=<%# DataBinder.Eval(Container.DataItem, "SId")%>&Page=<%#PageNo %>">
                                     <span class="osr-ico osr-e" title="Edit">✏️</span></a>
                            </td>
                            <td>
                                <a href="Add-Operation-Man-Details.aspx?Delete=<%# DataBinder.Eval(Container.DataItem, "SId")%>&Page=<%#PageNo %>&Img=<%# DataBinder.Eval(Container.DataItem, "Photo")%>"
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
