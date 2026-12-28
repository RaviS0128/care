Imports System.Collections.Generic
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Script.Serialization

Partial Class Admin_Default
    Inherits System.Web.UI.Page
    ' ============================ SETTINGS ============================

    ' True = Demo Data
    ' False = Database Data
    Private Const UseDemoData As Boolean = True

    ' web.config connection string name
    Private Const ConnName As String = "netcare"

    ' ==================================================================

    Protected TotalStudents As Integer
    Protected TotalTeachers As Integer
    Protected PendingRequests As Integer

    Protected AttendancePct As String = "0"
    Protected ChartJson As String = "{}"

    Private present As Integer
    Private absent As Integer
    Private onLeave As Integer

    Private weekLabels As New List(Of String)()
    Private clsLabels As New List(Of String)()
    Private examLabels As New List(Of String)()

    Private weekPresent As New List(Of Integer)()
    Private weekAbsent As New List(Of Integer)()
    Private clsValues As New List(Of Integer)()
    Private examValues As New List(Of Integer)()

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then

            If UseDemoData Then
                LoadDemo()
            Else
                LoadFromDb()
            End If

            ' Attendance Percentage
            Dim total As Integer = present + absent + onLeave

            If total > 0 Then
                AttendancePct = (present * 100.0 / total).ToString("0.0")
            End If

            ' ================= CHART DATA =================

            Dim data As New Dictionary(Of String, Object)()

            ' WEEK DATA
            Dim weekData As New Dictionary(Of String, Object)()

            weekData.Add("labels", weekLabels)
            weekData.Add("present", weekPresent)
            weekData.Add("absent", weekAbsent)

            data.Add("week", weekData)

            ' TODAY DATA
            data.Add("today", New Integer() {present, absent, onLeave})

            ' CLASS DATA
            Dim clsData As New Dictionary(Of String, Object)()

            clsData.Add("labels", clsLabels)
            clsData.Add("values", clsValues)

            data.Add("cls", clsData)

            ' EXAM DATA
            Dim examData As New Dictionary(Of String, Object)()

            examData.Add("labels", examLabels)
            examData.Add("values", examValues)

            data.Add("exam", examData)

            ' Convert to JSON
            Dim serializer As New JavaScriptSerializer()

            ChartJson = serializer.Serialize(data)

        End If

    End Sub

    Private Sub LoadDemo()

        TotalStudents = 1248
        TotalTeachers = 64
        PendingRequests = 18

        present = 1176
        absent = 48
        onLeave = 24

        ' WEEK LABELS
        weekLabels.Add("Mon")
        weekLabels.Add("Tue")
        weekLabels.Add("Wed")
        weekLabels.Add("Thu")
        weekLabels.Add("Fri")
        weekLabels.Add("Sat")

        ' WEEK PRESENT
        weekPresent.Add(1170)
        weekPresent.Add(1182)
        weekPresent.Add(1155)
        weekPresent.Add(1190)
        weekPresent.Add(1176)
        weekPresent.Add(1120)

        ' WEEK ABSENT
        weekAbsent.Add(78)
        weekAbsent.Add(66)
        weekAbsent.Add(93)
        weekAbsent.Add(58)
        weekAbsent.Add(72)
        weekAbsent.Add(128)

        ' CLASS LABELS
        clsLabels.Add("1")
        clsLabels.Add("2")
        clsLabels.Add("3")
        clsLabels.Add("4")
        clsLabels.Add("5")
        clsLabels.Add("6")
        clsLabels.Add("7")
        clsLabels.Add("8")
        clsLabels.Add("9")
        clsLabels.Add("10")

        ' CLASS VALUES
        clsValues.Add(110)
        clsValues.Add(118)
        clsValues.Add(124)
        clsValues.Add(130)
        clsValues.Add(126)
        clsValues.Add(121)
        clsValues.Add(128)
        clsValues.Add(134)
        clsValues.Add(129)
        clsValues.Add(128)

        ' EXAM LABELS
        examLabels.Add("UT1")
        examLabels.Add("UT2")
        examLabels.Add("Term 1")
        examLabels.Add("UT3")
        examLabels.Add("UT4")
        examLabels.Add("Term 2")

        ' EXAM VALUES
        examValues.Add(68)
        examValues.Add(71)
        examValues.Add(74)
        examValues.Add(72)
        examValues.Add(77)
        examValues.Add(81)

    End Sub


    ' ---------------------------------------------------------------
    ' !! Neeche ke table / column naam SAMPLE hain. Apne database ke
    ' !! hisaab se badliye, phir UseDemoData = False kar dijiye.
    ' ---------------------------------------------------------------

    Private Sub LoadFromDb()

        TotalStudents = Scalar("SELECT COUNT(*) FROM StudentDetails")

        TotalTeachers = Scalar("SELECT COUNT(*) FROM Teachers")

        PendingRequests = Scalar("SELECT COUNT(*) FROM Leave_Application WHERE Status = 'Pending'")

        ' TODAY ATTENDANCE

        present = Scalar("SELECT COUNT(*) FROM Attendance WHERE CAST(AttDate AS date) = CAST(GETDATE() AS date) AND Status = 'P'")

        absent = Scalar("SELECT COUNT(*) FROM Attendance WHERE CAST(AttDate AS date) = CAST(GETDATE() AS date) AND Status = 'A'")

        onLeave = Scalar("SELECT COUNT(*) FROM Attendance WHERE CAST(AttDate AS date) = CAST(GETDATE() AS date) AND Status = 'L'")

        ' LAST 6 DAYS ATTENDANCE

        Dim dtWeek As DataTable

        dtWeek = Rows("SELECT TOP 6 LEFT(DATENAME(weekday, CAST(AttDate AS date)), 3) AS DayName, SUM(CASE WHEN Status='P' THEN 1 ELSE 0 END) AS PresentCount, SUM(CASE WHEN Status='A' THEN 1 ELSE 0 END) AS AbsentCount FROM Attendance GROUP BY CAST(AttDate AS date) ORDER BY CAST(AttDate AS date) DESC")

        For Each r As DataRow In dtWeek.Rows

            weekLabels.Insert(0, r("DayName").ToString())
            weekPresent.Insert(0, Convert.ToInt32(r("PresentCount")))
            weekAbsent.Insert(0, Convert.ToInt32(r("AbsentCount")))

        Next

        ' CLASS WISE STUDENTS

        Dim dtClass As DataTable

        dtClass = Rows("SELECT ClassName, COUNT(*) AS Total FROM Student_Details GROUP BY ClassName ORDER BY ClassName")

        For Each r As DataRow In dtClass.Rows

            clsLabels.Add(r("ClassName").ToString())
            clsValues.Add(Convert.ToInt32(r("Total")))

        Next

        ' EXAM AVERAGE

        Dim dtExam As DataTable

        dtExam = Rows("SELECT TOP 6 ExamName, CAST(AVG(Percentage) AS int) AS AveragePercentage FROM Marks GROUP BY ExamName ORDER BY MIN(ExamDate)")

        For Each r As DataRow In dtExam.Rows

            examLabels.Add(r("ExamName").ToString())
            examValues.Add(Convert.ToInt32(r("AveragePercentage")))

        Next

    End Sub



    Private Function Scalar(ByVal sql As String) As Integer

        Dim cn As New SqlConnection(ConfigurationManager.ConnectionStrings("netcare").ConnectionString)

        Using cn

            Dim cmd As New SqlCommand(sql, cn)

            Using cmd

                cn.Open()

                Dim o As Object = cmd.ExecuteScalar()

                If o Is Nothing OrElse IsDBNull(o) Then
                    Return 0
                End If

                Return Convert.ToInt32(o)

            End Using

        End Using

    End Function



    Private Function Rows(ByVal sql As String) As DataTable

        Dim dt As New DataTable()

        Dim cn As New SqlConnection(ConfigurationManager.ConnectionStrings("netcare").ConnectionString)

        Using cn

            Dim da As New SqlDataAdapter(sql, cn)

            Using da

                da.Fill(dt)

            End Using

        End Using

        Return dt

    End Function


End Class
