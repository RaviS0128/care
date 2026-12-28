Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_Default
    Inherits System.Web.UI.Page
    Dim dtcalendar As DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            Dim YrId, Classid As Integer
            Dim Student_login As String = ""
            Try
                YrId = obj.GetActiveAcadmicYear

                Classid = obj.GetStudentField_ofStudent_FromParent("StClass", User.Identity.Name, YrId)
                Student_login = obj.GetStudentField_ofStudent_FromParent("STLoginId", User.Identity.Name, YrId)
                GetStudent_details()
                If IsPostBack <> True Then
                    obj.GetThoughtRandom(Lblthought)

                    'LBLActivity.Text = obj.GetUpcomingActivitiesStudents(YrId, Classid)
                    'LBLQuestion.Text = obj.GetLatestQuestion
                    obj.CreateMyTeacherList(Classid, LBLTeachers, YrId, 1)
                    obj.CreateCLassMateList(Classid, LBLStudents, YrId, Student_login)
                    GetNewSNotice()
                End If
            Catch ex As Exception

            End Try
            obj.FireQuery("Update Users_Roles_and_Passwords set LastLoginDate='" & DateAndTime.Now & "' where  UserName ='" & User.Identity.Name & "'")

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetStudent_details()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where ParentUser='" & User.Identity.Name & "' and Yrid=" & YrId)
            While Dreader.Read()
                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StdImages/" & Dreader("Photo")

                End If

                If IsDBNull(Dreader("StName")) = False Then
                    LBLName.Text = Dreader("StName")


                End If
                If IsDBNull(Dreader("Class")) = False Then
                    lblClass.Text = Dreader("CLass")

                End If


                If IsDBNull(Dreader("DDOB")) = False Then
                    lblDOB.Text = Dreader("DDOB")
                End If
                If IsDBNull(Dreader("StAddrres")) = False Then
                    lblAddress.Text = Dreader("StAddrres")
                End If
                If IsDBNull(Dreader("FatherName")) = False Then
                    lblFather.Text = Dreader("FatherName")
                End If
                If IsDBNull(Dreader("MotherName")) = False Then
                    lblMother.Text = Dreader("MotherName")
                End If
                If IsDBNull(Dreader("ContactMob")) = False Then
                    lblMob.Text = Dreader("ContactMob")
                End If
                '---------
                If IsDBNull(Dreader("AdmissionNo")) = False Then
                    lblAdno.Text = Dreader("AdmissionNo")
                End If
                If IsDBNull(Dreader("StDOAd1")) = False Then
                    lblDOad.Text = Dreader("StDOAd1")
                End If

                lblredirect.Text = " <a href='Profile.aspx?Id=" & User.Identity.Name & "' style='text-decoration:none; padding:3px; color: #4F5458; float:right;'>Read More</a>"

            End While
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
            sqlquery += " FROM  Teachers WHERE     (DATEPART(dayofyear, Dob) BETWEEN DATEPART(dayofyear, GETDATE()) AND DATEPART(dayofyear, DATEADD(day, 15, GETDATE())))  and Active=1  "
            sqlquery += " and active=1 ORDER BY PMM, PDD"
            Dreader = obj.FatchDataFromTable(sqlquery)

            Dreader = Nothing
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DropDownList1.SelectedIndexChanged
        Try
            Dim obj As New clsCommon
            Dim YrId, Classid As Integer
            YrId = obj.GetActiveAcadmicYear
            Classid = obj.GetStudentField_ofStudent_FromParent("StClass", User.Identity.Name, YrId)
            If DropDownList1.SelectedIndex = 0 Then
                obj.CreateMyTeacherList(Classid, LBLTeachers, YrId, 1)
            Else
                obj.CreateMyTeacherList(Classid, LBLTeachers, YrId, 2)
            End If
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
                        lblnoticedays.Text += " </div><div style='float:right; margin-top:-4px; margin-right:10px;'><a href='/ParentDetails/View.aspx?News_Id=" & row("News_Id") & "' style='verticle-align:center;font-size:11px;text-decoration:none; color:black;'class='read-news' target ='_parent'>&nbsp;ReadMore</a></div>"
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
                        lblnoticedays.Text += " </div><div style='float:right; margin-top:-4px; margin-right:10px;'><a href='/ParentDetails/View.aspx?News_Id=" & row("News_Id") & "' style='verticle-align:center;font-size:11px;text-decoration:none; color:black; 'class='read-news' target ='_parent'>&nbsp;ReadMore</a></div>"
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
