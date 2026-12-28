Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_Attandence_Leave_Application_List
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Request.QueryString("Type") <> "" Then
            Application("tp") = Request.QueryString("type")
        End If
        If IsPostBack <> True Then
            GetDataInRepeater(Application("tp"))
            ' LBLMsg.Text = "hi:" & Application("tp")

        End If
        If Application("tp") = 1 Then
            Button1.Enabled = False
        Else
            Button1.Enabled = True
        End If
    End Sub
    Public Sub GetDataInRepeater(ByVal Type As Integer)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 500
        Dim NoOfCounter As Integer = 6
        Dim YrId As Integer
        IDSett = objBlogCodes.GetLeaveApplications(Type)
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
    End Sub

    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Dim frm As Label = DirectCast(e.Item.FindControl("LBlTitle"), Label)
        Dim fromdt As Label = DirectCast(e.Item.FindControl("LBLFromDate"), Label)
        Dim Todt As Label = DirectCast(e.Item.FindControl("LBLToDate"), Label)
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        frm.Text = CDate(rv.Row("ApDate")).ToString("dd-MMM-yyyy HH:mm:ss tt")
        fromdt.Text = CDate(rv.Row("DateFrom")).ToString("dd-MMM-yyyy")
        Todt.Text = CDate(rv.Row("DateTo")).ToString("dd-MMM-yyyy")

    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button2.Click
        Application("query") = "Select * from LeaveApplication where IsAnswered=0"
        Response.Redirect("ViewApplication.aspx")
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        AnswerSelected()
    End Sub
    Public Sub AnswerSelected()
        Dim obj As New clsCommon()
        Dim apid, aproved As Integer
        Dim ApplicantuserID, ApplicantuserName, WardName, NoOfDays, dtFrom, DtTo, Message As String
        Dim GroupNo As Integer
        Dim StrInsert As String = ""
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                apid = CType(ctr.FindControl("Daytype"), Label).Text
                ApplicantuserID = CType(ctr.FindControl("LBLUser"), Label).Text
                ApplicantuserName = CType(ctr.FindControl("LBLUserName"), Label).Text

                WardName = CType(ctr.FindControl("LBLStudentName"), Label).Text
                NoOfDays = CType(ctr.FindControl("LBLTotalDays"), Label).Text
                dtFrom = CType(ctr.FindControl("LBLFromDate"), Label).Text
                DtTo = CType(ctr.FindControl("LBLTodate"), Label).Text

                GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
                Try
                    If CType(ctr.FindControl("Chkaproved"), CheckBox).Checked = True Then
                        aproved = 1
                        Message = "Dear Parent, Online leave application of your ward  <b>" & WardName & "</b>  of " & NoOfDays & " day(s) from " & dtFrom & " to " & DtTo & " is accepted.<br> Regards Principal"
                        StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
                        StrInsert = StrInsert + " Values('Your Leave Application is Accepted ','osrstudentcare','" & User.Identity.Name & "','" & obj.ClearUpperQMark(ApplicantuserName) & "','" & obj.ClearUpperQMark(ApplicantuserID) & "','" & obj.GetIndianDateTime() & "','" & obj.ClearUpperQMark(Message) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
                        obj.FireQuery(StrInsert)
                    Else
                        Message = "Dear Parent, <br>Online leave application of your ward <b>" & WardName & "</b> of " & NoOfDays & " day(s) from " & dtFrom & " to " & DtTo & " is rejected. <br> Regards <br>Principal"
                        aproved = 0
                        StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo ,IP,UserNM ) "
                        StrInsert = StrInsert + " Values('Your Leave Application is Rejected','osrstudentcare','" & User.Identity.Name & "','" & obj.ClearUpperQMark(ApplicantuserName) & "','" & obj.ClearUpperQMark(ApplicantuserID) & "','" & obj.GetIndianDateTime() & "','" & obj.ClearUpperQMark(Message) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
                        obj.FireQuery(StrInsert)
                    End If

                    obj.FireQuery("Update LeaveApplication set IsAnswered=1 , IsAproved=" & aproved & " where AplicationID=" & apid)
                    Response.Redirect("Leave-Application-List.aspx")
                Catch ex As Exception
                    LBLMsg.Text = ex.ToString & "<br>"
                    LBLMsg.Text += StrInsert
                Finally

                    obj.CloseConnection()
                    obj = Nothing

                End Try

            End If
        Next


    End Sub

    Protected Sub Button3_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim client As New clsSmsCommon
        Dim usernm, password As String
        Dim obj As New clsCommon()
        usernm = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "UserName")
        password = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "Psw")

        obj.CloseConnection()
        obj = Nothing
        SendMessage(usernm, password)
        'LBLMsg.Text = "Message sent....... <br> Balance :=" & client.GetBalance(usernm, password)
        LBLMsg.Text = "Messages Submitted Successfully"
    End Sub

    Public Sub SendMessage(ByVal usernm As String, ByVal password As String)

        Dim StrInsert, SendtoID, SendtoName, Person As String
        Dim e, s As Integer
        LblMsg.Text = ""
        Dim apid, aproved As Integer
        Dim MobileNo, NewMessage, RName, Studentname As String
        Dim ApplicantuserID, ApplicantuserName, WardName, NoOfDays, dtFrom, DtTo, Message As String



        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                apid = CType(ctr.FindControl("Daytype"), Label).Text
                ApplicantuserID = CType(ctr.FindControl("LBLUser"), Label).Text
                ApplicantuserName = CType(ctr.FindControl("LBLUserName"), Label).Text

                WardName = CType(ctr.FindControl("LBLStudentName"), Label).Text
                NoOfDays = CType(ctr.FindControl("LBLTotalDays"), Label).Text
                dtFrom = CType(ctr.FindControl("LBLFromDate"), Label).Text
                DtTo = CType(ctr.FindControl("LBLTodate"), Label).Text
                If CType(ctr.FindControl("Chkaproved"), CheckBox).Checked = True Then
                    NewMessage = "Dear Parent, Online leave application of your ward " & WardName & "  of " & NoOfDays & " day(s) from " & dtFrom & " to " & DtTo & " is accepted. Regards Principal"
                Else
                    NewMessage = "Dear Parent, Online leave application of your ward " & WardName & "  of " & NoOfDays & " day(s) from " & dtFrom & " to " & DtTo & " is rejected. For more details contact school office. Regards Principal"
                End If

                MobileNo = CType(ctr.FindControl("LBLMobNo"), Label).Text
                Person = CType(ctr.FindControl("LBLStudentName"), Label).Text

                Send_Sms(NewMessage, MobileNo, usernm, password, Person)
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
            End If
        Next



    End Sub

    Public Sub Send_Sms(ByVal Msg As String, ByVal MobNo As String, ByVal UserID As String, ByVal Password As String, ByVal Person As String)
        Dim objSms As New clsSmsCommon
        Dim JobNo, DR, DRR As String
        Dim st, en As Integer
        Msg = Server.UrlEncode(Msg)
        Try
            JobNo = objSms.SendSMS(UserID, Password, MobNo, Msg, , "Y")
            DRR = objSms.GetDeliveryReport(UserID, Password, JobNo)
            DR = DRR
            '  LBlMsg.Text = "<br>Your Account " & UserID & " balance is Rs." & objSms.GetBalance(UserID, Password)
            st = InStr(DR, "-", CompareMethod.Text).ToString + 1
            en = InStr(InStr(DR, "-", CompareMethod.Text).ToString + 1, DR, "-", CompareMethod.Text) - st
            If DR.Length > 13 Then
                DR = Mid(DR, st, en)
                ' LBlMsg.Text = DR
                If Val(DR) = 1 Then
                    DR = "Submitted To Carrier"
                End If
                If Val(DR) = 2 Then
                    DR = "Un Delivered"
                End If
                If Val(DR) = 3 Then
                    DR = "Delivered"
                End If
                If Val(DR) = 4 Then
                    DR = "Expired"
                End If
                If Val(DR) = 8 Then
                    DR = "Rejected"
                End If
                If Val(DR) = 9 Then
                    DR = "Messages Submitted Successfully"
                End If
                If Val(DR) = 10 Then
                    DR = "Opted Out Mobile Number"
                End If
                If Val(DR) = 11 Then
                    DR = "Invalid Mobile Number"
                End If
            End If
            LblMsg.Text = DR
            SaveToTable(Msg, JobNo, DR, DRR, MobNo, Person)
        Catch ex As Exception
            LblMsg.Text = ex.ToString

        End Try
        objSms = Nothing
    End Sub
    Public Sub SaveToTable(ByVal Message As String, ByVal Jobno As String, ByVal Status As String, ByVal DRR As String, ByVal MobileNo As String, ByVal Person As String)

        Dim obj As New clsCommon()
        Dim StrInsert As String

        StrInsert = "insert into SMSLog( SentTo, Message, DdateTime,JobNo,DVReport,DVreal,PersonName,IP,UserNM ) "
        StrInsert = StrInsert + " Values('" & obj.ClearUpperQMark(MobileNo) & "','" & Server.UrlDecode(obj.ClearUpperQMark(Message)) & "','" & obj.GetIndianDateTime & "','" & Jobno & "','" & Status & "','" & DRR & "','" & obj.ClearUpperQMark(Person) & "','" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
        Try
            obj.FireQuery(StrInsert)
        Catch ex As Exception
            LblMsg.Text = LblMsg.Text & "<BR>" & ex.ToString & "<hr>"
        End Try

        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub Button4_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim obj As New clsCommon()
        Dim apid As Integer

        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                apid = CType(ctr.FindControl("Daytype"), Label).Text

                obj.FireQuery("Update LeaveApplication set IsAnswered=0 where AplicationID=" & apid)

            End If
        Next

        obj.CloseConnection()
        obj = Nothing
        Response.Redirect("Leave-Application-List.aspx")
    End Sub
End Class
