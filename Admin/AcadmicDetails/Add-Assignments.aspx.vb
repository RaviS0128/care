Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls
Imports System.Net.Mail
Imports System.IO
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System
Imports System.Web
Imports System.Configuration
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls.WebParts
Imports System.Net

Partial Class Admin_AcadmicDetails_Add_Assignments
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Dim fileExt As String
    Dim fileName As String    ' used to store the file extension (saves finding it mulitple times)
    Dim fileFld As HttpPostedFile   ' used to grab the file upload from the form
    Public Const upload_max_size As Integer = 5000
    Public Sub GetAllSender()
        Try

            Dim obj As New clsCommon()
            Dim Yrid As Integer
            Yrid = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstTeacher, "Select SId,(FirstName +' '+ LastName)as PName FROM Teachers order by FirstName", "PName", "SId")

            'obj.GetDataInDropDown(LstClass, "SELECT Subject_Class_Teacher_Relation.CLassID,(Class_Name +' '+ Section) as Class  FROM Subject_Class_Teacher_Relation INNER JOIN Class ON Subject_Class_Teacher_Relation.CLassID = Class.CLassID and Subject_Class_Teacher_Relation.Yrid = Class.YrId where TeacherId=" & SId & "order by slno", "Class", "CLassID")
            'obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName as SubjectName ,Subject_Class_Teacher_Relation.SubjectId as SubjectId  FROM Subject_Class_Teacher_Relation INNER JOIN Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId where Yrid=& Yrid & " and ClassId=" & SId & " and TeacherId=" & SId &" " "SubjectName", "SubjectId")

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then

                Application("Mode") = 0
                TxtDate.Text = Date.Today.ToString("dd-MMM-yyyy")
                GetAllSender()

                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1
                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then

                    obj.FireQuery("Delete from Assignment where assignId=" & Request.QueryString("Delete"))

                End If
                GetDataInRepeater()



            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from Assignment Where assignId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()
                If IsDBNull(Dreader("assignId")) = False Then
                    Lblid.Text = Dreader("assignId")
                End If
                If IsDBNull(Dreader("assignmentby")) = False Then
                    LstTeacher.SelectedValue = Dreader("assignmentby")
                    'GetAssignedClass(LstTeacher.SelectedValue)
                End If
                If IsDBNull(Dreader("classId")) = False Then
                    LstClass.SelectedValue = Dreader("classId")
                    ' GetAssignedSubjects(LstTeacher.SelectedValue, LstClass.SelectedValue)
                End If
                If IsDBNull(Dreader("SubjectId")) = False Then
                    LstSubject.SelectedValue = (Dreader("SubjectId"))
                End If
                If IsDBNull(Dreader("Date")) = False Then
                    TxtDate.Text = Dreader("Date")
                End If
                If IsDBNull(Dreader("Title")) = False Then
                    TxtTitle.Text = Dreader("Title")
                End If
                If IsDBNull(Dreader("Assignment")) = False Then
                    txtThought.Text = Dreader("Assignment")
                End If
                If IsDBNull(Dreader("Isnew")) = False Then
                    If Val(Dreader("Isnew")) = 1 Then
                        CHKShowAlert.Checked = True
                    Else
                        CHKShowAlert.Checked = False
                    End If
                End If
                If IsDBNull(Dreader("AssignmentFile")) = False Then
                    LBLFileName.Text = Dreader("AssignmentFile")
                End If

            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 100
            Dim NoOfCounter As Integer = 6
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetAssignments(YrId)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = NoOFRows
            Dim curPage As Integer
            If Not IsNothing(Request.QueryString("Page")) Then
                curPage = Convert.ToInt32(Request.QueryString("Page"))
                pageNo = curPage
            Else
                curPage = 1
                pageNo = 1
            End If
            PDSource.CurrentPageIndex = curPage - 1
            TotalRec.Text = " <i>Total Records: " & IDSett.Tables(0).Rows.Count & "</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub
  

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try
            Upload()
        Catch ex As Exception

        End Try

    End Sub

 
    Sub Upload()
        Dim curPage As Integer
        Randomize() ' used to help the cache-busting on the preview images

        If LCase(Request.ServerVariables("REQUEST_METHOD")) = "post" Then
            fileFld = Request.Files(0)  ' get the first file uploaded from the form (note:- you can use this to itterate through more than one image)
            If fileFld.ContentLength > upload_max_size * 1024 Then
                LblMsg.Text = "Sorry, the File must be less than " & upload_max_size & "Kb"
            ElseIf fileFld.ContentLength = 0 Then
                SaveToTable(LBLFileName.Text)
                Response.Redirect("Add-Assignments.aspx")

            Else
                Try
                    fileExt = System.IO.Path.GetExtension(fileFld.FileName).ToLower()
                    fileName = System.IO.Path.GetFileNameWithoutExtension(fileFld.FileName).ToLower()

                    fileName = "Assignments_"
                    fileName = fileName & Date.Now.Month
                    fileName = fileName & Date.Now.Day
                    fileName = fileName & Date.Now.Hour
                    fileName = fileName & Date.Now.Minute
                    fileName = fileName & Date.Now.Second
                    fileName = fileName & Date.Now.Millisecond
                    fileName = fileName & fileExt
                    LblMsg.Text = fileName
                    FUForDownload.SaveAs(Server.MapPath("~/DownLoadData/" & fileName))
                    SaveToTable(fileName)
                    If Not IsNothing(Request.QueryString("Page")) Then
                        curPage = Convert.ToInt32(Request.QueryString("Page"))
                        Response.Redirect("Add-Assignments.aspx?Page=" & curPage)
                    Else
                        Response.Redirect("Add-Assignments.aspx?Page=1")
                    End If
                Catch ex As Exception
                    LblMsg.Text = "Sorry, there was a problem saving the File.<br>" & ex.ToString
                End Try

            End If


        End If
    End Sub


    Public Sub SaveToTable(ByVal Filename As String)
        Dim obj As New clsCommon()
        Dim client As New clsSmsCommon
        Dim usernm, password As String

        Dim StrInsert As String
        Dim A As Integer
        Dim Aid As Integer
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        If CHKShowAlert.Checked = True Then
            A = 1
        Else
            A = 0
        End If
        If Application("Mode") = 0 Then
            LblMsg.Text = ""
            Aid = obj.GetMaxID("Assignment", "assignId")
            Lblid.Text = Aid
            StrInsert = "insert into Assignment(YrId,assignId, assignmentby, classId, SubjectId, Date, Title, Assignment,Isnew,AssignmentFile )" & _
           " Values(" & YrId & "," & Aid & "," & LstTeacher.SelectedValue & "," & LstClass.SelectedValue & "," & LstSubject.SelectedValue & ",'" & TxtDate.Text & "','" & obj.ClearUpperQMark(TxtTitle.Text) & "','" & obj.ClearUpperQMark(txtThought.Text) & "'," & A & ",'" & Filename & "')"

            SendAssignmentMailforAllStudent(YrId, LstClass.SelectedValue)
            SendMessage()
        ElseIf Application("Mode") = 1 Then
            If Lblid.Text = "" Then
                LblMsg.Text = "Nothing to Change"
                Exit Sub
            End If
            StrInsert = "update Assignment set assignmentby=" & LstTeacher.SelectedValue & ",classId=" & LstClass.SelectedValue & ",SubjectId=" & LstSubject.SelectedValue & ",Date='" & TxtDate.Text & "',Title='" & obj.ClearUpperQMark(TxtTitle.Text) & "',Assignment='" & obj.ClearUpperQMark(txtThought.Text) & "', Isnew=" & A
            StrInsert = StrInsert + " Where assignId=" & Val(Lblid.Text)
        End If
        Try
            obj.FireQuery(StrInsert)

        Catch ex As Exception
            LblMsg.Text = ex.ToString & "<br>" & StrInsert
        End Try

    End Sub

    Public Sub SendMessage()
        Try
            Dim obj As New clsCommon()
            Dim ds As New DataSet
            Dim intClassId As Integer
            Dim strurl As String
            Dim YrId As Integer
            Dim JobNo As String
            YrId = obj.GetActiveAcadmicYear
            Dim objReader1 As StreamReader
            Dim password As String = "123456"
            Dim User As String = "ravi86"
            Dim Message As String = "Dear Parents Assigment of " & LstSubject.SelectedItem.Text & "  have given to your ward .Please check and complete thier ward's assigment .submitted by " & LstTeacher.SelectedItem.Text & ""
            intClassId = LstClass.SelectedValue
            ds = obj.GetPNumberByClassId(intClassId, YrId)
            If (ds.Tables(0).Rows.Count > 0) Then
                For Each dr As DataRow In ds.Tables(0).Rows
                    Dim PMobileNo As String = ""
                    PMobileNo = dr("StContact").ToString()
                    strurl = "http://sms.osrinfotech.in/rest/services/sendSMS/sendGroupSms?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&message=" & Message & "&senderId=OSRBPL&routeId=1&mobileNos=" & PMobileNo & "&smsContentType=english"
                    Dim wrGETURL1 As WebRequest
                    wrGETURL1 = WebRequest.Create(strurl)
                    Dim objStream As Stream
                    objStream = wrGETURL1.GetResponse().GetResponseStream()
                    objReader1 = New StreamReader(objStream)
                    objReader1.Close()
                    ' Send_Sms(Message, MobNo, Person, Dnd)
                Next
            End If

        Catch ex As Exception

        End Try
    End Sub
    'Public Sub Send_Sms(ByVal Msg As String, ByVal MobNo As String, ByVal Person As String, Optional ByVal Dnd As Integer = 0)
    '    Try

    '        Dim objSms As New clsSmsCommon
    '        Dim JobNo, DR, DRR As String
    '        Dim st, en As Integer
    '        Msg = Server.UrlEncode(Msg)
    '        Try
    '            JobNo = objSms.SendSMS(UserID, Password, MobNo, Msg, , "Y", Dnd)
    '            DRR = objSms.GetDeliveryReport(UserID, Password, JobNo)
    '            DR = DRR
    '            '  LBlMsg.Text = "<br>Your Account " & UserID & " balance is Rs." & objSms.GetBalance(UserID, Password)
    '            st = InStr(DR, "-", CompareMethod.Text).ToString + 1
    '            en = InStr(InStr(DR, "-", CompareMethod.Text).ToString + 1, DR, "-", CompareMethod.Text) - st
    '            If DR.Length > 13 Then
    '                DR = Mid(DR, st, en)
    '                ' LBlMsg.Text = DR
    '                If Val(DR) = 1 Then
    '                    DR = "Submitted To Carrier"
    '                End If
    '                If Val(DR) = 2 Then
    '                    DR = "Un Delivered"
    '                End If
    '                If Val(DR) = 3 Then
    '                    DR = "Delivered"
    '                End If
    '                If Val(DR) = 4 Then
    '                    DR = "Expired"
    '                End If
    '                If Val(DR) = 8 Then
    '                    DR = "Rejected"
    '                End If
    '                If Val(DR) = 9 Then
    '                    DR = "Message Sent"
    '                End If
    '                If Val(DR) = 10 Then
    '                    DR = "Opted Out Mobile Number"
    '                End If
    '                If Val(DR) = 11 Then
    '                    DR = "Invalid Mobile Number"
    '                End If
    '            End If
    '            LblMsg.Text = DR
    '            SaveToTable(Msg, JobNo, DR, DRR, MobNo, Person)
    '        Catch ex As Exception
    '            LblMsg.Text = ex.ToString

    '        End Try
    '        objSms = Nothing

    '    Catch ex As Exception

    '    End Try
    'End Sub
    Public Sub SendAssignmentMailforAllStudent(ByVal Yrid As Integer, ByVal ClassId As Integer)
        
        Try
            Dim ds As DataSet
            Dim obj As New clsCommon
            Dim stremailid As String = Nothing
            ds = obj.GetStudentsMailId(Yrid, ClassId)
            For index As Integer = 0 To ds.Tables(0).Rows.Count - 1
                stremailid += "" & ds.Tables(0).Rows(index)("ContactEmail") & ","
            Next
            Dim Msg As String = ""
            Dim mMailMessage As MailMessage = New System.Net.Mail.MailMessage()
            Dim fromEmail As String = "osrinfotechbpl@gmail.com"
            Dim fromPW As String = "bigvipul0128##"
            Dim toEmail As String = stremailid
            mMailMessage.From = New MailAddress(fromEmail)
            mMailMessage.[To].Add(toEmail)
            mMailMessage.Subject = "Assignment mail from OSR INFOTECH"
            Msg = Msg & "<h3>The details are:</h3><br />"
            Msg = Msg & "Teacher Name:" & "&nbsp;&nbsp;" & LstTeacher.SelectedValue & "<br /><br />"
            Msg = Msg & "Class:" & "&nbsp;&nbsp;" & LstClass.Text & "<br /><br />"
            Msg = Msg & "Message:" & "&nbsp;&nbsp;" & txtThought.Text & "<br /><br />"
            Msg = Msg & "Title:" & "&nbsp;&nbsp;" & TxtTitle.Text & "<br /><br />"
            mMailMessage.Body = Msg
            mMailMessage.Attachments.Add(New Attachment(FUForDownload.PostedFile.InputStream, FUForDownload.FileName))
            mMailMessage.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure
            Dim smtpClient As New SmtpClient("smtp.gmail.com", 587)
            smtpClient.EnableSsl = True
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.UseDefaultCredentials = False
            smtpClient.Credentials = New NetworkCredential(fromEmail, fromPW)
            smtpClient.Send(mMailMessage.From.ToString(), mMailMessage.[To].ToString(), mMailMessage.Subject, mMailMessage.Body)

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub LstTeacher_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstTeacher.SelectedIndexChanged
        If LstTeacher.SelectedIndex > 0 Then
            GetAssignedTeacherClass(LstTeacher.SelectedValue)
        Else
            LstClass.Items.Clear()
        End If
    End Sub
    Public Sub GetAssignedTeacherClass(ByVal SId As Integer)
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstClass, "SELECT Subject_Class_Teacher_Relation.CLassID,(Class_Name +' '+ Section) as Class  FROM Subject_Class_Teacher_Relation INNER JOIN Class ON Subject_Class_Teacher_Relation.CLassID = Class.CLassID and Subject_Class_Teacher_Relation.Yrid = Class.YrId where TeacherId=" & SId & "order by slno", "Class", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetAssignedTeacherClassSbuject(LstTeacher.SelectedValue, LstClass.SelectedValue)
        Else
            LstSubject.Items.Clear()
        End If
    End Sub
    Public Sub GetAssignedTeacherClassSbuject(ByVal SId As Integer, ByVal ClassId As Integer)
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName as SubjectName ,Subject_Class_Teacher_Relation.SubjectId as SubjectId  FROM Subject_Class_Teacher_Relation INNER JOIN Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId where ClassId=" & ClassId & "and TeacherId = " & SId & "", "SubjectName", "SubjectId")
        obj.CloseConnection()
        obj = Nothing
    End Sub

End Class
