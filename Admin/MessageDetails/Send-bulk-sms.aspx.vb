Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MessageDetails_Send_bulk_sms
    Inherits System.Web.UI.Page
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Shared ClasId As Integer
    Public pageNo As Integer

    Public Sub GetDataInRepeater(ByVal ClassIds As String)
        Try

       
        Dim IDSett As New DataSet
        Dim obj As New clsCommon()
        Dim NoOFRows As Integer = 10000
        Dim Ds, DsSt As New DataSet
        Dim NoOfCounter As Integer = 1
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        If RDOParent.Checked = True Then
            obj.FireQuery("delete from TestingEmails")
            Ds = obj.GetDataFromTable("SELECT DISTINCT ContactMob as ContactMob,isdnd  FROM   StudentDetails where stclass in(" & ClassIds & ") and active=1 and  yrid=" & YrId)
            For i = 0 To Ds.Tables(0).Rows.Count - 1
                obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
            Next
            Ds.Clear()
            If chkallno.Checked = True Then
                Ds = obj.GetDataFromTable("SELECT DISTINCT FatherPhone as ContactMob,isdnd  FROM   StudentDetails where stclass in(" & ClassIds & ") and active=1 and  yrid=" & YrId)
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()
                Ds = obj.GetDataFromTable("SELECT DISTINCT MotherPhone as ContactMob,isdnd  FROM   StudentDetails where stclass in(" & ClassIds & ") and active=1 and  yrid=" & YrId)
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()
                Ds = obj.GetDataFromTable("SELECT DISTINCT FatherMob2 as ContactMob,isdnd  FROM   StudentDetails where stclass in(" & ClassIds & ") and active=1 and  yrid=" & YrId)
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()
                Ds = obj.GetDataFromTable("SELECT DISTINCT MotherMob2 as ContactMob,isdnd  FROM   StudentDetails where stclass in(" & ClassIds & ") and active=1 and  yrid=" & YrId)
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()

            End If

            IDSett = obj.GetDataFromTable("SELECT DISTINCT MOBILE as ContactMob,isdnd  FROM   TestingEmails ")
        ElseIf RDOTeacher.Checked = True Then

            obj.FireQuery("delete from TestingEmails")
            Ds = obj.GetDataFromTable("SELECT DISTINCT Mobile as ContactMob,isdnd  FROM Teachers where active=1")
            For i = 0 To Ds.Tables(0).Rows.Count - 1
                obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
            Next
            Ds.Clear()
            If chkallno.Checked = True Then
                Ds = obj.GetDataFromTable("SELECT DISTINCT Mobile2 as ContactMob,isdnd  FROM Teachers where active=1")
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()
                Ds = obj.GetDataFromTable("SELECT DISTINCT HomePhone as ContactMob,isdnd  FROM Teachers where active=1")
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()
                Ds = obj.GetDataFromTable("SELECT DISTINCT FatherORHusbandMob as ContactMob,isdnd  FROM Teachers where active=1")
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()
                Ds = obj.GetDataFromTable("SELECT DISTINCT EmergencyMobileNo as ContactMob,isdnd  FROM Teachers where active=1")
                For i = 0 To Ds.Tables(0).Rows.Count - 1
                    obj.FireQuery("insert into TestingEmails(MOBILE,ISDND) values('" & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(0).ToString) & "'," & obj.ClearUpperQMark(Ds.Tables(0).Rows(i)(1).ToString) & ")")
                Next
                Ds.Clear()




            End If
            IDSett = obj.GetDataFromTable("SELECT DISTINCT MOBILE as ContactMob,isdnd  FROM   TestingEmails ")

        End If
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
        TotalRec.Text = " (<i>Total Receivers: " & IDSett.Tables(0).Rows.Count & ")</i>"
        obj.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub

    Public Sub GetSenders()
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown_label(LstSenders, "Select * from Teachers  where Active=1 Order by FirstName", "Name", "LoginID", "Select")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim YrId, Classid As Integer
            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                YrId = obj.GetActiveAcadmicYear
                ' GetAllWings()
                GetSenders()
                GetSubjetcsOfMessage()
                GetDataInRepeater_Msg("")
                GetCLasses(0, YrId)
                If Request.QueryString("TID") <> "" Then
                    DeselectAllAndSelect(Request.QueryString("TID"))
                End If
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetSubjetcsOfMessage()
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown_label(LstMgMSt, "Select distinct Subject FROM MessageMst", "Subject", "Subject", "All")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
   
    Public Sub GetDataInRepeater_Msg(ByVal condition As String)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 20
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetMessages_for_Admin(condition)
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
            lblPageCountTop1.Text = objBlogCodes.BuildPager_short(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater2.DataSource = PDSource
            Repeater2.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetCLasses(ByVal wing As Integer, ByVal Yrid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 100
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetClassUnique(wing, Yrid)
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
            objBlogCodes.CloseConnection()
            RPTCLass.DataSource = PDSource
            RPTCLass.DataBind()

        Catch ex As Exception

        End Try

    End Sub
    Protected Sub RPTCLass_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles RPTCLass.ItemDataBound
        Dim RPT2 As Repeater = DirectCast(e.Item.FindControl("RPTCLassInner"), Repeater)
        Dim ClassStd As Label = DirectCast(e.Item.FindControl("LBLClassSTD"), Label)
        GetDataInRepeaterInner(Val(ClassStd.Text), RPT2)
    End Sub
    Public Sub GetDataInRepeaterInner(ByVal ClassStd As Integer, ByRef rpt As Repeater)
        Try

            Dim Yrid As Integer
            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Yrid = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetClass_From_Std(ClassStd, Yrid)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = False
            PDSource.CurrentPageIndex = 0
            objBlogCodes.CloseConnection()
            rpt.DataSource = PDSource
            rpt.DataBind()

        Catch ex As Exception

        End Try

    End Sub
    Public Sub DeselectAllAndSelect(ByVal Teacherlogin As String)
        ChkSelectAll.Checked = False
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("LlbId"), Label).Text = Teacherlogin Then
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = True
            Else
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
            End If
        Next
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

                    SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                    SendtoName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    MobileNo = CType(ctr.FindControl("LBLdtl5"), Label).Text
                    Person = CType(ctr.FindControl("LBLRName"), Label).Text
                    Dnd = CType(ctr.FindControl("LblDnd"), Label).Text
                    If RDOParent.Checked = True Then
                        RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                        Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text
                    Else
                        RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                        Studentname = ""
                    End If
                    NewMessage = MakeMessage(Txtmsg.Text, RName, Studentname)
                    Send_Sms(NewMessage, MobileNo, usernm, password, Person, Dnd)

                    If chkmsg.Checked = True Then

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
                    End If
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

    Public Sub SaveSmsUse(ByVal TotalReceivers As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim Smsid As Integer
            Smsid = obj.GetMaxID("SMS_USES", "SMSID")
            StrInsert = "insert into SMS_USES( SMSID, FromName,FromID , Message, DdateTime, TotalReceivers, IP, UserNM) "
            StrInsert = StrInsert + " Values(" & Smsid & ",'" & obj.ClearUpperQMark(LstSenders.Items(LstSenders.SelectedIndex).ToString) & "','" & LstSenders.SelectedValue & "','" & obj.ClearUpperQMark(Txtmsg.Text) & "','" & obj.GetIndianDateTime & "'," & TotalReceivers & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveMsg(ByVal SendtoID As String, ByVal SendtoName As String, ByVal GroupNo As Integer, ByVal msg As String)
        Try

            Dim obj As New clsCommon()

            Dim StrInsert, SenderID, SenderName As String
            If ChkMe.Checked = True Then
                SenderID = User.Identity.Name
                SenderName = "OsrNetCare"
            Else
                SenderID = LstSenders.SelectedValue
                SenderName = LstSenders.Items(LstSenders.SelectedIndex).ToString
            End If

            StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
            StrInsert = StrInsert + " Values('Sms To Mobile','" & obj.ClearUpperQMark(SenderName) & "','" & SenderID & "','" & obj.ClearUpperQMark(SendtoName) & "','" & SendtoID & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(msg) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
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
                        DR = "Message Sent Successfully"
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
            clear()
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


    Protected Sub ChkSelectAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkSelectAll.CheckedChanged
        For Each ctr As Control In Repeater1.Items
            If ChkSelectAll.Checked = True Then
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = True
            Else
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
            End If
        Next
    End Sub

    Protected Sub LstMgMSt_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstMgMSt.SelectedIndexChanged
        If LstMgMSt.SelectedIndex > 0 Then
            GetDataInRepeater_Msg(" and Subject='" & LstMgMSt.SelectedValue & "'")
        Else
            GetDataInRepeater_Msg("")
        End If
    End Sub



    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try

            Dim ClassID As String = ""
            Dim innerRepeater As Repeater = New Repeater
            Dim i As Integer = 0
            If RDOTeacher.Checked <> True Then
                For Each ctr As Control In RPTCLass.Items
                    innerRepeater = CType(RPTCLass.Items(i).FindControl("RPTCLassInner"), Repeater)
                    For Each ctr1 As Control In innerRepeater.Items
                        If CType(ctr1.FindControl("Chkclass"), CheckBox).Checked = True Then
                            ClassID += CType(ctr1.FindControl("LlbId"), Label).Text & ","
                        End If

                    Next
                    i = i + 1
                Next
                Try
                    ClassID = Mid(ClassID, 1, ClassID.Length - 1)
                Catch ex As Exception
                    ClassID = 0
                End Try

            End If
            If RDOTeacher.Checked = True Then
                Session("RD") = 2
            Else
                Session("RD") = 1
            End If

            GetDataInRepeater(ClassID)

        Catch ex As Exception

        End Try
    End Sub
    Public Function ClearHTMLTags(ByVal htmlString As String) As String
        Dim pattern As String
        pattern = "<(.|\n)*?>"
        Return Regex.Replace(htmlString, pattern, String.Empty)
        ClearHTMLTags = ""
    End Function



    Protected Sub Repeater2_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater2.ItemDataBound
        Dim LBLMsg As Label = DirectCast(e.Item.FindControl("LBLMsgMst"), Label)
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        LBLMsg.Text = ClearHTMLTags(rv.Row("Message").ToString)
    End Sub
    Public Function Chklist(ByVal mob As String) As Boolean
        Dim i As Integer
        For i = 0 To rdomobilelist.Items.Count - 1
            If mob = rdomobilelist.Items(i).ToString Then
                Chklist = False
                Exit Function
            End If
        Next
        Chklist = True
    End Function
    
    Public Function MakeMessage(ByVal message As String, ByVal Parent As String, ByVal Student As String) As String
        message = message.Replace("R____", "")
        message = message.Replace("S____", "")

        MakeMessage = message
    End Function

    Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        If Session("RD") = 1 Then

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivST').style.display = '';")
            ''sb.Append("document.getElementById('DivST').style.visibility = 'visible';")
            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(Txtmsg, Me.GetType(), "JSCR", sb.ToString(), False)
        Else

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivST').style.display = 'none';")
            '' sb.Append("document.getElementById('DivST').style.visibility = 'hidden';")

            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(Txtmsg, Me.GetType(), "JSCR", sb.ToString(), False)

        End If
    End Sub





    Public Sub ShowPreviewMessage()
        Dim SendtoID, SendtoName As String
        LblMsg.Text = ""
        Dim MobileNo, RName, Studentname As String
        Dim NewMessage As String = ""
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                RName = ""
                Studentname = ""
                NewMessage = ""
                If RDOParent.Checked = True Then
                    RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text
                Else
                    RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Studentname = ""
                End If
                NewMessage = MakeMessage(Txtmsg.Text, RName, Studentname)
                LblMsg.Text = NewMessage
                Exit For
            End If
        Next



    End Sub

    Protected Sub BtnPreview_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnPreview.Click
        ShowPreviewMessage()
    End Sub

    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Dim Yrid As Integer
        Dim LlbId As Label = DirectCast(e.Item.FindControl("LlbId"), Label)
        Dim Lbd3 As Label = DirectCast(e.Item.FindControl("LBLdtl3"), Label)
        Dim Lbd5 As Label = DirectCast(e.Item.FindControl("LBLdtl5"), Label)
        Dim Rnm As Label = DirectCast(e.Item.FindControl("LBLRName"), Label)
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        Dim obj As New clsCommon
        Yrid = obj.GetActiveAcadmicYear
        If RDOParent.Checked = True Then

            LBL3.Text = "Receiver's Name(Parent)"
            LlbId.Text = obj.GetParentUserID_fromMobile(Lbd5.Text, Yrid)
            Lbd3.Text = obj.GetParentUserName_fromMobile(Lbd5.Text, Yrid)
            Rnm.Text = Lbd3.Text

        ElseIf RDOTeacher.Checked = True Then
            LBL3.Text = "Receiver's Name(Teacher)"
            LlbId.Text = obj.GetTeachersUserID_fromMobile(Lbd5.Text, Yrid)
            Lbd3.Text = obj.GetTeacharUsername_fromMobile(Lbd5.Text, Yrid)
            Rnm.Text = Lbd3.Text

        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub clear()
        Txtmsg.Text = ""

    End Sub
End Class
