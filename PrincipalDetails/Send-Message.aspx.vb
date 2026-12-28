Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class PrincipalDetails_Send_Message
    Inherits System.Web.UI.Page
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Shared ClasId As Integer
    Public pageNo As Integer

    Public Sub GetDataInRepeater(ByVal ClassIds As String)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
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
            TotalRec.Text = " <i>Total Receivers: " & IDSett.Tables(0).Rows.Count & "</i>"
            ' lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllWings()
        Try

        
        Dim obj As New clsCommon()
        obj.GetDataInDropDown_label(LstWing, "Select * from WingMst  where Active=1", "Title", "WingId", "All")
        obj.CloseConnection()
            obj = Nothing
        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetSenders()
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown_label(LstSenders, "Select * from Teachers  where Active=1 order by FirstName", "Name", "LoginID", "Select")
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
                ' Classid = obj.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)
                ' GetDataInRepeater(ClasId)
                GetAllWings()
                GetSenders()
                GetSubjetcsOfMessage()
                GetDataInRepeater_Msg("")
                GetCLasses(0, YrId)
                If Request.QueryString("TID") <> "" Then
                    DeselectAllAndSelect(Request.QueryString("TID"))
                End If
                ' txtSubject.Text = ClasId & "-" & Application("AtiveYrID")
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
            'TotalRec.Text = " (<i>Total Circulars: " & IDSett.Tables(0).Rows.Count & ")</i>"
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

        Catch ex As Exception

        End Try
    End Sub
    Public Sub DeselectAllAndSelect(ByVal Teacherlogin As String)
        Try

            ChkSelectAll.Checked = False
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("LlbId"), Label).Text = Teacherlogin Then
                    CType(ctr.FindControl("chkselect"), CheckBox).Checked = True
                Else
                    CType(ctr.FindControl("chkselect"), CheckBox).Checked = False
                End If
            Next

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        '  Try

        SaveToTable()


        'Catch ex As Exception
        '    LblMsg.Text = ex.ToString
        'End Try


    End Sub



    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, SendtoID, RName, Studentname, SendtoName As String
            Dim SenderID, SenderName As String
            Dim msg As String
            Dim e, s As Integer
            LblMsg.Text = ""
            Dim GroupNo As Integer
            GroupNo = obj.GetMaxID("Mailbox", "GroupNo")

            If ChkMe.Checked = True Then
                SenderID = User.Identity.Name
                SenderName = "OsrNetCare"
            Else
                SenderID = LstSenders.SelectedValue
                SenderName = LstSenders.Items(LstSenders.SelectedIndex).ToString
            End If

            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                    SendtoID = CType(ctr.FindControl("LlbId"), Label).Text
                    SendtoName = CType(ctr.FindControl("lblUserName"), Label).Text


                    If RDOParent.Checked = True Then
                        RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                        Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text
                    ElseIf RDOStudent.Checked = True Then
                        RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                        Studentname = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Else
                        RName = CType(ctr.FindControl("LBLdtl2"), Label).Text
                        Studentname = ""
                    End If
                    msg = MakeMessage(Txtmsg.Content, RName, Studentname)

                    StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
                    StrInsert = StrInsert + " Values('" & obj.ClearUpperQMark(txtSubject.Text) & "','" & obj.ClearUpperQMark(LstSenders.Items(LstSenders.SelectedIndex).ToString) & "','" & LstSenders.SelectedValue & "','" & obj.ClearUpperQMark(SendtoName) & "','" & SendtoID & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(msg) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"

                    Try
                        obj.FireQuery(StrInsert)
                        LblMsg.Text = "Message Sent.."
                    Catch ex As Exception
                        LblMsg.Text = "Uable to send Message..<BR>" & ex.ToString & "<hr>"
                    End Try
                End If
            Next

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub ChkSelectAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkSelectAll.CheckedChanged
        Try

            For Each ctr As Control In Repeater1.Items
                If ChkSelectAll.Checked = True Then
                    CType(ctr.FindControl("chkselect"), CheckBox).Checked = True

                Else
                    CType(ctr.FindControl("chkselect"), CheckBox).Checked = False

                End If
            Next

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub LstMgMSt_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstMgMSt.SelectedIndexChanged
        If LstMgMSt.SelectedIndex > 0 Then
            GetDataInRepeater_Msg(" and Subject='" & LstMgMSt.SelectedValue & "'")
        Else
            GetDataInRepeater_Msg("")
        End If
    End Sub

    Protected Sub Repeater2_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles Repeater2.ItemCommand
        ' Dim lblSPId As Label = DirectCast(e.Item.FindControl("lblSPId"), Label)
        Select Case e.CommandName
            Case Is = "ChangePassword"
                Txtmsg.Content = DirectCast(e.Item.FindControl("lbChangePassword"), LinkButton).Text
        End Select
    End Sub

    Protected Sub LstWing_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstWing.SelectedIndexChanged
        If RDOTeacher.Checked = True Then
            GetDataInRepeater(0)

        Else
            GetAllClasses(LstWing.SelectedIndex)
        End If

    End Sub
    Public Sub GetAllClasses(ByVal index As Integer)
        Dim obj As New clsCommon()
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
                '  CType(ctr.FindControl("Ctr1"), TableRow).CssClass = "SelectedRow"
            Else
                CType(ctr.FindControl("Chkclass"), CheckBox).Checked = False
                ' CType(ctr.FindControl("Ctr1"), TableRow).CssClass = "NormalRow"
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
            If ClassID <> "" Then
                ClassID = Mid(ClassID, 1, ClassID.Length - 1)
            Else
                ClassID = 0
            End If

        End If
        If RDOTeacher.Checked = True Then
            Session("RD") = 2
        Else
            Session("RD") = 1
        End If

        GetDataInRepeater(ClassID)
    End Sub



    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Dim Lbd1 As Label = DirectCast(e.Item.FindControl("LBLdtl1"), Label)
        Dim Lbd2 As Label = DirectCast(e.Item.FindControl("LBLdtl2"), Label)
        Dim Lbd3 As Label = DirectCast(e.Item.FindControl("LBLdtl3"), Label)
        Dim Lbd4 As Label = DirectCast(e.Item.FindControl("LBLdtl4"), Label)
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        If RDOParent.Checked = True Then
            lbl1.Text = "Class"
            LBL2.Text = "Roll No."
            LBL3.Text = "Receiver's Name(Parent)"
            LBL4.Text = "Student Name"
            Lbd1.Text = rv.Row("Class").ToString
            Lbd2.Text = rv.Row("RollNo").ToString
            Lbd3.Text = rv.Row("FatherName").ToString
            Lbd4.Text = rv.Row("stname").ToString
        ElseIf RDOStudent.Checked = True Then
            lbl1.Text = "Class"
            LBL2.Text = "Roll No."
            LBL3.Text = "Receiver's Name(Student)"
            LBL4.Text = "Father Name"
            Lbd1.Text = rv.Row("Class").ToString
            Lbd2.Text = rv.Row("RollNo").ToString
            Lbd3.Text = rv.Row("stname").ToString
            Lbd4.Text = rv.Row("FatherName").ToString

        ElseIf RDOTeacher.Checked = True Then
            lbl1.Text = "Snt.No"
            LBL2.Text = "Receiver's Name(Teacher)"
            LBL3.Text = "Address"
            LBL4.Text = "Mobile"
            Lbd1.Text = rv.Row("Slno").ToString
            Lbd2.Text = rv.Row("Name").ToString
            Lbd3.Text = rv.Row("Address").ToString
            Lbd4.Text = rv.Row("Mobile").ToString
        End If

    End Sub

    Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        If Session("RD") = 1 Then

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivST').style.display = '';")
            ''sb.Append("document.getElementById('DivST').style.visibility = 'visible';")
            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(txtSubject, Me.GetType(), "JSCR", sb.ToString(), False)
        Else

            Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
            sb.Append("<script language='javascript'>")
            sb.Append("document.getElementById('DivST').style.display = 'none';")
            '' sb.Append("document.getElementById('DivST').style.visibility = 'hidden';")

            sb.Append("</script>")
            ScriptManager.RegisterStartupScript(txtSubject, Me.GetType(), "JSCR", sb.ToString(), False)

        End If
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
                    RName = ""
                    Studentname = ""
                    NewMessage = ""
                    If RDOParent.Checked = True Then
                        RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                        Studentname = CType(ctr.FindControl("LBLdtl4"), Label).Text
                    ElseIf RDOStudent.Checked = True Then
                        RName = CType(ctr.FindControl("LBLdtl3"), Label).Text
                        Studentname = CType(ctr.FindControl("LBLdtl3"), Label).Text
                    Else
                        RName = CType(ctr.FindControl("LBLdtl2"), Label).Text
                        Studentname = ""
                    End If
                    NewMessage = MakeMessage(Txtmsg.Content, RName, Studentname)
                    LblMsg.Text = NewMessage
                    Exit For
                End If
            Next

        Catch ex As Exception

        End Try
    End Sub
End Class
