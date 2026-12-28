Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System
Imports System.Configuration
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls
Imports System.Net.Mail
Imports System.Web.Security
Imports System.Web
Imports System.Net
Partial Class Admin_MessageDetails_Specified_Email_Sender
    Inherits System.Web.UI.Page
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Shared ClasId As Integer
    Public pageNo As Integer
    Public Sub GetDataInRepeater()

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 10000
        Dim NoOfCounter As Integer = 1
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear
        If LstMessageType.SelectedIndex = 1 Then
            IDSett = objBlogCodes.GetStudent_PAL(Txtdate.Text, 1)
        ElseIf LstMessageType.SelectedIndex = 2 Then
            IDSett = objBlogCodes.GetStudent_PAL(Txtdate.Text, 2)
        ElseIf LstMessageType.SelectedIndex = 3 Then
            IDSett = objBlogCodes.GetStudent_PAL(Txtdate.Text, 3)
        ElseIf LstMessageType.SelectedIndex = 4 Then
            If RDOMother.Checked = True Then
                IDSett = objBlogCodes.GetStudent_BirthDay(Txtdate.Text, 1, YrId)
            ElseIf RDOFather.Checked = True Then
                IDSett = objBlogCodes.GetStudent_BirthDay(Txtdate.Text, 2, YrId)
            ElseIf RDOStudent.Checked = True Then
                IDSett = objBlogCodes.GetStudent_BirthDay(Txtdate.Text, 3, YrId)
            ElseIf RDOTeacher.Checked = True Then
                IDSett = objBlogCodes.GetTeachers_Birthday(Txtdate.Text)
            End If
        ElseIf LstMessageType.SelectedIndex = 5 Then
            If RDOTeacher.Checked = True Then
                IDSett = objBlogCodes.GetTeachers_Aniversary(Txtdate.Text)
            Else
                IDSett = objBlogCodes.GetParent_Aniversary(Txtdate.Text)
            End If
        ElseIf LstMessageType.SelectedIndex = 6 Then
            IDSett = objBlogCodes.GetStudent_Routewise(LstRoutes.SelectedValue)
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
        TotalRec.Text = " <i>Total Receivers: " & IDSett.Tables(0).Rows.Count & "</i>"
        ' lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()

    End Sub

    Public Sub GetSenders()
        Dim obj As New clsCommon()
        obj.GetDataInDropDown_label(LstSenders, "Select * from Email", "Email", "Pws", "Select")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim YrId, Classid As Integer
        Dim obj As New clsCommon()
        'Txtmsg.Attributes("name") = ("txtMsg")
        'Txtmsg.Attributes("onKeyPress") = String.Format("textCounter(this,'{0}',9)", LblMsgLength.ClientID)

        If IsPostBack <> True Then
            YrId = obj.GetActiveAcadmicYear
            ' Classid = obj.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)
            ' GetDataInRepeater(ClasId)

            GetSenders()

            obj.GetDataInDropDown(LstRoutes, "select * from BusrouteMst order by BusRouteNO", "BusRouteNO", "BusrouteID")
            If Request.QueryString("TID") <> "" Then
                DeselectAllAndSelect(Request.QueryString("TID"))
            End If

            ' txtSubject.Text = ClasId & "-" & Application("AtiveYrID")
        End If
        obj.CloseConnection()
        obj = Nothing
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
            SaveToTable()
            LblMsg.Text = "<img src='/images/images/checkmark.png' /> Message has been submitted successfully "
        Catch ex As Exception
            LblMsg.Text += "<br>Uable to send Message..<BR>" & ex.ToString & "<hr>"
        End Try

    End Sub

    Public Sub SaveToTable()

        Dim obj As New clsCommon()
        Dim StrInsert, SendtoName, ParentName, Studentname, MailReciverID As String
        Dim msg As String
        Dim e, s As Integer
        LblMsg.Text = ""
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                'SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                SendtoName = CType(ctr.FindControl("lblUserName"), Label).Text
                If RDOFather.Checked = True Or RDOMother.Checked = True Then
                    ParentName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text
                ElseIf RDOStudent.Checked = True Then
                    ParentName = CType(ctr.FindControl("LBLdtl4"), Label).Text
                    Studentname = CType(ctr.FindControl("LBLdtl3"), Label).Text
                Else
                    ParentName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Studentname = ""
                End If
                '  ParentName = CType(ctr.FindControl("LBLdtl4"), Label).Text
                MailReciverID = CType(ctr.FindControl("LBLdtl5"), Label).Text

                If MailReciverID <> "" Then
                    msg = MakeMessage(Txtmsg.Content, ParentName, Studentname)

                    'Try

                    'LblMsg.Text = msg
                    sendEmail_Client(LstSenders.Items(LstSenders.SelectedIndex).Text, LstSenders.SelectedValue, MailReciverID, msg)

                    'Catch ex As Exception
                    '    LblMsg.Text += "<br>Uable to send Message..<BR>" & ex.ToString & "<hr>"
                    'End Try
                End If
                CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
            End If
        Next

        obj.CloseConnection()
        obj = Nothing
    End Sub
    Private Sub sendEmail_Client(ByVal SenderEmail As String, ByVal SenderPassword As String, ByVal MailTo As String, ByVal Msg As String)

        'LblMsg.Text = "sender=" & SenderEmail
        'LblMsg.Text += "<br>sender Pws=" & SenderPassword
        'LblMsg.Text += "<br>Mailto=" & MailTo
        'LblMsg.Text += "<br>Msg=" & Msg


        Dim MyMailMessage As New System.Net.Mail.MailMessage()
        MyMailMessage.From = New MailAddress(SenderEmail, Application("Myname"))
        MyMailMessage.To.Add(MailTo)
        MyMailMessage.Bcc.Add("xyz@gmail.in")
        MyMailMessage.Subject = txtSubject.Text
        'Dim Msg As String
        MyMailMessage.Body = Msg
        MyMailMessage.IsBodyHtml = True
        'Dim mailAuthentication As New System.Net.NetworkCredential(SenderEmail, SenderPassword)
        'Dim mailClient As New System.Net.Mail.SmtpClient("relay-hosting.secureserver.net", 25)
        'mailClient.Credentials = CredentialCache.DefaultNetworkCredentials
        'mailClient.DeliveryMethod = SmtpDeliveryMethod.Network
        'mailClient.Send(MyMailMessage)

        'Dim mailClient As New System.Net.Mail.SmtpClient("smtp.gmail.com ", 587)
        'mailClient.EnableSsl = True
        'mailClient.UseDefaultCredentials = False
        'mailClient.Credentials = mailAuthentication
        'mailClient.Send(MyMailMessage)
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

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        If LstMessageType.SelectedIndex <= 3 Or LstMessageType.SelectedIndex = 6 Then
            Session("RD") = 2
        ElseIf LstMessageType.SelectedIndex >= 4 And LstMessageType.SelectedIndex <= 5 Then
            Session("RD") = 1
        End If
        If LstMessageType.SelectedIndex = 6 Then
            Session("RT") = 1
        Else
            Session("RT") = 2
        End If
        GetDataInRepeater()
    End Sub

    Public Function ClearHTMLTags(ByVal htmlString As String) As String
        Dim pattern As String
        pattern = "<(.|\n)*?>"
        Return Regex.Replace(htmlString, pattern, String.Empty)
        ClearHTMLTags = ""
    End Function




    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Dim Lbd1 As Label = DirectCast(e.Item.FindControl("LBLdtl1"), Label)
        Dim Lbd2 As Label = DirectCast(e.Item.FindControl("LBLdtl2"), Label)
        Dim Lbd3 As Label = DirectCast(e.Item.FindControl("LBLdtl3"), Label)
        Dim Lbd4 As Label = DirectCast(e.Item.FindControl("LBLdtl4"), Label)
        Dim Lbd5 As Label = DirectCast(e.Item.FindControl("LBLdtl5"), Label)
        Dim Rnm As Label = DirectCast(e.Item.FindControl("LBLRName"), Label)
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        If LstMessageType.SelectedIndex = 1 Or LstMessageType.SelectedIndex = 2 Or LstMessageType.SelectedIndex = 3 Or LstMessageType.SelectedIndex = 6 Then
            lbl1.Text = "Class"
            LBL2.Text = "Roll No."
            LBL3.Text = "Receiver's Name(Parent)"
            LBL4.Text = "Student Name"
            LBL5.Text = "Email"
            Lbd1.Text = rv.Row("Class").ToString
            Lbd2.Text = rv.Row("RollNo").ToString
            Lbd3.Text = rv.Row("FatherName").ToString
            Lbd4.Text = rv.Row("stname").ToString
            Lbd5.Text = rv.Row("ContactEmail").ToString
            Rnm.Text = rv.Row("Class").ToString & " " & rv.Row("stname").ToString
        ElseIf LstMessageType.SelectedIndex = 4 Then
            If RDOMother.Checked = True Then
                lbl1.Text = "Class"
                LBL2.Text = "Roll No."
                LBL3.Text = "Receiver's Name(Mother)"
                LBL4.Text = "Date Of Birth"
                LBL5.Text = "Email"
                Lbd1.Text = rv.Row("Class").ToString
                Lbd2.Text = rv.Row("RollNo").ToString
                Lbd3.Text = rv.Row("MotherName").ToString
                If rv.Row("Motherdob").ToString <> "" Then
                    Lbd4.Text = CDate(rv.Row("Motherdob").ToString).ToString("dd-MMM-yyyy")
                Else
                    Lbd4.Text = rv.Row("Motherdob").ToString
                End If
                Lbd5.Text = rv.Row("ContactEmail").ToString
                Rnm.Text = rv.Row("Class").ToString & " " & rv.Row("stname").ToString
            End If
            If RDOFather.Checked = True Then
                lbl1.Text = "Class"
                LBL2.Text = "Roll No."
                LBL3.Text = "Receiver's Name(Father)"
                LBL4.Text = "Date Of Birth"
                LBL5.Text = "Email"
                Lbd1.Text = rv.Row("Class").ToString
                Lbd2.Text = rv.Row("RollNo").ToString
                Lbd3.Text = rv.Row("FatherName").ToString
                If rv.Row("FatherDob").ToString <> "" Then
                    Lbd4.Text = CDate(rv.Row("FatherDob").ToString).ToString("dd-MMM-yyyy")
                Else
                    Lbd4.Text = rv.Row("FatherDob").ToString
                End If
                Lbd5.Text = rv.Row("ContactEmail").ToString
                Rnm.Text = rv.Row("Class").ToString & " " & rv.Row("stname").ToString
            End If
            If RDOStudent.Checked = True Then
                lbl1.Text = "Class"
                LBL2.Text = "Roll No."
                LBL3.Text = "Receiver's Name(Student)"
                LBL4.Text = "Date Of Birth"
                LBL5.Text = "Email"
                Lbd1.Text = rv.Row("Class").ToString
                Lbd2.Text = rv.Row("RollNo").ToString
                Lbd3.Text = rv.Row("StName").ToString
                If rv.Row("StDOB").ToString <> "" Then
                    Lbd4.Text = CDate(rv.Row("StDOB").ToString).ToString("dd-MMM-yyyy")
                Else
                    Lbd4.Text = rv.Row("StDOB").ToString
                End If
                Lbd5.Text = rv.Row("ContactEmail").ToString
                Rnm.Text = rv.Row("Class").ToString & " " & rv.Row("stname").ToString
            End If

            If RDOTeacher.Checked = True Then
                ' lbl1.Text = "Stno"
                'LBL2.Text = "-"
                LBL3.Text = "Receiver's Name(Teachers)"
                LBL4.Text = "Date Of Birth"
                LBL5.Text = "Email"
                'Lbd1.Text = rv.Row("Class").ToString
                'Lbd2.Text = rv.Row("RollNo").ToString
                Lbd3.Text = rv.Row("Name").ToString
                If rv.Row("Dob").ToString <> "" Then
                    Lbd4.Text = CDate(rv.Row("Dob").ToString).ToString("dd-MMM-yyyy")
                Else
                    Lbd4.Text = rv.Row("Dob").ToString
                End If
                Lbd5.Text = rv.Row("Email1").ToString
                Rnm.Text = rv.Row("Name").ToString
            End If

        ElseIf LstMessageType.SelectedIndex = 5 Then
            If RDOTeacher.Checked = True Then
                LBL3.Text = "Receiver's Name(Teachers)"
                LBL4.Text = "Date Of Aniversary"
                LBL5.Text = "Mobile No"
                'Lbd1.Text = rv.Row("Class").ToString
                'Lbd2.Text = rv.Row("RollNo").ToString
                Lbd3.Text = rv.Row("Name").ToString
                If rv.Row("Dob").ToString <> "" Then
                    Lbd4.Text = CDate(rv.Row("DoAnniversary").ToString).ToString("dd-MMM-yyyy")
                Else
                    Lbd4.Text = rv.Row("DoAnniversary").ToString
                End If
                Lbd5.Text = rv.Row("Mobile").ToString
                'End If
                Rnm.Text = rv.Row("Name").ToString
            Else
                LBL3.Text = "Receiver's Name(Parent)"
                LBL4.Text = "Date Of Aniversary"
                LBL5.Text = "Mobile No"
                'Lbd1.Text = rv.Row("Class").ToString
                'Lbd2.Text = rv.Row("RollNo").ToString
                Lbd3.Text = rv.Row("ContactPerson").ToString
                If rv.Row("DateOfanniversary").ToString <> "" Then
                    Lbd4.Text = CDate(rv.Row("DateOfanniversary").ToString).ToString("dd-MMM-yyyy")
                Else
                    Lbd4.Text = rv.Row("DateOfanniversary").ToString
                End If
                Lbd5.Text = rv.Row("ContactMob").ToString
                'End If
                Rnm.Text = rv.Row("ContactPerson").ToString
            End If
        End If

    End Sub

    Protected Sub BtnPreview_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnPreview.Click
        ShowPreviewMessage()
    End Sub

    Public Sub ShowPreviewMessage()

        Dim SendtoID, SendtoName As String

        LblMsg.Text = ""

        Dim MobileNo, ParentName, Studentname As String
        Dim NewMessage As String = ""


        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                ParentName = ""
                Studentname = ""
                NewMessage = ""
                SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                SendtoName = CType(ctr.FindControl("lblUserName"), Label).Text
                MobileNo = CType(ctr.FindControl("LBLdtl5"), Label).Text
                ParentName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text
                NewMessage = MakeMessage(Txtmsg.Content, ParentName, Studentname)
                LblMsg.Text = NewMessage
                Exit For
            End If
        Next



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
            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(Txtdate, Me.GetType(), "JSCR", sb.ToString(), False)
        Else

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivST').style.display = 'none';")
            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(Txtdate, Me.GetType(), "JSCR", sb.ToString(), False)

        End If
        If Session("RT") = 1 Then
            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivRoute').style.display = '';")
            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(Txtdate, Me.GetType(), "JSCR", sb.ToString(), False)
        Else

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivRoute').style.display = 'none';")
            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(LstRoutes, Me.GetType(), "JSCR", sb.ToString(), False)

        End If

    End Sub
End Class
