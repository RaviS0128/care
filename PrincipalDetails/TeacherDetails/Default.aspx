<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="TeacherDetails_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
     Dashboard
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
     <div id="tooltip">
    </div>
    <style type="text/css">
        #tooltip {
            position: absolute;
            width: 500px;
            border: 2px solid #336699;
            padding: 5px;
            color: #232523;
            margin-left: -250px;
            float: left;
            margin-top: -150px;
            background-color: red;
            visibility: hidden;
            z-index: 100; /*Remove below line to remove shadow. Below line should always appear last within this CSS*/
            filter: progid:DXImageTransform.Microsoft.Shadow(color=#9A9CDE,direction=135);
        }
    </style>

    <script type="text/javascript">

        var offsetxpoint = -60 //Customize x offset of tooltip
        var offsetypoint = 20 //Customize y offset of tooltip
        var ie = document.all
        var ns6 = document.getElementById && !document.all
        var enabletip = false
        if (ie || ns6)
            var tipobj = document.all ? document.all["tooltip"] : document.getElementById ? document.getElementById("tooltip") : ""

        function ietruebody() {
            return (document.compatMode && document.compatMode != "BackCompat") ? document.documentElement : document.body
        }

        function ddrivetip(thetext, thecolor, thewidth) {
            if (ns6 || ie) {
                if (typeof thewidth != "undefined") tipobj.style.width = thewidth + "px"
                if (typeof thecolor != "undefined" && thecolor != "") tipobj.style.backgroundColor = thecolor
                tipobj.innerHTML = thetext
                enabletip = true
                return false
            }
        }

        function positiontip(e) {
            if (enabletip) {
                var curX = (ns6) ? e.pageX : event.clientX + ietruebody().scrollLeft;
                var curY = (ns6) ? e.pageY : event.clientY + ietruebody().scrollTop;
                //Find out how close the mouse is to the corner of the window
                var rightedge = ie && !window.opera ? ietruebody().clientWidth - event.clientX - offsetxpoint : window.innerWidth - e.clientX - offsetxpoint - 20
                var bottomedge = ie && !window.opera ? ietruebody().clientHeight - event.clientY - offsetypoint : window.innerHeight - e.clientY - offsetypoint - 20

                var leftedge = (offsetxpoint < 0) ? offsetxpoint * (-1) : -1000

                //if the horizontal distance isn't enough to accomodate the width of the context menu
                if (rightedge < tipobj.offsetWidth)
                    //move the horizontal position of the menu to the left by it's width
                    tipobj.style.left = ie ? ietruebody().scrollLeft + event.clientX - tipobj.offsetWidth + "px" : window.pageXOffset + e.clientX - tipobj.offsetWidth + "px"
                else if (curX < leftedge)
                    tipobj.style.left = "5px"
                else
                    //position the horizontal position of the menu where the mouse is positioned
                    tipobj.style.left = curX + offsetxpoint + "px"

                //same concept with the vertical position
                if (bottomedge < tipobj.offsetHeight)
                    tipobj.style.top = ie ? ietruebody().scrollTop + event.clientY - tipobj.offsetHeight - offsetypoint + "px" : window.pageYOffset + e.clientY - tipobj.offsetHeight - offsetypoint + "px"
                else
                    tipobj.style.top = curY + offsetypoint + "px"
                tipobj.style.visibility = "visible"
            }
        }

        function hideddrivetip() {
            if (ns6 || ie) {
                enabletip = false
                tipobj.style.visibility = "hidden"
                tipobj.style.left = "-100px"
                tipobj.style.backgroundColor = ''
                tipobj.style.width = ''
            }
        }

        document.onmousemove = positiontip

    </script>
    <script src="/js/jquery-1.6.min.js" type="text/javascript"></script>

    <script src="/js/jcarousellite_1.0.1c4.js" type="text/javascript"></script>

    <link href="/js/news.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        var jq = $.noConflict();
        jq(function () {
            jq("#newsNotice").jCarouselLite({
                horizontal: false,
                vertical: true,
                hoverPause: true,
                btnPrev: ".next",
                btnNext: " .previous",
                visible: 4,
                auto: 3000,
                speed: 800,
                width: 395
            });

        });
    </script>
    <div class="panel panel-default">
        <div class="panel-heading">
            <div class="panel-btns ">
                <asp:Image ID="Image1" runat="server" CssClass="btn btn-default dropdown-toggle" BorderColor="#575757" BorderWidth="0" />
            </div>
            <h4 class="panel-title">Profile</h4>
            <p>
                <asp:Label ID="LBLName" runat="server" Text=""></asp:Label></p>
        </div>
        <div class="panel-body" style="margin-top: -200px; width: 80%; float: right; color: #336699;">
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
                    <asp:Label runat="server" ID="lblRedirect"></asp:Label>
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
                        <p>

                             <div id="newsNotice" style="width: 450px!important;">
                                <span id="lblnotice">
                                    <asp:Label ID="lblnoticedays" runat="server" Text=""></asp:Label>

                                </span>
                            </div>
                        </p>

                    </div>

                   <%-- <div class="panel-heading">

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

                    </div>--%>
                </div>
                <!-- panel-body -->


            </form>

        </div>
        <!-- col-md-6 -->

        <div class="col-md-6">


            <div class="panel panel-default">
                <div class="panel-heading">

                    <h4 class="panel-title">My Teachers</h4>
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
                    <h4 class="panel-title">Events Calendar</h4>
                    <%--<p>This is an example of a form using a placeholder instead of label.</p>--%>
                </div>
                <form>
                    <div class="panel-body">
                        <div class="row row-pad-5">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>

                                    <asp:Calendar ID="Calendar1" runat="server" BackColor="#336699" BorderColor="#A1816A"
                                        CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="7pt"
                                        ForeColor="white" Height="310px" Width="450px" Font-Underline="False" NextMonthText="&gt;"
                                        PrevMonthText="&lt;" SelectedDate="08/25/2011 14:39:49" NextPrevFormat="ShortMonth">
                                        <DayHeaderStyle BackColor="#336699" Font-Bold="True" Font-Size="7pt" />
                                        <DayStyle Font-Underline="False" />
                                        <NextPrevStyle VerticalAlign="Bottom" Font-Underline="False" />
                                        <OtherMonthDayStyle ForeColor="#808080" Font-Underline="False" BackColor="#336699" />
                                        <SelectedDayStyle BackColor="#BFAF96" Font-Bold="True" ForeColor="White" />
                                        <SelectorStyle BackColor="#666666" Font-Underline="False" />
                                        <TitleStyle BackColor="#336699" BorderColor="Black" Font-Bold="True" />
                                        <TodayDayStyle BackColor="#336699" ForeColor="Black" />
                                        <WeekendDayStyle BackColor="#336699" />
                                    </asp:Calendar>
                                </ContentTemplate>
                            </asp:UpdatePanel>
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

                    <h4 class="panel-title">Teacher Birthday</h4>
                    <p>
                        <asp:Label ID="lblteachersbirthday" runat="server" Text=""></asp:Label>
                    </p>

                </div>
            </div>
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
     <div class="row">
        <div class="col-md-6">
            <div class="panel panel-default">
                <div class="panel-heading">

                    <h4 class="panel-title">Thoughts</h4>
                    <p>
                        <asp:Label ID="Lblthought" runat="server" Text=""></asp:Label>
                    </p>

                </div>
            </div>
        </div>
        
    </div>
    <!-- row -->

</asp:Content>

