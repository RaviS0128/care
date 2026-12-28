Imports System.Data
Imports System.Data.SqlClient
Partial Class PrincipalDetails_Conversation
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                If Application("dt") = "" Then
                    Application("dt") = ""
                End If
                GetDataInRepeater(Application("dt"))
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater(ByVal dt As String)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            'IDSett = objBlogCodes.GetAllMessages("Any")
            IDSett = objBlogCodes.GetAllGroupNo(dt)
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
            Dim PicS As Label = DirectCast(e.Item.FindControl("LBLImageSender"), Label)
            Dim PicR As Label = DirectCast(e.Item.FindControl("LBLImageReceiver"), Label)
            Dim LBLSub As Label = DirectCast(e.Item.FindControl("LBLSubject"), Label)
            Dim LBLdt As Label = DirectCast(e.Item.FindControl("LBLDate"), Label)
            Dim LBLTo As Label = DirectCast(e.Item.FindControl("LBLTo"), Label)
            Dim LBLFrom As Label = DirectCast(e.Item.FindControl("LBLFrom"), Label)
            Dim LBLFromUser As Label = DirectCast(e.Item.FindControl("LBLFromUser"), Label)
            Dim LBLMsgbody As Label = DirectCast(e.Item.FindControl("LBLBody"), Label)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)

            DS = objBlogCodes.GetAllMessages(rv.Row("GroupNo").ToString)
            If DS.Tables(0).Rows.Count > 0 Then


                'LBLId.Text = DS.Tables(0).Rows(0)("Id").ToString()
                'TextBox1.Text = DS.Tables(0).Rows(0)("Name").ToString()
                'TextBox2.Text = DS.Tables(0).Rows(0)("Address").ToString()
                If DS.Tables(0).Rows(0)("IsDeleted").ToString() = "1" Then
                    LBLMsgbody.Text = "<span style='background-color:#E1E6E4;'>" & DS.Tables(0).Rows(0)("body").ToString & "</span>"
                Else
                    LBLMsgbody.Text = DS.Tables(0).Rows(0)("body").ToString
                End If
                If DS.Tables(0).Rows(0)("Isread").ToString() = "0" Then
                    LBLSub.Text = "<b>" & DS.Tables(0).Rows(0)("Subject").ToString & "</b>"
                    LBLdt.Text = "<b>Dated: " & DS.Tables(0).Rows(0)("CreatedOn").ToString & "</b>"
                    LBLTo.Text = "<b>To :" & DS.Tables(0).Rows(0)("ToName").ToString & " ( and " & DS.Tables(0).Rows.Count - 1 & " more )</b>"
                    LBLFrom.Text = "<b>From :" & DS.Tables(0).Rows(0)("FromName").ToString & "</b>"
                    LBLFromUser.Text = "<b>From User :" & DS.Tables(0).Rows(0)("UserNM").ToString & "<br>From IP:" & DS.Tables(0).Rows(0)("IP").ToString & " </b>"
                Else
                    LBLSub.Text = DS.Tables(0).Rows(0)("Subject").ToString
                    LBLdt.Text = "Dated: " & DS.Tables(0).Rows(0)("CreatedOn").ToString
                    LBLTo.Text = "To :" & DS.Tables(0).Rows(0)("ToName").ToString & " (and " & DS.Tables(0).Rows.Count - 1 & " more )"
                    LBLFrom.Text = "From :" & DS.Tables(0).Rows(0)("FromName").ToString '& "   :Role:" & rv.Row("FromRole").ToString
                    LBLFromUser.Text = "From User :" & DS.Tables(0).Rows(0)("UserNM").ToString & ""
                End If

                If IsDBNull(DS.Tables(0).Rows(0)("FromRole").ToString) = False Then
                    If UCase(DS.Tables(0).Rows(0)("FromRole").ToString) = UCase("Teachers") Or UCase(DS.Tables(0).Rows(0)("FromRole").ToString) = UCase("Principal") Then
                        PicS.Text = "<center> <a href='Teacher/Default.aspx?loginID=" & DS.Tables(0).Rows(0)("FromID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("FromID").ToString) & "' border=0/> </a> </center>"
                    ElseIf UCase(DS.Tables(0).Rows(0)("FromRole").ToString) = UCase("Students") Then
                        PicS.Text = "<center> <a href='student/Default.aspx?loginID=" & DS.Tables(0).Rows(0)("FromID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("FromID").ToString) & "' border=0/> </a> </center>"
                    ElseIf UCase(DS.Tables(0).Rows(0)("FromRole").ToString) = UCase("Parents") Then
                        PicS.Text = "<center> <a href='Parent/Default.aspx?loginID=" & DS.Tables(0).Rows(0)("FromID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("FromID").ToString) & "' border=0/> </a> </center>"

                    Else
                        PicS.Text = "<center> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("FromID").ToString) & "' border=1/> </center>"
                    End If

                Else
                    PicS.Text = "<center> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("FromID").ToString) & "' border=1/> </center>"
                End If

                If IsDBNull(DS.Tables(0).Rows(0)("ToRole").ToString) = False Then
                    If UCase(DS.Tables(0).Rows(0)("ToRole").ToString) = UCase("Teachers") Or UCase(DS.Tables(0).Rows(0)("ToRole").ToString) = UCase("Principal") Then
                        PicR.Text = "<center> <a href='Teacher/Default.aspx?loginID=" & DS.Tables(0).Rows(0)("ToID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("ToID").ToString) & "' border=0/> </a> </center>"

                    ElseIf UCase(DS.Tables(0).Rows(0)("ToRole").ToString) = UCase("Students") Then
                        PicR.Text = "<center> <a href='Student/Default.aspx?loginID=" & DS.Tables(0).Rows(0)("ToID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("ToID").ToString) & "' border=0/> </a> </center>"

                    ElseIf UCase(DS.Tables(0).Rows(0)("ToRole").ToString) = UCase("Parents") Then
                        PicR.Text = "<center> <a href='Parent/Default.aspx?loginID=" & DS.Tables(0).Rows(0)("ToID").ToString & "'> <img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("ToID").ToString) & "' border=0/> </a> </center>"

                    Else
                        PicR.Text = "<center><img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("ToID").ToString) & "'  border=1/></center>"
                    End If
                Else
                    PicR.Text = "<center><img src='/StdImages/Thumb/" & GetImageFromUserID(DS.Tables(0).Rows(0)("ToID").ToString) & "'  border=1/></center>"
                End If
            End If
            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing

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
            Dim lblSPId As Label = DirectCast(e.Item.FindControl("LBLGroupNo"), Label)
            Dim pnull = "NULL"
            Select Case e.CommandName
                Case Is = "lbHideMessage" 'hide
                    obj.FireQuery("update Mailbox set IsDeleted=1  where GroupNo=" & lblSPId.Text)
                Case Is = "lbUnHideMessage" ' un hide
                    obj.FireQuery("update Mailbox set IsDeleted=0  where GroupNo=" & lblSPId.Text)
                Case Is = "lbDeleteMessage" 'delete 
                    obj.FireQuery("Delete from Mailbox where GroupNo=" & lblSPId.Text)
                Case Is = "lbMakeRead" 'read 
                    obj.FireQuery("update Mailbox set Isread=1,ReadOn='" & obj.GetIndianDateTime & "'  where GroupNo=" & lblSPId.Text)
                Case Is = "lbMakeunread" 'unread 
                    obj.FireQuery("update Mailbox set Isread=0,ReadOn=" & pnull & "  where GroupNo=" & lblSPId.Text)
                    'lbMakeunread
            End Select
            obj.CloseConnection()
            obj = Nothing
            GetDataInRepeater(Application("dt"))

        Catch ex As Exception

        End Try

    End Sub

End Class
