Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MessageDetails_Sms_Uses_Report
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Shared date1 As String = ""
    Public Shared date2 As String = ""
    Public Shared sqlquery As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon
        If IsPostBack <> True Then

            If sqlquery <> "" Then
                GetDataInRepeater(sqlquery)
                txtdatefrom.Text = date1
                txtdateTo.Text = date2
                'LBLMsg.Text = sqlquery
            Else
                GetDataInRepeater("SELECT * from SMSLog order by smsid desc")
                txtdatefrom.Text = obj.GetIndianDateTime.ToString("MM/dd/yyyy")
                txtdateTo.Text = obj.GetIndianDateTime.ToString("MM/dd/yyyy")
                'LBLMsg.Text = "NEW"
            End If

        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetDataInRepeater(ByVal sqlstring As String)

        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon
        Dim NoOFRows As Integer = 100
        Dim NoOfCounter As Integer = 6
        IDSett = objBlogCodes.GetMessageLog(sqlstring)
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
    End Sub

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Dim str As String
        Dim objBlogCodes As New clsCommon
        If txtdatefrom.Text <> "" Then
            If TxtMob.Text = "" Then
                str = "SELECT *  FROM SMSLog   where  CONVERT(VARCHAR(10), DdateTime, 101)  >= CONVERT(VARCHAR(10), '" & txtdatefrom.Text & "', 101) and CONVERT(VARCHAR(10), DdateTime, 101)  <= CONVERT(VARCHAR(10), '" & txtdateTo.Text & "', 101) order by smsid desc"
            Else
                str = "SELECT *  FROM SMSLog   where  CONVERT(VARCHAR(10), DdateTime, 101)  >= CONVERT(VARCHAR(10), '" & txtdatefrom.Text & "', 101) and CONVERT(VARCHAR(10), DdateTime, 101)  <= CONVERT(VARCHAR(10), '" & txtdateTo.Text & "', 101) and SentTo like('" & objBlogCodes.ClearUpperQMark(TxtMob.Text) & "%') order by smsid desc"
            End If

        Else
            If TxtMob.Text = "" Then
                str = "SELECT *  FROM SMSLog  order by smsid desc"
            Else
                str = "SELECT *  FROM SMSLog where SentTo='" & objBlogCodes.ClearUpperQMark(TxtMob.Text) & "' order by smsid desc"
            End If

        End If
        sqlquery = str
        date1 = txtdatefrom.Text
        date2 = txtdateTo.Text
        GetDataInRepeater(str)
        ' LBLMsg.Text = txtdatefrom.Text
        objBlogCodes.CloseConnection()
        objBlogCodes = Nothing
    End Sub

    Protected Sub SaveButton_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Load

    End Sub

    Protected Sub SaveButton0_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton0.Click
        Dim str As String
        Dim objSms As New clsSmsCommon
        Dim obj As New clsCommon
        Dim JobNo, DR, DRR, usernm, password As String
        Dim IDSett As New DataSet
        Dim st, en As Integer
        str = "SELECT *  FROM SMSLog  where DVReport='0' order by smsid desc"
        IDSett = obj.GetDataFromTable(str)
        usernm = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "UserName")
        password = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "Psw")

        If IDSett.Tables(0).Rows.Count > 0 Then
            For i = 0 To IDSett.Tables(0).Rows.Count - 1
                JobNo = IDSett.Tables(0).Rows(i)("JobNo").ToString
                DRR = objSms.GetDeliveryReport(usernm, password, JobNo)
                DR = DRR
                '  LBlMsg.Text = "<br>Your Account " & UserID & " balance is Rs." & objSms.GetBalance(UserID, Password)
                st = InStr(DR, "-", CompareMethod.Text).ToString + 1
                en = InStr(InStr(DR, "-", CompareMethod.Text).ToString + 1, DR, "-", CompareMethod.Text) - st
                Try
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

                    obj.FireQuery("update SMSLog set DVReport='" & DR & "', DVreal='" & DRR & "' where JobNo='" & JobNo & "'")
                Catch ex As Exception
                    LBLMsg.Text = ex.ToString & " <br> DR=" & DR & "<br>" & DRR
                End Try

                'objMailbox.FireQuery(Iquery)
            Next
        End If
        ' LBLMsg.Text = txtdatefrom.Text
        obj.CloseConnection()
        obj = Nothing
        objSms = Nothing
    End Sub
End Class
