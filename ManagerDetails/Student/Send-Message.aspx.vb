Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Student_Send_Message
    Inherits System.Web.UI.Page
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Shared ClasId As Integer
    Public pageNo As Integer
    Public Sub GetDataInRepeater(ByVal ClassId As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 500
            Dim NoOfCounter As Integer = 6
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetTeachersOfclass(YrId, ClassId)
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
            TotalRec.Text = " (<i>Total Receivers : " & IDSett.Tables(0).Rows.Count & ")</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim YrId, Classid As Integer
            Dim obj As New clsCommon()

            If IsPostBack <> True Then
                YrId = obj.GetActiveAcadmicYear
                Classid = obj.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)
                GetDataInRepeater(ClasId)
                GetSubjetcsOfMessage()
                GetDataInRepeater_Msg("")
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
            obj.GetDataInDropDown(LstMgMSt, "Select distinct Subject FROM MessageMst where Parents=1", "Subject", "Subject")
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
            IDSett = objBlogCodes.GetMessages_for_Parents(condition)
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
        '  Try

        SendMessage()

        LblMsg.Text = "<img src='/images/images/check_mark.png' /> Message has been submitted successfully "

        'Catch ex As Exception
        '    LblMsg.Text = ex.ToString
        'End Try


    End Sub

    Public Sub SendMessage()
        Dim obj As New clsCommon()
        Dim GroupNo As Integer
        GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
        obj.CloseConnection()
        obj = Nothing
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkselect"), CheckBox).Checked = True Then
                SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text, CType(ctr.FindControl("LblName"), Label).Text, GroupNo)
            End If
        Next

    End Sub

    Public Sub SaveToTable(ByVal SendtoID As String, ByVal SendtoName As String, ByVal GroupNo As Integer)

        Dim obj As New clsCommon()
        Dim StrInsert, StudentName As String
        Dim Aid As Integer
        Dim gender, YrId As Integer
        Dim e, s As Integer
        LblMsg.Text = ""
        YrId = obj.GetActiveAcadmicYear
        ' PName = obj.GetStudentField_ofStudent_FromParent("ContactPerson", User.Identity.Name, YrId)
        StudentName = obj.GetStudentField_ofStudent("StName", User.Identity.Name, YrId)
        'Aid = obj.GetMaxID("Mailbox", "MailID")
        StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM ) "
        StrInsert = StrInsert + " Values('" & obj.ClearUpperQMark(txtSubject.Text) & "','" & StudentName & "','" & User.Identity.Name & "','" & SendtoName & "','" & SendtoID & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(Txtmsg.Content) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
        Try
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing
        Catch ex As Exception
            LblMsg.Text = LblMsg.Text & "<BR>" & ex.ToString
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

    Protected Sub Repeater2_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles Repeater2.ItemCommand
        ' Dim lblSPId As Label = DirectCast(e.Item.FindControl("lblSPId"), Label)
        Select Case e.CommandName
            Case Is = "ChangePassword"
                Txtmsg.Content = DirectCast(e.Item.FindControl("lbChangePassword"), LinkButton).Text
        End Select
    End Sub
End Class
