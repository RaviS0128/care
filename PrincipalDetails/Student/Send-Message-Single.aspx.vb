

Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Student_Send_Message_Single
    Inherits System.Web.UI.Page
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Shared ClasId As Integer
    Public pageNo As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim YrId As Integer
            Dim obj As New clsCommon

            If IsPostBack <> True Then
                YrId = obj.GetActiveAcadmicYear
                If Request.QueryString("tsp") = 2 Then
                    LBLToName.Text = obj.GetStudentField_ofStudent("StName", Request.QueryString("ToId"), YrId)
                ElseIf Request.QueryString("tsp") = 1 Then
                    LBLToName.Text = obj.GetTeachersField("name", Request.QueryString("ToId"))

                End If
                If Request.QueryString("TONM") <> "" Then
                    LBLToName.Text = Request.QueryString("TONM")
                End If

                'GetSenders()
                'LstSenders.SelectedIndex = 1

                GetSubjetcsOfMessage()
                GetDataInRepeater_Msg("")


            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetSubjetcsOfMessage()
        Try

            Dim obj As New clsCommon()
            obj.GetDataInDropDown_label(LstMgMSt, "Select distinct Subject FROM MessageMst  where forStudents=1", "Subject", "Subject", "All")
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
            IDSett = objBlogCodes.GetMessages_for_students(condition)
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




    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Try


            SendMessage()

        Catch ex As Exception

        End Try

    End Sub

    Public Sub SendMessage()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, SendtoID, sTnAME, SendtoName As String
            Dim YrId As Integer
            Dim GroupNo As Integer
            GroupNo = obj.GetMaxID("Mailbox", "GroupNo")
            SendtoID = Request.QueryString("Toid")
            YrId = obj.GetActiveAcadmicYear
            sTnAME = obj.GetStudentField_ofStudent("StName", User.Identity.Name, YrId)
            SendtoName = LBLToName.Text
            StrInsert = "insert into Mailbox(Subject, FromName, FromID, ToName, ToID, CreatedOn, Body, IsDeleted,GroupNo,IP,UserNM  ) "
            StrInsert = StrInsert + " Values('" & obj.ClearUpperQMark(txtSubject.Text) & "','" & sTnAME & "','" & User.Identity.Name & "','" & SendtoName & "','" & SendtoID & "','" & obj.GetIndianDateTime & "','" & obj.ClearUpperQMark(Txtmsg.Content) & "',0," & GroupNo & ",'" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
            Try
                obj.FireQuery(StrInsert)

                LblMsg.Text = "<img src='/images/images/mark.png' /> Message has been submitted successfully "


            Catch ex As Exception
                LblMsg.Text = LblMsg.Text & "<BR>" & ex.ToString & "<hr>"
            End Try

            obj.CloseConnection()
            obj = Nothing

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





End Class
