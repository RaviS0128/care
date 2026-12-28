Imports System.Data
Imports System.Data.SqlClient
Partial Class PrincipalDetails_View_All_Receivers
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                If Request.QueryString("Group") <> "" Then
                    Application("Group") = Request.QueryString("group")

                End If
                If Application("Group") = "" Then
                    Response.Redirect("default.aspx")
                End If
                GetDataInRepeater(Application("Group"))
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater(ByVal Group As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetAllMessages(Group)
            'IDSett = objBlogCodes.GetAllGroupNo()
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
            TotalRec.Text = " (<i>Total Messages: " & IDSett.Tables(0).Rows.Count & ")</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Try

            Dim DS As New DataSet
            Dim objBlogCodes As New clsCommon
            Dim lbHide As LinkButton = DirectCast(e.Item.FindControl("lbHideMessage"), LinkButton)
            Dim lbUnHide As LinkButton = DirectCast(e.Item.FindControl("lbUnHideMessage"), LinkButton)
            Dim PicS As Label = DirectCast(e.Item.FindControl("LBLImageSender"), Label)
            Dim PicR As Label = DirectCast(e.Item.FindControl("LBLImageReceiver"), Label)
            Dim LBLSub As Label = DirectCast(e.Item.FindControl("LBLSubject"), Label)
            Dim LBLdt As Label = DirectCast(e.Item.FindControl("LBLDate"), Label)
            Dim LBLTo As Label = DirectCast(e.Item.FindControl("LBLTo"), Label)
            Dim LBLFrom As Label = DirectCast(e.Item.FindControl("LBLFrom"), Label)
            Dim LBLMsgbody As Label = DirectCast(e.Item.FindControl("LBLBody"), Label)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)

            LBLMsgbody.Text = rv.Row("body").ToString
            If rv.Row("ISdeleted").ToString() = 1 Then
                lbHide.Enabled = False
                lbHide.ForeColor = Drawing.Color.Gray
                lbUnHide.Enabled = True
            Else
                lbHide.Enabled = True
                lbUnHide.Enabled = False
                lbUnHide.ForeColor = Drawing.Color.Gray
            End If
            If rv.Row("Isread").ToString() = "0" Then
                LBLSub.Text = "<b>" & rv.Row("Subject").ToString & "</b>"
                LBLdt.Text = "<b>Dated: " & rv.Row("CreatedOn").ToString & "</b>"
                LBLTo.Text = "<b>To :" & rv.Row("ToName").ToString & "</b>"
                LBLFrom.Text = "<b>From :" & rv.Row("FromName").ToString & "</b>"

            Else
                LBLSub.Text = rv.Row("Subject").ToString
                LBLdt.Text = "Dated: " & rv.Row("CreatedOn").ToString
                LBLTo.Text = "To :" & rv.Row("ToName").ToString
                LBLFrom.Text = "From :" & rv.Row("FromName").ToString & "(" & rv.Row("FromRole").ToString & ")"

            End If

            If IsDBNull(rv.Row("FromRole").ToString) = False Then
                If UCase(rv.Row("FromRole").ToString) = UCase("Teachers") Then
                    PicS.Text = "<center> <a href='Teacher/Default.aspx?loginID=" & rv.Row("FromID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("FromID").ToString) & "' border=0/> </a> </center>"
                ElseIf UCase(rv.Row("FromRole").ToString) = UCase("Students") Then
                    PicS.Text = "<center> <a href='student/Default.aspx?loginID=" & rv.Row("FromID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("FromID").ToString) & "' border=0/> </a> </center>"
                Else
                    PicS.Text = "<center> <img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("FromID").ToString) & "' border=1/> </center>"
                End If

            Else
                PicS.Text = "<center> <img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("FromID").ToString) & "' border=1/> </center>"
            End If

            If IsDBNull(rv.Row("ToRole").ToString) = False Then
                If UCase(rv.Row("ToRole").ToString) = UCase("Teachers") Then
                    PicR.Text = "<center> <a href='Teacher/Default.aspx?loginID=" & rv.Row("ToID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("ToID").ToString) & "' border=0/> </a> </center>"
                ElseIf UCase(rv.Row("ToRole").ToString) = UCase("Students") Then
                    PicR.Text = "<center> <a href='Student/Default.aspx?loginID=" & rv.Row("ToID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("ToID").ToString) & "' border=0/> </a> </center>"
                Else
                    PicR.Text = "<center><img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("ToID").ToString) & "'  border=1/></center>"
                End If

            Else
                PicR.Text = "<center><img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("ToID").ToString) & "'  border=1/></center>"
            End If

        Catch ex As Exception

        End Try

    End Sub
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
            Dim lblSPId As Label = DirectCast(e.Item.FindControl("LblID"), Label)
            Select Case e.CommandName
                Case Is = "lbHideMessage" 'hide
                    obj.FireQuery("update Mailbox set IsDeleted=1  where MailID=" & lblSPId.Text)
                Case Is = "lbUnHideMessage" ' un hide
                    obj.FireQuery("update Mailbox set IsDeleted=0  where MailID=" & lblSPId.Text)
                Case Is = "lbDeleteMessage" 'delete 
                    obj.FireQuery("Delete from Mailbox where MailID=" & lblSPId.Text)
            End Select
            obj.CloseConnection()
            obj = Nothing
            GetDataInRepeater(Application("Group"))

        Catch ex As Exception

        End Try

    End Sub
End Class
