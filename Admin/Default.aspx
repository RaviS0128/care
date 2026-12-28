<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Admin_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" Runat="Server">
    Dashboard
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" Runat="Server">

    <div class="d-grid d-kpis">
        <div class="d-card d-kpi"><div class="d-ic">🎓</div><div><small>Total Students</small><strong><%= TotalStudents.ToString("N0") %></strong></div></div>
        <div class="d-card d-kpi"><div class="d-ic">👩‍🏫</div><div><small>Teachers</small><strong><%= TotalTeachers.ToString("N0") %></strong></div></div>
        <div class="d-card d-kpi"><div class="d-ic">✅</div><div><small>Today's Attendance</small><strong><%= AttendancePct %>%</strong></div></div>
        <div class="d-card d-kpi"><div class="d-ic">📩</div><div><small>Pending Requests</small><strong><%= PendingRequests.ToString("N0") %></strong></div></div>
    </div>

    <div class="d-grid d-cols">
        <div class="d-card d-8"><h3>Attendance this week <span>Present vs Absent</span></h3><div class="d-chart"><canvas id="chWeek"></canvas></div></div>
        <div class="d-card d-4"><h3>Today's status</h3><div class="d-chart"><canvas id="chToday"></canvas></div></div>
        <div class="d-card d-6"><h3>Students by class</h3><div class="d-chart"><canvas id="chClass"></canvas></div></div>
        <div class="d-card d-6"><h3>Average exam score</h3><div class="d-chart"><canvas id="chExam"></canvas></div></div>

        <div class="d-card d-8">
            <h3>Quick links</h3>
            <ul class="d-list">
                <li><div><b>Leave applications</b><br /><small>Approve or reject pending leave</small></div><a class="d-tag" href="/Admin/Attandence/Leave-Application-List.aspx">Open</a></li>
                <li><div><b>New requests</b><br /><small>Student modification requests</small></div><a class="d-tag" href="/Admin/StudentDetails/New_Request.aspx?type=0">Open</a></li>
                <li><div><b>Verify photos</b><br /><small>Check newly uploaded student photos</small></div><a class="d-tag" href="/Admin/StudentDetails/Photo-Verify.aspx">Open</a></li>
                <li><div><b>Add notice</b><br /><small>Publish a news notice</small></div><a class="d-tag" href="/Admin/NewSaveNotices.aspx">Open</a></li>
            </ul>
        </div>
        <div class="d-card d-4">
            <h3>Quick actions</h3>
            <div class="d-quick">
                <a href="/Admin/StudentDetails/Student-Details.aspx">➕ Student</a>
                <a href="/Admin/Attandence/Attendence.aspx">✅ Attendance</a>
                <a href="/Admin/MessageDetails/Send-bulk-sms.aspx">💬 Send SMS</a>
                <a href="/Admin/MarksDetails/Marks-Entry.aspx">📝 Marks Entry</a>
            </div>
        </div>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/4.4.1/chart.umd.min.js"></script>
    <script>
        var D = <%= ChartJson %>;
        (function () {
            var css = getComputedStyle(document.documentElement);
            function c(n) { return css.getPropertyValue(n).trim(); }
            var a = c('--accent'), b = c('--accent2'), w = c('--warn'), grid = c('--line');
            Chart.defaults.color = c('--muted');
            Chart.defaults.font.family = '"Segoe UI",system-ui,sans-serif';
            var sc = { x: { grid: { display: false } }, y: { grid: { color: grid }, border: { display: false } } };
            var noLeg = { legend: { display: false } }, botLeg = { legend: { position: 'bottom' } };

            new Chart(document.getElementById('chWeek'), { type: 'line',
                data: { labels: D.week.labels, datasets: [
                    { label: 'Present', data: D.week.present, borderColor: a, backgroundColor: a + '22', fill: true, tension: .4 },
                    { label: 'Absent', data: D.week.absent, borderColor: w, tension: .4 }] },
                options: { maintainAspectRatio: false, scales: sc, plugins: botLeg } });

            new Chart(document.getElementById('chToday'), { type: 'doughnut',
                data: { labels: ['Present', 'Absent', 'On leave'], datasets: [{ data: D.today, backgroundColor: [a, w, b], borderWidth: 0 }] },
                options: { maintainAspectRatio: false, cutout: '70%', plugins: botLeg } });

            new Chart(document.getElementById('chClass'), { type: 'bar',
                data: { labels: D.cls.labels, datasets: [{ label: 'Students', data: D.cls.values, backgroundColor: b, borderRadius: 6 }] },
                options: { maintainAspectRatio: false, scales: sc, plugins: noLeg } });

            new Chart(document.getElementById('chExam'), { type: 'line',
                data: { labels: D.exam.labels, datasets: [{ label: 'Avg %', data: D.exam.values, borderColor: b, backgroundColor: b, pointRadius: 5, tension: .3 }] },
                options: { maintainAspectRatio: false, scales: sc, plugins: noLeg } });
        })();
    </script>
</asp:Content>
