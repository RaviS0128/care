Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MessageDetails_Send_Sms_for_Absent_Student
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If IsPostBack <> True Then

            GetAllClasses()

        End If

    End Sub


    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by slno", "ClassName", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub



    Public Sub GetDataInRepeater2(ByVal classid As Integer, ByVal todaydate As String)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetAllAbsentStudents(YrId, classid, Convert.ToDateTime(todaydate))

            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100

            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub

   


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            If LstClass.SelectedIndex > 0 Then
                ChkSelectAll.Checked = True
                Dim time As DateTime = TxtDate.Text 'Your date
                Dim formattedDate As String = time.ToString("yyyy-MM-dd")
                GetDataInRepeater2(Val(LstClass.SelectedValue), formattedDate)
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SendMessage(ByVal usernm As String, ByVal password As String)
        Try

            Dim StrInsert, SendtoID, SendtoName, Person As String
            Dim e, s As Integer
            LblMsg.Text = ""
            Dim UserId As String
            Dim i As Integer
            Dim MobileNo, NewMessage, RName, Studentname As String
            Dim obj As New clsCommon
            Dim Ds As DataSet
            Dim GroupNo, Dnd As Integer
            GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
            obj.CloseConnection()
            obj = Nothing
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then

                    'SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                    SendtoName = CType(ctr.FindControl("LBLStudentName"), Label).Text
                    MobileNo = CType(ctr.FindControl("LBLMobNo"), Label).Text
                    Person = CType(ctr.FindControl("LBLFatherName"), Label).Text
                    ' Dnd = CType(ctr.FindControl("LblDnd"), Label).Text

                    RName = CType(ctr.FindControl("LBLFatherName"), Label).Text
                    Studentname = CType(ctr.FindControl("LBLStudentName"), Label).Text

                    NewMessage = MakeMessage("Test", RName, Studentname)
                    Send_Sms(NewMessage, MobileNo, usernm, password, Person, Dnd)



                    While Len(SendtoID) > 0
                        If InStr(SendtoID, ",", CompareMethod.Text) > 0 Then
                            UserId = Mid(SendtoID, 1, InStr(SendtoID, ",", CompareMethod.Text) - 1)

                            SendtoID = Mid(SendtoID, InStr(SendtoID, ",", CompareMethod.Text) + 1)
                        Else
                            UserId = SendtoID
                            SendtoID = ""
                        End If

                        SaveMsg(UserId, SendtoName, GroupNo, NewMessage)
                    End While

                    CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
                    i = i + 1
                End If
            Next
            If i > 0 Then
                SaveSmsUse(i)
            End If


        Catch ex As Exception

        End Try
    End Sub
    Public Function MakeMessage(ByVal message As String, ByVal Parent As String, ByVal Student As String) As String
        message = message.Replace("R____", "")
        message = message.Replace("S____", "")

        MakeMessage = message
    End Function
    Public Sub Send_Sms(ByVal Msg As String, ByVal MobNo As String, ByVal UserID As String, ByVal Password As String, ByVal Person As String, Optional ByVal Dnd As Integer = 0)
        Try

            Dim objSms As New clsSmsCommon
            Dim JobNo, DR, DRR As String
            Dim st, en As Integer
            Msg = Server.UrlEncode(Msg)
            Try
                JobNo = objSms.SendSMS(UserID, Password, MobNo, Msg, , "Y", Dnd)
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
                        DR = "Messages Sent Successfully. "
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

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal Message As String, ByVal Jobno As String, ByVal Status As String, ByVal DRR As String, ByVal MobileNo As String, ByVal Person As String)
        Try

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

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveSmsUse(ByVal TotalReceivers As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim Smsid As Integer
            Smsid = obj.GetMaxID("SMS_USES", "SMSID")
            StrInsert = "insert into SMS_USES( SMSID, FromName,FromID , Message, DdateTime, TotalReceivers, IP, UserNM) "
            ' StrInsert = StrInsert + " Values(" & Smsid & ",'" & obj.ClearUpperQMark(LstSenders.Items(LstSenders.SelectedIndex).ToString) & "','" & LstSenders.SelectedValue & "','" & obj.ClearUpperQMark(Txtmsg.Text) & "','" & obj.GetIndianDateTime & "'," & TotalReceivers & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Try

            Dim client As New clsSmsCommon
            Dim usernm, password As String
            Dim obj As New clsCommon()
            usernm = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "UserName")
            password = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "Psw")

            obj.CloseConnection()
            obj = Nothing
            ' Try

            SendMessage(usernm, password)

            client = Nothing

        Catch ex As Exception

        End Try


    End Sub
    Public Sub SaveMsg(ByVal SendtoID As String, ByVal SendtoName As String, ByVal GroupNo As Integer, ByVal msg As String)
        Try

            Dim obj As New clsCommon()

            Dim StrInsert, SenderID, SenderName As String

            SenderID = User.Identity.Name
            SenderName = "OsrStudentCare"
           

            StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
            StrInsert = StrInsert + " Values('Sms To Mobile','" & obj.ClearUpperQMark(SenderName) & "','" & SenderID & "','" & obj.ClearUpperQMark(SendtoName) & "','" & SendtoID & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(msg) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try

    End Sub
End Class



