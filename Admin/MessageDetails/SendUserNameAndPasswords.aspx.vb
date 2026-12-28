Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Main_Admin_ManageMessage_SendUserNameAndPasswords
    Inherits System.Web.UI.Page
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Shared ClasId As Integer
    Public pageNo As Integer

    Public Sub GetDataInRepeater(ByVal ClassIds As String)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New EventsDAO()
        Dim NoOFRows As Integer = 10000
        Dim NoOfCounter As Integer = 1
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear
        ' IDSett = objBlogCodes.GetTeachersOfclass(YrId, ClassId)
        If RDOParent.Checked = True Then
            IDSett = objBlogCodes.GetParents(ClassIds, YrId)
        ElseIf RDOStudent.Checked = True Then
            IDSett = objBlogCodes.GetStudent_(ClassIds, YrId)
        ElseIf RDOTeacher.Checked = True Then
            If LstWing.SelectedIndex > 0 Then
                IDSett = objBlogCodes.GetTeachers_(LstWing.SelectedValue)
            Else
                IDSett = objBlogCodes.GetTeachers_(0)
            End If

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
        ' lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()

    End Sub
    Public Sub GetAllWings()
        Dim obj As New EventsDAO()
        obj.GetDataInDropDown_label(LstWing, "Select * from WingMst  where Active=1", "Title", "WingId", "All")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetSenders()
        Dim obj As New EventsDAO()
        obj.GetDataInDropDown_label(LstSenders, "Select * from Teachers  where Active=1 Order by FirstName", "Name", "LoginID", "Select")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim YrId, Classid As Integer
        Dim obj As New EventsDAO()
        'Txtmsg.Attributes("name") = ("txtMsg")
        'Txtmsg.Attributes("onKeyPress") = String.Format("textCounter(this,'{0}',9)", LblMsgLength.ClientID)

        If IsPostBack <> True Then
            YrId = obj.GetActiveAcadmicYear
            ' Classid = obj.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)
            ' GetDataInRepeater(ClasId)
            GetAllWings()
            GetSenders()
           
            GetCLasses(0, YrId)
            If Request.QueryString("TID") <> "" Then
                DeselectAllAndSelect(Request.QueryString("TID"))
            End If

            ' txtSubject.Text = ClasId & "-" & Application("AtiveYrID")
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
    
   

    Public Sub GetCLasses(ByVal wing As Integer, ByVal Yrid As Integer)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New EventsDAO()
        Dim NoOFRows As Integer = 100
        Dim NoOfCounter As Integer = 3
        IDSett = objBlogCodes.GetClass_Wing(wing, Yrid)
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
        'TotalRec.Text = " (<i>Total Circulars: " & IDSett.Tables(0).Rows.Count & ")</i>"
        ' lblPageCountTop1.Text = objBlogCodes.BuildPager_short(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        RPTCLass.DataSource = PDSource
        RPTCLass.DataBind()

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
        Dim client As New ClassSms
        Dim usernm, password As String
        Dim obj As New EventsDAO()
        usernm = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "UserName")
        password = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "Psw")

        obj.CloseConnection()
        obj = Nothing
        ' Try

        SendMessage(usernm, password)


        LblMsg.Text = "Message sent....... <br> Balance :=" & client.GetBalance(usernm, password)
        'Catch ex As Exception
        '    LblMsg.Text = ex.ToString
        'End Try
        'client = Nothing



    End Sub

    Public Sub SendMessage(ByVal usernm As String, ByVal password As String)

        Dim StrInsert, SendtoID, SendtoName, Person As String
        Dim e, s As Integer
        LblMsg.Text = ""

        Dim MobileNo, NewMessage, RName, Studentname, PUser, Psw As String
        Dim obj As New EventsDAO
        Dim GroupNo As Integer
        GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
        obj.CloseConnection()
        obj = Nothing

        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then

                SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                SendtoName = CType(ctr.FindControl("lblUserName"), Label).Text
                MobileNo = CType(ctr.FindControl("LBLdtl5"), Label).Text
                Person = CType(ctr.FindControl("LBLRName"), Label).Text
                PUser = CType(ctr.FindControl("LlbId"), Label).Text
                Psw = CType(ctr.FindControl("LBLPassword"), Label).Text
                If RDOParent.Checked = True Then
                    RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text
                ElseIf RDOStudent.Checked = True Then
                    RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Studentname = CType(ctr.FindControl("LBLdtl3"), Label).Text
                Else
                    RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Studentname = ""
                End If
                'ParentName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                'Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text

                NewMessage = "Dear " & SendtoName & "," & Chr(13) & Chr(10)
                NewMessage += "Your login details for OSR SCare are as follows :" & Chr(13) & Chr(10)
                NewMessage += "User Name : " & PUser & Chr(13) & Chr(10)
                NewMessage += "Password : " & Psw & Chr(13) & Chr(10)
                NewMessage += "Regards " & Chr(13) & Chr(10)
                NewMessage += "OSR SCare Team"



                Send_Sms(NewMessage, MobileNo, usernm, password, Person)

                If chkmsg.Checked = True Then
                    SaveMsg(SendtoID, SendtoName, GroupNo, NewMessage)
                End If
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
            End If
        Next



    End Sub

    Public Sub SaveMsg(ByVal SendtoID As String, ByVal SendtoName As String, ByVal GroupNo As Integer, ByVal msg As String)
        Dim obj As New EventsDAO()
        Dim StrInsert As String


        StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
        StrInsert = StrInsert + " Values('Sms To Mobile','" & obj.ClearUpperQMark(LstSenders.Items(LstSenders.SelectedIndex).ToString) & "','" & LstSenders.SelectedValue & "','" & obj.ClearUpperQMark(SendtoName) & "','" & SendtoID & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(msg) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"

        obj.FireQuery(StrInsert)

        obj.CloseConnection()
        obj = Nothing


    End Sub


   
    Public Sub Send_Sms(ByVal Msg As String, ByVal MobNo As String, ByVal UserID As String, ByVal Password As String, ByVal Person As String)
        Dim objSms As New ClassSms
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
                    DR = "Message Sent"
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

        Dim obj As New EventsDAO()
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


    Protected Sub ChkSelectAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkSelectAll.CheckedChanged
        For Each ctr As Control In Repeater1.Items
            If ChkSelectAll.Checked = True Then
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = True
            Else
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
            End If
        Next
    End Sub

  



    Protected Sub LstWing_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstWing.SelectedIndexChanged
        If RDOTeacher.Checked = True Then
            GetDataInRepeater(0)

        Else
            GetAllClasses(LstWing.SelectedIndex)
        End If

    End Sub
    Public Sub GetAllClasses(ByVal index As Integer)
        Dim obj As New EventsDAO()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        If index = 0 Then
            GetCLasses(0, YrId)
        Else

            GetCLasses(LstWing.SelectedValue, YrId)
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub ChkSelectAllclass_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkSelectAllclass.CheckedChanged
        For Each ctr As Control In RPTCLass.Items
            If ChkSelectAllclass.Checked = True Then
                CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True
            Else
                CType(ctr.FindControl("Chkclass"), CheckBox).Checked = False
            End If
        Next
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim ClassID As String = ""
        If RDOTeacher.Checked <> True Then
            For Each ctr As Control In RPTCLass.Items
                If CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True Then
                    ClassID += CType(ctr.FindControl("LlbId"), Label).Text & ","
                End If

            Next
            ClassID = Mid(ClassID, 1, ClassID.Length - 1)
        End If
        If RDOTeacher.Checked = True Then
            Session("RD") = 2
        Else
            Session("RD") = 1
        End If
        GetDataInRepeater(ClassID)
    End Sub

    Public Function ClearHTMLTags(ByVal htmlString As String) As String
        Dim pattern As String
        pattern = "<(.|\n)*?>"
        Return Regex.Replace(htmlString, pattern, String.Empty)
        ClearHTMLTags = ""
    End Function



    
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
    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Dim Lbd1 As Label = DirectCast(e.Item.FindControl("LBLdtl1"), Label)
        Dim Lbd2 As Label = DirectCast(e.Item.FindControl("LBLdtl2"), Label)
        Dim Lbd3 As Label = DirectCast(e.Item.FindControl("LBLdtl3"), Label)
        Dim Lbd4 As Label = DirectCast(e.Item.FindControl("LBLdtl4"), Label)
        Dim Lbd5 As Label = DirectCast(e.Item.FindControl("LBLdtl5"), Label)
        Dim Rnm As Label = DirectCast(e.Item.FindControl("LBLRName"), Label)
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        Dim i As Integer
        If RDOParent.Checked = True Then
            lbl1.Text = "Class"
            LBL2.Text = "Roll No."
            LBL3.Text = "Receiver's Name(Parent)"
            LBL4.Text = "Student Name"
            LBL5.Text = "Mobile No"
            Lbd1.Text = rv.Row("Class").ToString
            Lbd2.Text = rv.Row("RollNo").ToString
            Lbd3.Text = rv.Row("ContactPerson").ToString
            Lbd4.Text = rv.Row("stname").ToString
            Lbd5.Text = rv.Row("ContactMob").ToString
            rdomobilelist.Items.Clear()
            If chkallno.Checked = True Then
                rdomobilelist.Items.Add(rv.Row("ContactMob").ToString)
                Lbd5.Text = ""
                If Chklist(rv.Row("FatherPhone").ToString) Then
                    rdomobilelist.Items.Add(rv.Row("FatherPhone").ToString)

                End If
                If Chklist(rv.Row("FatherMob2").ToString) Then
                    rdomobilelist.Items.Add(rv.Row("FatherMob2").ToString)
                End If
                If Chklist(rv.Row("MotherPhone").ToString) Then
                    rdomobilelist.Items.Add(rv.Row("MotherPhone").ToString)
                End If
                If Chklist(rv.Row("MotherMob2").ToString) Then
                    rdomobilelist.Items.Add(rv.Row("MotherMob2").ToString)
                End If


                For i = 0 To rdomobilelist.Items.Count - 1
                    If rdomobilelist.Items(i).ToString <> "" Then
                        Lbd5.Text = Lbd5.Text + rdomobilelist.Items(i).ToString & ","
                    End If
                Next
                If Len(Lbd5.Text) > 10 Then
                    Lbd5.Text = Mid(Lbd5.Text, 1, Len(Lbd5.Text) - 1)
                End If
            End If
            Rnm.Text = rv.Row("Class").ToString & " " & rv.Row("stname").ToString
        ElseIf RDOStudent.Checked = True Then
            lbl1.Text = "Class"
            LBL2.Text = "Roll No."
            LBL3.Text = "Receiver's Name(Student)"
            LBL4.Text = "Father Name"
            LBL5.Text = "Mobile No"
            Lbd1.Text = rv.Row("Class").ToString
            Lbd2.Text = rv.Row("RollNo").ToString
            Lbd3.Text = rv.Row("stname").ToString
            Lbd4.Text = rv.Row("ContactPerson").ToString
            Lbd5.Text = rv.Row("ContactMob").ToString
            Rnm.Text = rv.Row("Class").ToString & " " & rv.Row("stname").ToString
        ElseIf RDOTeacher.Checked = True Then
            lbl1.Text = "Snt.No"
            LBL2.Text = "Address"
            LBL3.Text = "Receiver's Name(Teacher)"
            LBL4.Text = "Email"
            LBL5.Text = "Mobile No"
            Lbd1.Text = rv.Row("Slno").ToString
            If rv.Row("Address").ToString.Length >= 10 Then
                Lbd2.Text = Mid(rv.Row("Address").ToString, 1, 10)
            Else
                Lbd2.Text = rv.Row("Address").ToString
            End If

            Lbd3.Text = rv.Row("Name").ToString
            Lbd4.Text = rv.Row("Email1").ToString
            Lbd5.Text = rv.Row("Mobile").ToString
            Rnm.Text = rv.Row("Name").ToString
            End If

    End Sub
    Public Function MakeMessage(ByVal message As String, ByVal Parent As String, ByVal Student As String) As String
        message = message.Replace("R____", Parent)
        message = message.Replace("S____", Student)

        MakeMessage = message
    End Function

    Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        If Session("RD") = 1 Then

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivST').style.display = '';")
            ''sb.Append("document.getElementById('DivST').style.visibility = 'visible';")
            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(BtnPreview, Me.GetType(), "JSCR", sb.ToString(), False)
        Else

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivST').style.display = 'none';")
            '' sb.Append("document.getElementById('DivST').style.visibility = 'hidden';")

            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(BtnPreview, Me.GetType(), "JSCR", sb.ToString(), False)

        End If
    End Sub
    Protected Sub BtnPreview_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnPreview.Click
        ShowPreviewMessage()
    End Sub

    Public Sub ShowPreviewMessage()

        Dim SendtoID, SendtoName As String
        LblMsg.Text = ""

        Dim MobileNo, NewMessage, RName, Studentname, Person, PUser, Psw As String
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                RName = ""
                Studentname = ""
                NewMessage = ""
                SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                SendtoName = CType(ctr.FindControl("lblUserName"), Label).Text
                MobileNo = CType(ctr.FindControl("LBLdtl5"), Label).Text
                Person = CType(ctr.FindControl("LBLRName"), Label).Text
                PUser = CType(ctr.FindControl("LlbId"), Label).Text
                Psw = CType(ctr.FindControl("LBLPassword"), Label).Text

                NewMessage = "Dear " & SendtoName & "," & Chr(13) & Chr(10)
                NewMessage += "Your login details for OSR SCare are as follows :" & Chr(13) & Chr(10)
                NewMessage += "User Name : " & PUser & Chr(13) & Chr(10)
                NewMessage += "Password : " & Psw & Chr(13) & Chr(10)
                NewMessage += "Regards " & Chr(13) & Chr(10)
                NewMessage += "OSR SCare Team"

                '  NewMessage = MakeMessage(Txtmsg.Text, RName, Studentname)
                LblMsg.Text = NewMessage
                Exit For
            End If
        Next



    End Sub
End Class
