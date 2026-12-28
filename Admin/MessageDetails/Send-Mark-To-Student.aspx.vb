Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MarksDetails_Send_Mark_To_Student
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public EntryType As Integer
    Public IsActive As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then

                Application("Mode") = 0

                GetAllClasses()

            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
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
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                GetAssignedSubjects_ToClass(LstClass.SelectedValue)
            Else
                LstSubject.Items.Clear()
            End If
            ClearAll()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedSubjects_ToClass(ByVal ClassId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim QueryString As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            QueryString = "SELECT Subjects.SLNO, Subjects.SubjectName,SubjectRelateClass.Yrid,SubjectRelateClass.SubjectId,SubjectRelateClass.ClassId FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where SubjectRelateClass.ClassId=" & ClassId & " and SubjectRelateClass.Yrid =" & YrId & " order by Subjects.SubjectName"

            obj.GetDataInDropDown(LstSubject, QueryString, "SubjectName", "SubjectId")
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
            LblMsg.Text = "Messages Sent Successfully. <br> Balance :=" & client.GetBalance(usernm, password)

        Catch ex As Exception

        End Try



    End Sub

    Public Sub SendMessage(ByVal usernm As String, ByVal password As String)
        Try

            Dim StrInsert, SendtoID, SendtoName, Person As String
            Dim e, s As Integer
            LblMsg.Text = ""

            Dim MobileNo, NewMessage, RName, Studentname As String
            Dim obj As New clsCommon
            Dim GroupNo, Dnd As Integer
            GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
            obj.CloseConnection()
            obj = Nothing

            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                    NewMessage = "Dear Parent (" & CType(ctr.FindControl("LBLFatherName"), Label).Text & ") " & _
                                " your ward (" & CType(ctr.FindControl("LBLStudentName"), Label).Text & ") " & _
                                " scored " & CType(ctr.FindControl("LBLMarks"), Label).Text & " Out of " & LblMM.Text & _
                                " in " & LstSubject.SelectedItem.ToString & " " & LstExam.SelectedItem.ToString & _
                                " held on " & TxtDate.Text

                    SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                    SendtoName = CType(ctr.FindControl("lblUserName"), Label).Text
                    MobileNo = CType(ctr.FindControl("LBLMobNo"), Label).Text
                    Person = CType(ctr.FindControl("LBLStudentName"), Label).Text
                    Dnd = IsDBNull(CType(ctr.FindControl("LblDnd"), Label).Text)
                    Send_Sms(NewMessage, MobileNo, usernm, password, Person, Dnd)
                    SaveMsg(SendtoID, SendtoName, GroupNo, NewMessage)

                    CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
                End If
            Next


        Catch ex As Exception

        End Try

    End Sub
    Public Sub SaveMsg(ByVal SendtoID As String, ByVal SendtoName As String, ByVal GroupNo As Integer, ByVal msg As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo ) "
            StrInsert = StrInsert + " Values('Sms To Mobile','osrstudentcare','" & User.Identity.Name & "','" & obj.ClearUpperQMark(SendtoName) & "','" & SendtoID & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(msg) & "',0," & GroupNo & ")"
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try


    End Sub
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
                        DR = "Messages Sent Successfully"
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

            StrInsert = "insert into SMSLog( SentTo, Message, DdateTime,JobNo,DVReport,DVreal,PersonName ) "
            StrInsert = StrInsert + " Values('" & obj.ClearUpperQMark(MobileNo) & "','" & Server.UrlDecode(obj.ClearUpperQMark(Message)) & "','" & obj.GetIndianDateTime & "','" & Jobno & "','" & Status & "','" & DRR & "','" & obj.ClearUpperQMark(Person) & "')"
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

    Protected Sub LstSubject_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstSubject.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                GetAssignedExamsToClassAndSubject(LstClass.SelectedValue)
            Else
                LstExam.Items.Clear()
            End If
            Repeater1.DataSource = Nothing
            Repeater1.DataBind()
            ClearAll()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedExamsToClassAndSubject(ByVal ClassId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim QueryString As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            QueryString = "SELECT * from Exam where ClassId=" & ClassId & " and Yrid =" & YrId & " and SubjectId=" & LstSubject.SelectedValue & " order by GroupNo"
            obj.GetDataInDropDown(LstExam, QueryString, "ExamName", "ExamId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try

            If LstExam.SelectedIndex > 0 Then
                Dim objBlogCodes As New clsCommon()

                GetDataInRepeater2(Val(LstClass.SelectedValue))
                GetMaxAndMin()

                ' Button1.Text = LstExam.SelectedValue
                objBlogCodes.CloseConnection()
                objBlogCodes = Nothing
                ChkSelectAll.Checked = False
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater2(ByVal classid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetStudentsAndMarks(LstExam.SelectedValue, LstClass.SelectedValue)
            EntryType = 1
            If IDSett.Tables(0).Rows.Count <= 0 Then
                IDSett = objBlogCodes.GetStudentsOfclass(YrId, classid)
                EntryType = 2
            End If
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub


    Public Sub GetMaxAndMin()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from Exam Where ExamId=" & Val(LstExam.SelectedValue))

            While Dreader.Read()
                If IsDBNull(Dreader("MaxMarks")) = False Then
                    LblMM.Text = Dreader("MaxMarks")
                    txtMM.Text = Dreader("MaxMarks")
                    LblPM.Text = Dreader("PassMarks")
                    TxtDate.Text = IIf(IsDBNull(Dreader("ExamDt")), "", Dreader("ExamDt"))
                End If
            End While

        Catch ex As Exception

        End Try
    End Sub




    Protected Sub LstExam_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstExam.SelectedIndexChanged
        ClearAll()
    End Sub


    Public Sub ClearAll()
        Repeater1.DataSource = Nothing
        Repeater1.DataBind()
        LblMsg.Text = " "
        TxtDate.Text = ""
    End Sub
    Public Function MakeMessage(ByVal message As String, ByVal Parent As String, ByVal Student As String) As String
        message = message.Replace("R____", Parent)
        message = message.Replace("S____", Student)

        MakeMessage = message
    End Function

    Protected Sub BtnPreview_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnPreview.Click
        ShowPreviewMessage()
    End Sub

    Public Sub ShowPreviewMessage()
        Try

            Dim SendtoID, SendtoName As String
            LblMsg.Text = ""
            Dim MobileNo, RName, Studentname As String
            Dim NewMessage As String = ""
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                    NewMessage = "Dear Parents (" & CType(ctr.FindControl("LBLFatherName"), Label).Text & ") " & _
                                " your ward (" & CType(ctr.FindControl("LBLStudentName"), Label).Text & ") " & _
                                " scored " & CType(ctr.FindControl("LBLMarks"), Label).Text & " Out of " & LblMM.Text & _
                                " in " & LstSubject.SelectedItem.ToString & " " & LstExam.SelectedItem.ToString & _
                                " held on " & TxtDate.Text

                    LblMsg.Text = NewMessage
                    Exit For
                End If
            Next



        Catch ex As Exception

        End Try
    End Sub
End Class

