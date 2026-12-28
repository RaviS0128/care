Imports System
Imports System.Data

Partial Class admin_notices
    Inherits System.Web.UI.Page
    Public Shared type As Integer


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try

            Getdata()
            If Not IsPostBack = True Then
                type = 0
                If Not Request.QueryString("Edite") = "" Then
                    type = 1
                    Update(Request.QueryString("Edite"))
                ElseIf Not Request.QueryString("Delete") = "" Then
                    Dim obj As New objcoNoticen
                    obj.ExeFireQuery("delete from News_Notice_Table where News_Id=" & Request.QueryString("Delete"))

                    Response.Redirect("/admin/NewSaveNotices.aspx")
                    obj.CloseConnection()

                End If
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub save_btn_Click(sender As Object, e As EventArgs) Handles save_btn.Click
        Try
            savedataindatabase()
            Getdata()
            clean()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub Getdata()
        Try

            Dim ds As New DataSet
            Dim obj As New objcoNoticen
            ds = obj.Getdataforrepeater()
            obj.CloseConnection()
            If ds.Tables.Count > 0 Then
                Repeater1.DataSource = ds
                Repeater1.DataBind()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Sub Update(ByVal id As String)
        Try

            Dim ds As New DataSet
            Dim obj As New objcoNoticen
            ds = obj.GetdatabyId(id)
            obj.CloseConnection()
            If ds.Tables(0).Rows.Count > 0 Then
                txtdate.Text = ds.Tables(0).Rows(0)("Updatedate").ToString()
                txtediter.Content = ds.Tables(0).Rows(0)("NAllNotice").ToString()
                txtnewsheading.Text = ds.Tables(0).Rows(0)("NHeading").ToString()
                If Not ds.Tables(0).Rows(0)("NoticeType") = "" Then
                    lblpath.Text = "../DownLoadData/" & ds.Tables(0).Rows(0)("NoticeType")
                Else
                    lblpath.Text = ""
                End If

                If ds.Tables(0).Rows(0)("action") = 1 Then
                    chkactive.Checked = True
                Else
                    chkactive.Checked = False
                End If


            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub savedataindatabase()
        Try

            Dim obj As New objcoNoticen
            Dim StrFilename As String = ""
            Dim DownProdActive As Integer = 0
            Dim strNews As String = ""
            Dim Editer As String = ""
            Dim head As String = ""
            For m As Integer = 1 To txtediter.Content.Length
                If Mid(txtediter.Content, m, 1) <> Chr(39) Then
                    Editer = Editer & Mid(txtediter.Content, m, 1)
                Else
                    Editer = Editer & Chr(39) & Chr(39)
                End If
            Next
            For m As Integer = 1 To txtnewsheading.Text.Length
                If Mid(txtnewsheading.Text, m, 1) <> Chr(39) Then
                    head = head & Mid(txtnewsheading.Text, m, 1)
                Else
                    head = head & Chr(39) & Chr(39)
                End If
            Next
            If Not fileDownload.FileName = "" Then
                StrFilename = fileDownload.FileName
                fileDownload.SaveAs(Server.MapPath("../DownLoadData/" & fileDownload.FileName))
            ElseIf Not lblpath.Text = "" Then
                StrFilename = System.IO.Path.GetFileName(lblpath.Text)
            End If
            Dim Action As Integer
            If chkactive.Checked = True Then
                Action = 1
            Else
                Action = 0
            End If
            Dim noticeID As Integer = 0

            If type = 1 Then

                ' Existing Notice Update
                strNews = "UPDATE News_Notice_Table SET " &
              "Updatedate='" & txtdate.Text & "', " &
              "NAllNotice='" & Editer & "', " &
              "Nheading='" & head & "', " &
              "NoticeType='" & StrFilename & "', " &
              "action=" & Action &
              " WHERE News_Id=" & Request.QueryString("Edite")

                obj.ExeFireQuery(strNews)

            ElseIf type = 0 Then

                ' New Notice Insert and get actual News_Id
                Dim noticeDate As DateTime

                If Not DateTime.TryParse(txtdate.Text, noticeDate) Then
                    Throw New Exception("Please enter a valid notice date.")
                End If

                noticeID = obj.InsertNewsNotice(
        noticeDate,
        Editer,
        head,
        StrFilename,
        Action
    )

                ' Send notification only for active new notice
                If noticeID > 0 AndAlso Action = 1 Then

                    Try
                        SendNoticeNotification(
                noticeID,
                head
            )

                    Catch notificationEx As Exception

                        ' Notice save rahega, notification failure se save cancel nahi hoga
                        System.Diagnostics.Debug.WriteLine(
                "Notice Push Notification Error: " &
                notificationEx.Message
            )

                    End Try

                End If

            End If

            obj.CloseConnection()

            Response.Redirect("NewSaveNotices.aspx", False)
            Context.ApplicationInstance.CompleteRequest()

        Catch ex As Exception

        End Try
    End Sub
    Private Sub SendNoticeNotification(
    ByVal noticeID As Integer,
    ByVal heading As String
)

        Dim apiUrl As String =
        ConfigurationManager.AppSettings("NotificationApiUrl")

        Dim apiKey As String =
        ConfigurationManager.AppSettings("SchoolCareNotificationApiKey")

        If String.IsNullOrWhiteSpace(apiUrl) OrElse
       String.IsNullOrWhiteSpace(apiKey) Then

            Throw New Exception("Notification API configuration missing.")
        End If

        Dim shortMessage As String =
        "New school notice: " & heading &
        ". Please open School Care App to read the complete notice."

        Dim notificationData = New With {
        .Title = "New School Notice",
        .Message = shortMessage,
        .Type = "Notice",
        .RecipientType = "All",
        .RecordID = noticeID.ToString(),
        .CreatedBy = "Admin"
    }

        Dim jsonData As String =
        Newtonsoft.Json.JsonConvert.SerializeObject(notificationData)

        Dim data As Byte() =
        System.Text.Encoding.UTF8.GetBytes(jsonData)

        Dim request As System.Net.HttpWebRequest =
        CType(System.Net.WebRequest.Create(apiUrl),
              System.Net.HttpWebRequest)

        request.Method = "POST"
        request.ContentType = "application/json"
        request.Headers.Add("X-API-KEY", apiKey)
        request.ContentLength = data.Length
        request.Timeout = 15000

        Using stream As System.IO.Stream = request.GetRequestStream()
            stream.Write(data, 0, data.Length)
        End Using

        Using response As System.Net.HttpWebResponse =
        CType(request.GetResponse(), System.Net.HttpWebResponse)

            Using reader As New System.IO.StreamReader(response.GetResponseStream())
                Dim responseText As String = reader.ReadToEnd()
                System.Diagnostics.Debug.WriteLine(
                "Notice Notification Response: " & responseText)
            End Using

        End Using

    End Sub
    Public Sub clean()
        Try

            txtdate.Text = ""
            txtnewsheading.Text = ""
            txtediter.Content = ""
            chkactive.Checked = False

        Catch ex As Exception

        End Try
    End Sub
End Class
