Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_inbox
    Inherits System.Web.UI.Page
    Public pageNo As Integer

    Public Sub GetDataInRepeater()
        Try

     

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 10
        Dim NoOfCounter As Integer = 6
        IDSett = objBlogCodes.GetMessages_ForStudents(User.Identity.Name)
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
            TotalRec.Text = " <i>Total Messages: " & IDSett.Tables(0).Rows.Count & "</i>"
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
            Dim Readmessage As LinkButton = DirectCast(e.Item.FindControl("lbChangePassword"), LinkButton)
            Dim Printmsg As ImageButton = DirectCast(e.Item.FindControl("ImageButton1"), ImageButton)
            Dim PicS As Label = DirectCast(e.Item.FindControl("LBLImageSender"), Label)
            Dim PicR As Label = DirectCast(e.Item.FindControl("LBLImageReceiver"), Label)
            Dim LBLSub As Label = DirectCast(e.Item.FindControl("LBLSubject"), Label)
            Dim LBLdt As Label = DirectCast(e.Item.FindControl("LBLDate"), Label)
            Dim LBLTo As Label = DirectCast(e.Item.FindControl("LBLTo"), Label)
            Dim LBLFrom As Label = DirectCast(e.Item.FindControl("LBLFrom"), Label)
            Dim rplay As Label = DirectCast(e.Item.FindControl("LBLreply"), Label)
            Dim LBLMsgbody As Label = DirectCast(e.Item.FindControl("LBLBody"), Label)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)

            If rv.Row("Isread").ToString() = "0" Then
                LBLSub.Text = "<b>" & rv.Row("Subject").ToString & "</b>"
                LBLdt.Text = "<b>Dated: " & rv.Row("CreatedOn").ToString & "</b>"
                LBLTo.Text = "<b>To :" & rv.Row("ToName").ToString & "</b>"
                LBLFrom.Text = "<b>From :" & rv.Row("FromName").ToString & "</b>"
                Readmessage.Visible = True
                Printmsg.Visible = False
            Else
                LBLSub.Text = rv.Row("Subject").ToString
                LBLdt.Text = "Dated: " & rv.Row("CreatedOn").ToString
                LBLTo.Text = "To :" & rv.Row("ToName").ToString
                LBLFrom.Text = "From :" & rv.Row("FromName").ToString
                LBLMsgbody.Text = rv.Row("body").ToString
                Readmessage.Visible = False
                rplay.Text = "<a href='Send-Message-Single.aspx?ToId=" & rv.Row("FromID").ToString() & "&TONM=" & rv.Row("FromName").ToString & "' style='text-decoration:none; float:right;'> <img src='../../images/icons/rply.png' title='Reply' border='0' style='vertical-align:middle;' /> </a>"
                Printmsg.Visible = True
            End If


            PicS.Text = "<center><img src='/StdImages/Thumb/" & GetImageFromUserID(rv.Row("FromID").ToString) & "' border=0/></center>"
            '   PicR.Text = "<center> <img src='/StudentImages/Thumbs/" & GetImageFromUserID(rv.Row("ToID").ToString) & "' border=0/></center>"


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
                Case Is = "ChangePassword"
                    obj.FireQuery("update Mailbox set Isread=1 , ReadOn='" & obj.GetIndianDateTime & "' where MailID=" & lblSPId.Text)
                    obj.CloseConnection()
                    obj = Nothing
                    GetDataInRepeater()
            End Select

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then

            GetDataInRepeater()
        End If
    End Sub
End Class
