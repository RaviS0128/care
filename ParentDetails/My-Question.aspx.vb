Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_My_Question
    Inherits System.Web.UI.Page
    Public pageNo As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then

                GetDataInRepeater()

            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            'IDSett = objBlogCodes.GetAllMessages("Any")
            IDSett = objBlogCodes.GetAllMyQuestions(1, User.Identity.Name)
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
            TotalRec.Text = " <i>Total My Question: " & IDSett.Tables(0).Rows.Count & "</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub
    Public Sub GetDataInRepeaterInner(ByVal Qid As Integer, ByRef rpt As Repeater)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            IDSett = objBlogCodes.GetAllAnswers(Qid)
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
    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Try

            Dim DS As New DataSet
            Dim objBlogCodes As New clsCommon
            '  Dim Cmd As LinkButton = DirectCast(e.Item.FindControl("Accordion1").FindControl("LBSaveComment"), LinkButton)
            ' Dim Cmd As Button = DirectCast(e.Item.FindControl("Accordion1").FindControl("Button1"), Button)
            Dim PicS As Label = DirectCast(e.Item.FindControl("LBLImageSender"), Label)
            Dim LblName As Label = DirectCast(e.Item.FindControl("LBLName"), Label)
            'Dim LBLFrom As Label = DirectCast(e.Item.FindControl("LBLFrom"), Label)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            If IsDBNull(rv.Row("Role").ToString) = False Then
                If UCase(rv.Row("Role").ToString) = UCase("Teacher") Then
                    PicS.Text = "<center> <a href='TeacherDetails/Default.aspx?loginID=" & rv.Row("Userid").ToString & "'> <img src='/StudentImages/Thumbs/" & GetImageFromUserID(rv.Row("Userid").ToString) & "' border=0/> </a> </center>"
                ElseIf UCase(rv.Row("Role").ToString) = UCase("Student") Then
                    PicS.Text = "<center> <a href='Student/Default.aspx?loginID=" & rv.Row("Userid").ToString & "'> <img src='/StudentImages/Thumbs/" & GetImageFromUserID(rv.Row("Userid").ToString) & "' border=0/> </a> </center>"
                Else
                    PicS.Text = "<center> <img src='/StudentImages/Thumb/" & GetImageFromUserID(rv.Row("Userid").ToString) & "' border=1/> </center>"
                End If
            Else
                PicS.Text = "<center> <img src='/StudentImages/Thumb/" & GetImageFromUserID(rv.Row("Userid").ToString) & "' border=1/> </center>"
            End If
            LblName.Text = " <b>" & GetNameFromUserID(rv.Row("Userid").ToString) & "</b> "
            Dim RPT2 As Repeater = DirectCast(e.Item.FindControl("Repeater2"), Repeater)
            Dim QID As Label = DirectCast(e.Item.FindControl("LBLQid"), Label)
            AddHandler RPT2.ItemDataBound, AddressOf Repeater2_ItemDataBound
            AddHandler RPT2.ItemCommand, AddressOf Repeater2_ItemCommand
            'AddHandler Cmd.Click, AddressOf Repeater2_ItemCommand
            GetDataInRepeaterInner(QID.Text, RPT2)

        Catch ex As Exception

        End Try

    End Sub
    Protected Sub Repeater2_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs)
        Try

            Dim obj As New clsCommon()
            Dim LBLQID As Label = DirectCast(e.Item.FindControl("LBLAnsID"), Label)
            LBLMessage.Text = "Deleting ...."
            '  Select Case e.CommandName
            '   Case Is = "LBLDelAns" 'hide
            obj.FireQuery("delete from QuestionnaireDtl where Ansid=" & LBLQID.Text)
            'End Select
            obj.CloseConnection()
            obj = Nothing
            GetDataInRepeater()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub Repeater2_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs)
        Try

            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            Dim PicA As Label = DirectCast(e.Item.FindControl("LBLImageAnswerer"), Label)
            Dim LBLAnswererUserName As Label = DirectCast(e.Item.FindControl("LBLAnswererUserName"), Label)
            PicA.Text = "<img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("Userid").ToString) & "' border=1 height='55px' width='48px' />"
            LBLAnswererUserName.Text = "<b>" & GetNameFromUserID(rv.Row("Userid").ToString) & "</b>"

        Catch ex As Exception

        End Try
    End Sub
    Public Function GetNameFromUserID(ByVal UserId As String) As String
        Try

            Dim Role As String
            Dim obj As New clsCommon
            Role = obj.GetRoleName(UserId)
            GetNameFromUserID = obj.GetNameOfUser(UserId, Role)
            obj.CloseConnection()

        Catch ex As Exception

        End Try
    End Function
    Public Function GetImageFromUserID(ByVal UserId As String) As String
        Try

            Dim Role As String
            Dim obj As New clsCommon
            Role = obj.GetRoleName(UserId)
            GetImageFromUserID = obj.GetImageNameOfUser(UserId, Role)
            obj.CloseConnection()

        Catch ex As Exception

        End Try
    End Function
    Protected Sub Repeater1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles Repeater1.ItemCommand
        Try

            Dim obj As New clsCommon()
            Dim usr, MyRole As String
            Dim LBLQID As Label = DirectCast(e.Item.FindControl("LBLQid"), Label)
            '  Dim txt As TextBox = DirectCast(e.Item.FindControl("Accordion1").FindControl("TxtComment"), TextBox)
            Dim txt As TextBox = DirectCast(e.Item.FindControl("TxtComment"), TextBox)
            Dim AsnId As Integer
            usr = User.Identity.Name
            MyRole = Roles.GetRolesForUser(User.Identity.Name)(0).ToString
            Select Case e.CommandName
                Case Is = "SaveComment" 'hide
                    If txt.Text <> "" Then
                        AsnId = obj.GetMaxID("QuestionnaireDtl", "AnsId")
                        obj.FireQuery("insert into QuestionnaireDtl (Qid,AnsId, Ans, AnsDate, Userid, Role) values(" & LBLQID.Text & "," & AsnId & ",'" & obj.ClearUpperQMark(txt.Text) & "','" & obj.GetIndianDateTime & "','" & usr & "','" & MyRole & "')")
                    Else

                    End If
            End Select
            obj.CloseConnection()
            obj = Nothing
            GetDataInRepeater()

        Catch ex As Exception

        End Try
    End Sub
End Class
