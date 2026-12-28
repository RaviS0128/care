Imports Microsoft.VisualBasic
Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.IO
Imports System.Net
Imports System.Web.UI.Page
Public Class clsSmsClass
    Private objProxy1 As WebProxy = Nothing
    Public Function SendSMS(ByVal User As String, ByVal password As String, ByVal Mobile_Number As String, ByVal Message As String) As String
        Try
            Dim client As WebClient = New WebClient()
            Dim stringpost As String
            password = ""
            User = ""
            stringpost = "http://sms.osrinfotech.in/rest/services/sendSMS/sendGroupSms?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&message=" & Message & "&senderId=OSRBPL&routeId=1&mobileNos=" & Mobile_Number & "&smsContentType=english"
            'stringpost = "user1=" & User & "&pwd1=" & password & "&senderid=p&mobileno=" & Mobile_Number & "&msgtext=" & Message
            Dim baseurl As String = "#?" & stringpost
            Dim data As Stream = client.OpenRead(baseurl)
            Dim reader As StreamReader = New StreamReader(data)
            Dim s As String = reader.ReadToEnd()
            data.Close()
            reader.Close()
            SendSMS = s & " " & baseurl

        Catch ex As Exception

        End Try
    End Function
End Class

