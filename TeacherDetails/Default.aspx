<%@ Page Title="" Language="VB" MasterPageFile="~/TeacherDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="TeacherDetails_Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Dashboard
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" Runat="Server">
    <div id="tooltip"></div>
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

    <%-- ===== Hero ===== --%>
    <div class="pd-hero">
        <div class="pd-photo"><asp:Image ID="Image1" runat="server" alt="" /></div>
        <div class="pd-who">
            <div class="pd-hi">Welcome back, teacher</div>
            <h2><asp:Label ID="LBLName" runat="server" Text=""></asp:Label></h2>
            <div class="pd-more"><asp:Label runat="server" ID="lblRedirect"></asp:Label></div>
        </div>
    </div>

    <%-- ===== Teacher information ===== --%>
    <div class="pd-info">
        <div class="pd-i"><i>📞</i><div><small>Contact No.</small><b><asp:Label ID="lblcontactno" runat="server" Text=""></asp:Label></b></div></div>
        <div class="pd-i"><i>🎂</i><div><small>Date of Birth</small><b><asp:Label ID="lblDOB" runat="server" Text=""></asp:Label></b></div></div>
        <div class="pd-i wide"><i>🏠</i><div><small>Address</small><b><asp:Label ID="lbladdress" runat="server" Text=""></asp:Label></b></div></div>
    </div>

    <%-- ===== Quick access ===== --%>
    <div class="pd-h">Quick access</div>
    <div class="pd-q">
        <a href="/TeacherDetails/Attendence.aspx" style="--c1:#10b981;--c2:#047857"><i>✅</i><b>Add Attendance</b></a>
        <a href="/TeacherDetails/Marks-Entry.aspx" style="--c1:#6366f1;--c2:#4338ca"><i>📝</i><b>Add Marks</b></a>
        <a href="/TeacherDetails/Assignments.aspx" style="--c1:#0ea5e9;--c2:#1d4ed8"><i>📚</i><b>Assignments</b></a>
        <a href="/TeacherDetails/Add-Syllabus.aspx" style="--c1:#ec4899;--c2:#9d174d"><i>📘</i><b>Add Syllabus</b></a>
        <a href="/TeacherDetails/TimeTable-for-Teacher.aspx" style="--c1:#8b5cf6;--c2:#5b21b6"><i>🗓️</i><b>Time Table</b></a>
        <a href="/TeacherDetails/Send-Sms.aspx" style="--c1:#f59e0b;--c2:#b45309"><i>📲</i><b>Send SMS</b></a>
        <a href="/TeacherDetails/Send-Message.aspx" style="--c1:#f97316;--c2:#c2410c"><i>💬</i><b>Messages</b></a>
        <a href="/TeacherDetails/Reporting.aspx" style="--c1:#14b8a6;--c2:#0f766e"><i>📓</i><b>Teachers Diary</b></a>
    </div>

    <%-- ===== News, thoughts, birthdays ===== --%>
    <div class="d-grid d-cols">
        <div class="d-card d-8">
            <h3>News Notice <span>Latest from school</span></h3>
            <div class="pd-news">
                <div id="newsNotice"><span id="lblnotice"><asp:Label ID="lblnoticedays" runat="server" Text=""></asp:Label></span></div>
            </div>
        </div>
        <div class="d-4 pd-stack">
            <div class="d-card">
                <h3>Thoughts <span>💡</span></h3>
                <div class="pd-quote"><asp:Label ID="Lblthought" runat="server" Text=""></asp:Label></div>
            </div>
            <div class="d-card">
                <h3>Teacher Birthday <span>🎉</span></h3>
                <div class="pd-gen"><asp:Label ID="lblteachersbirthday" runat="server" Text=""></asp:Label></div>
            </div>
        </div>
    </div>

    <%-- ===== Calendar, teachers, IT executive ===== --%>
    <div class="d-grid d-cols">
        <div class="d-card d-4">
            <h3>Events Calendar <span>📅</span></h3>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <asp:Calendar ID="Calendar1" runat="server" CssClass="pd-cal" BackColor="#172033" BorderColor="#26324B" BorderWidth="1px"
                        CellPadding="4" DayNameFormat="Shortest" Font-Names="Segoe UI" Font-Size="9pt" ForeColor="#E6ECF8" Width="100%"
                        Font-Underline="False" NextMonthText="&gt;" PrevMonthText="&lt;" SelectedDate="08/25/2011 14:39:49" NextPrevFormat="ShortMonth">
                        <DayHeaderStyle BackColor="#1D2940" ForeColor="#8793B0" Font-Bold="True" Font-Size="8pt" />
                        <DayStyle Font-Underline="False" />
                        <NextPrevStyle VerticalAlign="Bottom" Font-Underline="False" ForeColor="#2DD4A7" Font-Bold="True" />
                        <OtherMonthDayStyle ForeColor="#5B6785" Font-Underline="False" BackColor="#172033" />
                        <SelectedDayStyle BackColor="#2DD4A7" Font-Bold="True" ForeColor="#06251D" />
                        <SelectorStyle BackColor="#1D2940" Font-Underline="False" />
                        <TitleStyle BackColor="#172033" BorderColor="#26324B" Font-Bold="True" ForeColor="#FFFFFF" Font-Size="10pt" />
                        <TodayDayStyle BackColor="#12342F" ForeColor="#2DD4A7" Font-Bold="True" />
                        <WeekendDayStyle BackColor="#172033" ForeColor="#F87171" />
                    </asp:Calendar>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="d-card d-4">
            <h3>My Teachers <span>👩‍🏫</span></h3>
            <div class="pd-scroll pd-gen"><asp:Label ID="LBLTeachers" runat="server" Text=""></asp:Label></div>
        </div>
        <div class="d-card d-4">
            <h3>IT Executive <span>💻</span></h3>
            <div class="pd-scroll pd-gen"><asp:Label ID="lblITExecutive" runat="server" Text=""></asp:Label></div>
        </div>
    </div>

    <%-- ===== Students of a class ===== --%>
    <div class="d-card">
        <h3>Students <span>Select a class</span></h3>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:DropDownList ID="LStClass" runat="server" AutoPostBack="true" class="form-control" style="max-width:320px;margin-bottom:10px"> </asp:DropDownList>
                <div class="pd-scroll pd-gen"><asp:Label ID="LBLStudents" runat="server" Text=""></asp:Label></div>
            </ContentTemplate>
            <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="LStClass" EventName="SelectedIndexChanged" />
                </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
