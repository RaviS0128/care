Imports System.Data
Partial Class TeacherDetails_Default
    Inherits System.Web.UI.Page
    Dim dtcalendar As DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            Dim YrId, TeacherId As Integer
            Dim Student_login As String = ""
            Try
                GetAllTeachers()
                GetNewSNotice()
                GetTeacher_details()
                YrId = obj.GetActiveAcadmicYear
                TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
                If IsPostBack <> True Then
                    obj.CreateTeacherList_ForTeachers(LBLTeachers, User.Identity.Name)
                    obj.CreateTeacherList_ForFacilitator(lblITExecutive, User.Identity.Name)
                    obj.GetDataInDropDown_label(LStClass, "SELECT distinct (ClassId), Class FROM TeacherClass where  TeacherID=" & TeacherId & " AND (Yrid = " & YrId & ") order by ClassId", "CLass", "ClassId", "All")
                    If LStClass.Items.Count > 1 Then
                        LStClass.SelectedIndex = 1
                        obj.CreateStudentlist_forTeacher(TeacherId, LBLStudents, YrId, LStClass.SelectedValue)
                    End If


                End If
            Catch ex As Exception

            End Try
            obj.FireQuery("Update Users_Roles_and_Passwords set LastLoginDate='" & DateAndTime.Now & "' where  UserName ='" & User.Identity.Name & "'")

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try

    End Sub
    Public Sub GetAllTeachers()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon
            Dim sqlquery As String
            sqlquery = "SELECT     *, CAST(DAY(Dob) AS VARCHAR(2)) + ' ' + DATENAME(MM, Dob) AS date1, DATEPART(month, Dob) AS PMM, DAY(Dob) AS PDD"
            sqlquery += " FROM  Teachers WHERE     (DATEPART(dayofyear, Dob) BETWEEN DATEPART(dayofyear, GETDATE()) AND DATEPART(dayofyear, DATEADD(day, 15, GETDATE())))  and Active=1 "
            sqlquery += " ORDER BY PMM, PDD"
            Dreader = obj.FatchDataFromTable(sqlquery)

            Dreader.Close()
            Dreader = Nothing
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub LStClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LStClass.SelectedIndexChanged
        Try

            Dim obj As New clsCommon()
            Dim YrId, TeacherId As Integer
            Dim Student_login As String = ""
            YrId = obj.GetActiveAcadmicYear
            TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
            If LStClass.SelectedIndex = 0 Then
                obj.CreateStudentlist_forTeacher(TeacherId, LBLStudents, YrId, 0)
            Else
                obj.CreateStudentlist_forTeacher(TeacherId, LBLStudents, YrId, LStClass.SelectedValue)
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTeacher_details()
        Try
            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon
            Dreader = obj.FatchDataFromTable("Select * from Teachers Where LoginId='" & Page.User.Identity.Name & "'")
            While Dreader.Read()

                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StdImages/" & Dreader("Photo")

                End If

                If IsDBNull(Dreader("Name")) = False Then
                    LBLName.Text = Dreader("Name")

                End If
                If IsDBNull(Dreader("Dob")) = False Then
                    lblDOB.Text = CDate(Dreader("Dob")).ToString("dd-MMM-yyyy")
                End If
                If IsDBNull(Dreader("Address")) = False Then
                    lbladdress.Text = Dreader("Address")
                End If

                If IsDBNull(Dreader("Mobile")) = False Then
                    lblcontactno.Text = Dreader("Mobile")
                End If
                lblRedirect.Text = " <a href='My-Profile.aspx?Id=" & Page.User.Identity.Name & "' style='text-decoration:none;font-weight: bold; color: #4F5458; float:right;'>Read More </a>"

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetNewSNotice()
        Try
            Dim obj As New Notice
            Dim dt As DataTable
            dt = obj.GetAllNewsNotice()
            Dim row As DataRow
            lblnoticedays.Text = "<ul>"
            For Each row In dt.Rows
                Dim datadat As String
                datadat = Convert.ToString(row("Updatedate").ToString())
                If datadat >= DateTime.Now.AddDays(-5) Then
                    If (row("NoticeType").ToString() = "") Then
                        lblnoticedays.Text += "<li>"
                        lblnoticedays.Text += "<div class='newsnotice'>"
                        lblnoticedays.Text += "<img src='/images/new.png' /><span ><b style='font-size: 10px; margin-left: 0px;'>" & Convert.ToDateTime(row("Updatedate")).Day.ToString() & "<sup>" & datetimeformate(row("Updatedate")) & " </sup></b></span><span><b class='months' style='margin-left:0px; color:#c53721;'>" & Convert.ToDateTime(row("Updatedate")).Date.ToString("MMMM") & "</b></span>,<span><b class='year11'> " & Convert.ToDateTime(row("Updatedate")).Date.ToString("yyyy") & "</b></span>"
                        lblnoticedays.Text += "</div><div class='news-right'>" & obj.wordwrap(row("Nheading"), 80) & ""
                        lblnoticedays.Text += " </div><div style='float:right; margin-top:-4px; margin-right:10px;'><a href='/TeacherDetails/View.aspx?News_Id=" & row("News_Id") & "' style='verticle-align:center;font-size:11px;text-decoration:none; color:black;'class='read-news' target ='_parent'>&nbsp;ReadMore</a></div>"
                        lblnoticedays.Text += "</li>"
                    Else
                        lblnoticedays.Text += "<li>"
                        lblnoticedays.Text += "<div class='newsnotice'>"
                        lblnoticedays.Text += "<img src='/images/new.png' /><span> <b style='font-size: 10px; margin-left: 0px;'>" & Convert.ToDateTime(row("Updatedate")).Day.ToString() & "<sup>" & datetimeformate(row("Updatedate")) & " </sup></b></span><b class='months' style='color:#c53721; margin-left:0px;'>" & Convert.ToDateTime(row("Updatedate")).Date.ToString("MMMM") & "</b>,<b class='year11'>" & Convert.ToDateTime(row("Updatedate")).Date.ToString("yyyy") & "</b>"
                        lblnoticedays.Text += "</div><div class='news-right'>" & obj.wordwrap(row("Nheading"), 80) & ""
                        lblnoticedays.Text += " </div><div style='float:right; margin-top:-4px; margin-right:10px;'><a href='/Download.aspx?file=" & row("NoticeType") & "' style='verticle-align:center;font-size:11px;text-decoration:none; color:black;' class='read-news' target ='_parent'>&nbsp;Download</a></div>"
                        lblnoticedays.Text += "</li>"
                    End If
                Else
                    If (row("NoticeType").ToString() = "") Then
                        lblnoticedays.Text += "<li>"
                        lblnoticedays.Text += "<div class='newsnotice'>"
                        lblnoticedays.Text += "<span><b style='font-size: 15px;margin-left: 0px;'>" & Convert.ToDateTime(row("Updatedate")).Day.ToString() & "<sup>" & datetimeformate(row("Updatedate")) & " </sup></b></span><span><b class='months' style='color:#c53721; margin-left:0px;'>" & Convert.ToDateTime(row("Updatedate")).Date.ToString("MMMM") & "</b></span><span><b class='year11'> " & Convert.ToDateTime(row("Updatedate")).Date.ToString("yyyy") & "</b></span>"
                        lblnoticedays.Text += "</div><div class='news-right'>" & obj.wordwrap(row("Nheading"), 80) & ""
                        lblnoticedays.Text += " </div><div style='float:right; margin-top:-4px; margin-right:10px;'><a href='/TeacherDetails/View.aspx?News_Id=" & row("News_Id") & "' style='verticle-align:center;font-size:11px;text-decoration:none; color:black; 'class='read-news' target ='_parent'>&nbsp;ReadMore</a></div>"
                        lblnoticedays.Text += "</li>"
                    Else
                        lblnoticedays.Text += "<li>"
                        lblnoticedays.Text += "<div class='newsnotice'>"
                        lblnoticedays.Text += "<span><b style='font-size: 15px;margin-left: 0px;'>" & Convert.ToDateTime(row("Updatedate")).Day.ToString() & "<sup>" & datetimeformate(row("Updatedate")) & " </sup></b></span><b class='months' style='color:#c53721; margin-left:0px;'>" & Convert.ToDateTime(row("Updatedate")).Date.ToString("MMMM") & "</b>,<span><b class='year11'>" & Convert.ToDateTime(row("Updatedate")).Date.ToString("yyyy") & "</b></span>"
                        lblnoticedays.Text += "</div><div class='news-right'>" & obj.wordwrap(row("Nheading"), 80) & ""
                        lblnoticedays.Text += " </div><div style='float:right; margin-top:-4px; margin-right:10px;'><a href='/Download.aspx?file=" & row("NoticeType") & "' style='verticle-align:center;font-size:11px;text-decoration:none; color:black; 'class='read-news' target ='_parent'>&nbsp;Download</a></div>"
                        lblnoticedays.Text += "</li>"
                    End If
                End If

            Next
            lblnoticedays.Text += "</ul>"
        Catch ex As Exception
        End Try
    End Sub
    Public Function datetimeformate(ByVal dd As DateTime) As String

        If dd.Date.Day = 1 Or dd.Date.Day = 21 Or dd.Date.Day = 31 Then
            Return "st"
        Else
            If dd.Date.Day = 2 Or dd.Date.Day = 22 Then
                Return "nd"
            Else
                If dd.Date.Day = 3 Or dd.Date.Day = 23 Then
                    Return "rd"
                Else
                    Return "th"
                End If
            End If
        End If
    End Function

    Protected Sub Calendar1_DayRender(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DayRenderEventArgs) Handles Calendar1.DayRender
        Try

            Dim nextday As DateTime
            e.Cell.ToolTip = ""
            Dim hl As HyperLink
            Dim obj As New clsCommon
            dtcalendar = obj.GetDataFromTable_1("select * from Activity")
            obj.CloseConnection()
            obj = Nothing
            e.Cell.Attributes("Title") = Nothing

            For Each dr As DataRow In dtcalendar.Rows
                nextday = CType(dr("date"), DateTime)
                If nextday = e.Day.Date Then
                    If nextday >= e.Day.Date Then
                        Dim dt As DateTime = CType(dr("date"), DateTime)
                        Dim str As String = "ddrivetip( '" + "<span style=font-size:14px>Date :" + dt.Date.ToString("dd-MM-yyyy") + "</span>" + "<br />" + "Day : " + CType(dr("date"), DateTime).DayOfWeek.ToString() + "<br />" + "Event : " + dr("Event") + "','#fff','190')"
                        hl = New HyperLink
                        hl.Text = CType(e.Day.Date.Day, String)

                        e.Cell.Text = ""
                        e.Cell.BackColor = System.Drawing.Color.Blue
                        e.Cell.ForeColor = System.Drawing.Color.White
                        e.Cell.BorderWidth = 1
                        e.Cell.BorderColor = Drawing.Color.DarkGray
                        hl.ForeColor = System.Drawing.Color.Black
                        hl.Attributes("onmouseover") = str
                        hl.Attributes("onMouseout") = "hideddrivetip()"
                        e.Cell.Controls.Add(hl)


                    End If

                End If
            Next

        Catch ex As Exception

        End Try
    End Sub
End Class
