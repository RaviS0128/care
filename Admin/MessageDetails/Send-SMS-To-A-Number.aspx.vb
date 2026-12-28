Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MessageDetails_Send_SMS_To_A_Number
    Inherits System.Web.UI.Page
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Public Shared ClasId As Integer
    Public pageNo As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim YrId As Integer
            Dim obj As New clsCommon()

            If IsPostBack <> True Then
                YrId = obj.GetActiveAcadmicYear

                GetSubjetcsOfMessage()
                GetDataInRepeater_Msg("")
                GetDataInRepeater_Contact("")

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

    Public Sub GetDataInRepeater_Contact(ByVal condition As String)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 50
            Dim NoOfCounter As Integer = 3
            IDSett = objBlogCodes.GetContact_for_All(condition)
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
            lblPageCountTop2.Text = objBlogCodes.BuildPager_short(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub



    Public Sub Send_Sms(ByVal Msg As String, ByVal MobNo As String, ByVal UserID As String, ByVal Password As String)
        Dim objSms As New clsSmsCommon
        Dim JobNo, DR, DRR As String
        Dim st, en, Dnd As Integer
        Msg = Server.UrlEncode(Msg)
        Try
            If ChkDnd.Checked = True Then
                Dnd = 1
            Else
                Dnd = 0
            End If

            JobNo = objSms.SendSMS(UserID, Password, MobNo, Msg, , "Y", Dnd)
            DRR = objSms.GetDeliveryReport(UserID, Password, JobNo)
            DR = DRR
            '  LBlMsg.Text = "<br>Your Account " & UserID & " balance is Rs." & objSms.GetBalance(UserID, Password)
            st = InStr(DR, "-", CompareMethod.Text).ToString + 1
            en = InStr(InStr(DR, "-", CompareMethod.Text).ToString + 1, DR, "-", CompareMethod.Text) - st
            If en > 0 Then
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
            LBlMsg.Text = DR
            ' SaveToTable(JobNo, DR, DRR)
        Catch ex As Exception
            LBlMsg.Text = ex.ToString & "<br/> " & DRR

        End Try
        objSms = Nothing
    End Sub

    Public Sub SaveToTable(ByVal Jobno As String, ByVal Status As String, ByVal DRR As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            StrInsert = "insert into SMSLog( SentTo, Message, DdateTime,JobNo,DVReport,DVreal,IP,UserNM ) "
            StrInsert = StrInsert + " Values('" & obj.ClearUpperQMark(txtMob.Text) & "','" & obj.ClearUpperQMark(Txtmsg.Text) & "','" & obj.GetIndianDateTime & "','" & Jobno & "','" & Status & "','" & DRR & "','" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"
            Try
                obj.FireQuery(StrInsert)
            Catch ex As Exception
                LBlMsg.Text = LBlMsg.Text & "<BR>" & ex.ToString & "<hr>"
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

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Dim obj As New clsCommon()
        Dim usernm, password As String
        Try
            usernm = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "UserName")
            password = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "Psw")
            Send_Sms(Txtmsg.Text, "91" & txtMob.Text, usernm, password)
            Cleasr()
        Catch ex As Exception
            LBlMsg.Text = ex.ToString
        End Try
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub Cleasr()
        txtMob.Text = ""
        Txtmsg.Text = ""
        ChkDnd.Checked = False
    End Sub
End Class
