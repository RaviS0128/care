<%@ Page Title="" Language="VB" MasterPageFile="~/PrincipalDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="PrincipalDetails_Default2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Dashboard
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <div class="panel panel-default">
        <div class="panel-heading">
            <div class="panel-btns ">
                <asp:Image ID="Image1" runat="server" CssClass="btn btn-default dropdown-toggle" BorderColor="#575757" BorderWidth="0" />
            </div>
            <h4 class="panel-title">Profile</h4>
            <p>
                <asp:Label ID="LBLName" runat="server" Text=""></asp:Label></p>
        </div>
        <div class="panel-body">
            <form class="form-inline">
                <div class="form-group">
                    <table style="float: left; width: 100%;">
                        <tr>
                            <td>
                                <label for="exampleInputEmail2">Address</label></td>
                            <td>
                                <label for="exampleInputEmail2">Contact No.</label></td>
                            <td>
                                <label for="exampleInputEmail2">Date of Birth</label></td>
                            <%--<td>
                                <label for="exampleInputEmail2">Date of Admission</label></td>--%>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lbladdress" runat="server" Text=""></asp:Label></td>
                            <td>
                                <asp:Label ID="lblcontactno" runat="server" Text=""></asp:Label></td>
                            <td>
                                <asp:Label ID="lblDOB" runat="server" Text=""></asp:Label></td>
                           <%-- <td>
                                <asp:Label ID="lblDOad" runat="server" Text=""></asp:Label></td>--%>
                        </tr>

                     <%--   <tr>
                            <td>
                                <label for="exampleInputEmail2">Father Name</label></td>
                            <td>
                                <label for="exampleInputEmail2">Mother Name</label></td>
                            <td>
                                <label for="exampleInputEmail2">Address</label></td>
                            <td>
                                <label for="exampleInputEmail2">Contact No.</label></td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFather" runat="server" Text="-"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblMother" runat="server" Text="-"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblAddress" runat="server" Text="-"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblMob" runat="server" Text="-"></asp:Label></td>
                        </tr>--%>
                    </table>





                </div>
                <div class="form-group">
                    <asp:Label runat="server" ID="lblreadmore"></asp:Label>
                </div>

            </form>
        </div>
        <!-- panel-body -->
    </div>
    <div class="row">
        <div class="col-md-6">

            <form id="form1" class="form-horizontal">
                <div class="panel panel-default">
                    <div class="panel-heading">

                        <h4 class="panel-title">News Notice</h4>
                        <p></p>

                    </div>

                    <div class="panel-heading">

                        <h4 class="panel-title">Thoughts</h4>
                        <p>
                            <asp:Label ID="Lblthought" runat="server" Text=""></asp:Label></p>

                    </div>
                    <div class="panel-heading">

                        <h4 class="panel-title"></h4>
                        <p>
                            <asp:Label ID="Label1" runat="server" Text=""></asp:Label></p>

                    </div>
                    <div class="panel-heading">

                        <h4 class="panel-title"></h4>
                        <p>
                            <asp:Label ID="Label2" runat="server" Text=""></asp:Label></p>

                    </div>
                    <div class="panel-heading">

                        <h4 class="panel-title"></h4>
                        <p>
                            <asp:Label ID="Label3" runat="server" Text=""></asp:Label></p>

                    </div>
                </div>
                <!-- panel-body -->


            </form>

        </div>
        <!-- col-md-6 -->

        <div class="col-md-6">


            <div class="panel panel-default">
                <div class="panel-heading">

                    <h4 class="panel-title">Teachers</h4>
                    <%-- <p>Basic form with a class name of <code>.form-bordered</code>.</p>--%>
                </div>
                <div class="panel-body panel-body-nopadding">

                    <div class="form-group">
                      
                         <div class="form-group">
                                <div style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width:100%;
                            height: 250px;">
                                <asp:Label ID="LBLTeachers" runat="server" Text=""></asp:Label>
                                </div>
                               </div>
                       
                    </div>
                </div>
            </div>
            <!-- panel-body -->




        </div>
        <!-- col-md-6 -->

    </div>
    <!-- row -->

    <div class="row">

        <div class="col-md-6">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <%-- <div class="panel-btns">
                <a href="" class="panel-close">&times;</a>
                <a href="" class="minimize">&minus;</a>
              </div>--%>
                    <h4 class="panel-title">Teachers Birthday</h4>
                    <%--<p>This is an example of a form using a placeholder instead of label.</p>--%>
                </div>
                <form>
                    <div class="panel-body">
                        <div class="row row-pad-5" style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width:100%;
                            height: 250px;">
                           <%-- <asp:Calendar ID="Calendar1" runat="server" Height="310px" Width="450px"></asp:Calendar>--%>
                        </div>
                        <!-- row -->

                    </div>
                    <!-- panel-body -->

                </form>
            </div>
            <!-- panel -->
        </div>

        <div class="col-md-6">
            <div class="panel panel-default">
                <div class="panel-heading">

                    <h4 class="panel-title">Students</h4>

                </div>
                   <div class="panel-body panel-body-nopadding">
                <div class="panel-body">

                    <div class="form-group">

                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    
                       <div class="form-group">
                           
                            <asp:DropDownList ID="LStClass" runat="server" AutoPostBack="true" class="form-control">
                            </asp:DropDownList>
                        </div>
                        <div style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width:100%;
                            height: 250px;">
                            <asp:Label ID="LBLStudents" runat="server" Text=""></asp:Label>
                        </div>
                
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="LStClass" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>


                    </div>
                    <!-- row -->

</div>
                </div>
                <!-- panel-body -->

            </div>
        </div>

    </div>

    <div class="row">

        <div class="col-md-6">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <%-- <div class="panel-btns">
                <a href="" class="panel-close">&times;</a>
                <a href="" class="minimize">&minus;</a>
              </div>--%>
                    <h4 class="panel-title">Events Calendar</h4>
                    <%--<p>This is an example of a form using a placeholder instead of label.</p>--%>
                </div>
                <form>
                    <div class="panel-body">
                        <div class="row row-pad-5">
                            <asp:Calendar ID="Calendar2" runat="server" Height="310px" Width="450px"></asp:Calendar>
                        </div>
                        <!-- row -->

                    </div>
                    <!-- panel-body -->

                </form>
            </div>
            <!-- panel -->
        </div>

        <div class="col-md-6">
            <div class="panel panel-default">
                <div class="panel-heading">

                    <h4 class="panel-title"> IT Executive</h4>

                </div>
                   <div class="panel-body panel-body-nopadding">
                <div class="panel-body">

                    <div class="form-group" style="float: left; margin-top: 5px; overflow: scroll; overflow-x: hidden; width:100%;
                            height: 250px;">

                        <asp:Label ID="lblITExecutive" runat="server" Text=""></asp:Label>

                    </div>
                    <!-- row -->

</div>
                </div>
                <!-- panel-body -->

            </div>
        </div>

    </div>
    <!-- row -->

</asp:Content>

