
Imports System
Imports System.Net
Imports System.IO
Imports System.Text
Imports System.Configuration
Imports Newtonsoft.Json

Public Class NotificationHelper

    Public Shared Function SendNotificationToTeacher(
    ByVal teacherUser As String,
    ByVal title As String,
    ByVal message As String,
    ByVal notificationType As String,
    ByVal recordID As String,
    ByVal createdBy As String
) As String

        Dim apiUrl As String =
        ConfigurationManager.AppSettings("NotificationApiUrl")

        Dim apiKey As String =
        ConfigurationManager.AppSettings("NotificationApiKey")

        If String.IsNullOrWhiteSpace(apiUrl) OrElse
       String.IsNullOrWhiteSpace(apiKey) Then

            Throw New Exception("Notification API configuration missing.")
        End If

        If String.IsNullOrWhiteSpace(teacherUser) Then
            Throw New Exception("Teacher Login ID is required.")
        End If

        Dim data As New Dictionary(Of String, Object) From {
        {"Title", title},
        {"Message", message},
        {"Type", notificationType},
        {"RecipientType", "Teacher"},
        {"TeacherUser", teacherUser},
        {"RecordID", recordID},
        {"CreatedBy", createdBy}
    }

        Dim json As String =
        JsonConvert.SerializeObject(data)

        Dim bytes As Byte() =
        Encoding.UTF8.GetBytes(json)

        Dim request As HttpWebRequest =
        CType(WebRequest.Create(apiUrl), HttpWebRequest)

        request.Method = "POST"
        request.ContentType = "application/json"
        request.Headers.Add("X-API-KEY", apiKey)
        request.Timeout = 30000
        request.ReadWriteTimeout = 30000
        request.ContentLength = bytes.Length

        Using requestStream As Stream = request.GetRequestStream()
            requestStream.Write(bytes, 0, bytes.Length)
        End Using

        Using response As HttpWebResponse =
        CType(request.GetResponse(), HttpWebResponse)

            Using reader As New StreamReader(response.GetResponseStream())
                Return reader.ReadToEnd()
            End Using

        End Using

    End Function
    Public Shared Function RetryFailedNotifications(
        ByVal notificationID As Long) As String

        Try
            Dim apiUrl As String =
                ConfigurationManager.AppSettings("NotificationRetryApiUrl")

            Dim apiKey As String =
                ConfigurationManager.AppSettings("NotificationApiKey")

            If String.IsNullOrWhiteSpace(apiUrl) OrElse
               String.IsNullOrWhiteSpace(apiKey) Then

                Throw New Exception("Retry API URL or API Key is missing in Web.config.")

            End If

            apiUrl = apiUrl.TrimEnd("/"c) & "/" &
                     notificationID.ToString()

            Dim request As HttpWebRequest =
                CType(WebRequest.Create(apiUrl), HttpWebRequest)

            request.Method = "POST"
            request.ContentType = "application/json"
            request.Headers.Add("X-API-KEY", apiKey)
            request.Timeout = 120000

            Dim jsonData As Byte() = Encoding.UTF8.GetBytes("{}")

            request.ContentLength = jsonData.Length

            Using requestStream As Stream = request.GetRequestStream()
                requestStream.Write(jsonData, 0, jsonData.Length)
            End Using

            Using response As HttpWebResponse =
                CType(request.GetResponse(), HttpWebResponse)

                Using reader As New StreamReader(response.GetResponseStream())
                    Return reader.ReadToEnd()
                End Using

            End Using

        Catch ex As WebException

            Dim errorText As String = ex.Message

            If ex.Response IsNot Nothing Then
                Using reader As New StreamReader(ex.Response.GetResponseStream())
                    errorText = reader.ReadToEnd()
                End Using
            End If

            Throw New Exception("Retry API Error: " & errorText)

        Catch ex As Exception

            Throw New Exception("Retry Error: " & ex.Message)

        End Try

    End Function

    Public Shared Function SendNotificationToStudent(
    ByVal StudentID As Integer,
    ByVal YrId As Integer,
    ByVal Title As String,
    ByVal Body As String,
    ByVal NotificationType As String,
    ByVal RecordID As String,
    ByVal CreatedBy As String
) As String

        Dim apiUrl As String =
        ConfigurationManager.AppSettings("NotificationApiUrl")

        Dim apiKey As String =
        ConfigurationManager.AppSettings("NotificationApiKey")

        Dim requestData As New Dictionary(Of String, Object)

        requestData.Add("RecipientType", "Student")
        requestData.Add("StudentID", StudentID)
        requestData.Add("YrId", YrId)
        requestData.Add("Title", Title)
        requestData.Add("Message", Body)
        requestData.Add("Type", NotificationType)
        requestData.Add("RecordID", RecordID)
        requestData.Add("CreatedBy", CreatedBy)

        Dim json As String =
        Newtonsoft.Json.JsonConvert.SerializeObject(requestData)

        Dim request As System.Net.HttpWebRequest =
        CType(System.Net.WebRequest.Create(apiUrl), System.Net.HttpWebRequest)

        request.Method = "POST"
        request.ContentType = "application/json"
        request.Headers.Add("X-API-KEY", apiKey)
        request.Timeout = 30000

        Dim bytes As Byte() =
        System.Text.Encoding.UTF8.GetBytes(json)

        request.ContentLength = bytes.Length

        Using stream As System.IO.Stream = request.GetRequestStream()
            stream.Write(bytes, 0, bytes.Length)
        End Using

        Using response As System.Net.HttpWebResponse =
        CType(request.GetResponse(), System.Net.HttpWebResponse)

            Using reader As New System.IO.StreamReader(response.GetResponseStream())

                Return reader.ReadToEnd()

            End Using

        End Using

    End Function

    Public Shared Function SendStudentAttendanceNotification(
    ByVal studentID As Integer,
    ByVal yrID As Integer,
    ByVal attendanceStatus As Integer,
    ByVal attendanceDate As String,
    ByVal createdBy As String
) As String

        Dim apiUrl As String =
        ConfigurationManager.AppSettings("NotificationApiUrl")

        Dim apiKey As String =
        ConfigurationManager.AppSettings("NotificationApiKey")

        Dim statusText As String = ""

        If attendanceStatus = 1 Then
            statusText = "Present"
        ElseIf attendanceStatus = 2 Then
            statusText = "Absent"
        Else
            Return ""
        End If

        Dim notificationTitle As String = "School Care - Attendance"

        Dim notificationMessage As String =
        "Today Your Child is " & statusText &
        ". Date: " & attendanceDate

        Dim data As New Dictionary(Of String, Object) From {
        {"Title", notificationTitle},
        {"Message", notificationMessage},
        {"Type", "Attendance"},
        {"RecipientType", "Student"},
        {"StudentID", studentID},
        {"YrId", yrID},
        {"RecordID", studentID.ToString() & "-" & attendanceDate},
        {"CreatedBy", createdBy}
    }

        Dim json As String =
        Newtonsoft.Json.JsonConvert.SerializeObject(data)

        Dim bytes As Byte() =
        System.Text.Encoding.UTF8.GetBytes(json)

        Dim request As System.Net.HttpWebRequest =
        CType(System.Net.WebRequest.Create(apiUrl),
              System.Net.HttpWebRequest)

        request.Method = "POST"
        request.ContentType = "application/json"
        request.Headers.Add("X-API-KEY", apiKey)
        request.Timeout = 30000
        request.ContentLength = bytes.Length

        Using requestStream As System.IO.Stream = request.GetRequestStream()
            requestStream.Write(bytes, 0, bytes.Length)
        End Using

        Using response As System.Net.HttpWebResponse =
        CType(request.GetResponse(), System.Net.HttpWebResponse)

            Using reader As New System.IO.StreamReader(response.GetResponseStream())
                Return reader.ReadToEnd()
            End Using

        End Using

    End Function
    Public Shared Function SendAllParentsNotification(
    ByVal title As String,
    ByVal message As String,
    ByVal notificationType As String,
    ByVal recordID As String,
    ByVal createdBy As String
) As String

        Dim apiUrl As String = ConfigurationManager.AppSettings("NotificationApiUrl")
        Dim apiKey As String = ConfigurationManager.AppSettings("NotificationApiKey")

        If String.IsNullOrWhiteSpace(apiUrl) OrElse String.IsNullOrWhiteSpace(apiKey) Then
            Throw New Exception("Notification API configuration missing.")
        End If

        Dim data As New Dictionary(Of String, Object) From {
        {"Title", title},
        {"Message", message},
        {"Type", notificationType},
        {"RecipientType", "All"},
        {"RecordID", recordID},
        {"CreatedBy", createdBy}
    }

        Dim json As String = Newtonsoft.Json.JsonConvert.SerializeObject(data)
        Dim bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(json)

        Dim request As System.Net.HttpWebRequest =
        CType(System.Net.WebRequest.Create(apiUrl), System.Net.HttpWebRequest)

        request.Method = "POST"
        request.ContentType = "application/json"
        request.Headers.Add("X-API-KEY", apiKey)
        request.Timeout = 30000
        request.ReadWriteTimeout = 30000
        request.ContentLength = bytes.Length

        Using requestStream As System.IO.Stream = request.GetRequestStream()
            requestStream.Write(bytes, 0, bytes.Length)
        End Using

        Using response As System.Net.HttpWebResponse =
        CType(request.GetResponse(), System.Net.HttpWebResponse)

            Using reader As New System.IO.StreamReader(response.GetResponseStream())
                Return reader.ReadToEnd()
            End Using
        End Using

    End Function
    Public Shared Function SendClassNotification(
        ByVal classID As Integer,
        ByVal yrID As Integer,
        ByVal title As String,
        ByVal message As String,
        ByVal notificationType As String,
        ByVal recordID As String,
        ByVal createdBy As String
    ) As String

        Dim apiUrl As String =
            ConfigurationManager.AppSettings("NotificationApiUrl")

        Dim apiKey As String =
            ConfigurationManager.AppSettings("NotificationApiKey")

        If String.IsNullOrWhiteSpace(apiUrl) OrElse
           String.IsNullOrWhiteSpace(apiKey) Then

            Throw New Exception("Notification API configuration missing.")

        End If

        Dim data As New Dictionary(Of String, Object) From {
            {"Title", title},
            {"Message", message},
            {"Type", notificationType},
            {"RecipientType", "Class"},
            {"ClassID", classID},
            {"YrId", yrID},
            {"RecordID", recordID},
            {"CreatedBy", createdBy}
        }

        Dim json As String = JsonConvert.SerializeObject(data)
        Dim bytes As Byte() = Encoding.UTF8.GetBytes(json)

        Dim request As HttpWebRequest =
            CType(WebRequest.Create(apiUrl), HttpWebRequest)

        request.Method = "POST"
        request.ContentType = "application/json"
        request.Headers.Add("X-API-KEY", apiKey)
        request.Timeout = 30000
        request.ReadWriteTimeout = 30000
        request.ContentLength = bytes.Length

        Using requestStream As Stream = request.GetRequestStream()
            requestStream.Write(bytes, 0, bytes.Length)
        End Using

        Using response As HttpWebResponse =
            CType(request.GetResponse(), HttpWebResponse)

            Using reader As New StreamReader(response.GetResponseStream())
                Return reader.ReadToEnd()
            End Using

        End Using

    End Function

End Class
