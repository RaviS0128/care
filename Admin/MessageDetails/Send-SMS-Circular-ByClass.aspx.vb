Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls
Imports System.Net.Mail
Imports System.IO
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System
Imports System.Web
Imports System.Configuration
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls.WebParts
Imports System.Net
Partial Class Admin_MessageDetails_Send_SMS_Circular_ByClass
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                GetAllClass()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllClass()
        Try

            Dim obj As New clsCommon()
            Dim Yrid As Integer
            Yrid = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select CLassID ,(Class_Name +' '+ Section)as Classnm FROM class where yrid=" & Yrid & "  order by slno", "Classnm", "CLassID")

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsend_Click(sender As Object, e As EventArgs) Handles btnsend.Click
        Try
        
        Dim obj As clsCommon
            Dim userId As String
        Dim password As String
        userId = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "UserName")
        password = obj.GetFieldFromTable("Select * from SMSUSER where Active=1", "Psw")
            SendMessage(userId, password)
        Catch ex As Exception

        End Try
    End Sub
    Public Sub SendMessage(ByVal userId As String, ByVal password As String)
        Try
            Dim objSms As New clsSmsCommon
            Dim obj As New clsCommon()
            Dim ds As New DataSet
            Dim intClassId As Integer
            Dim strurl As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Dim objReader1 As StreamReader
            Dim GroupNo, Dnd As Integer
            Dim sendsmsNo As String
            Dim fathername As String
            Dim Message As String = txtwritesms.Text
            intClassId = LstClass.SelectedValue
            ds = obj.GetPNumberByClassId(intClassId, YrId)
            If (ds.Tables(0).Rows.Count > 0) Then
                For Each dr As DataRow In ds.Tables(0).Rows
                    Dim PMobileNo As String = ""
                    PMobileNo = dr("StContact").ToString()
                    fathername = dr("fathername").ToString()
                    sendsmsNo = objSms.SendSMS(userId, password, PMobileNo, Message, , "Y", Dnd)
                    Send_Sms(Message, PMobileNo, userId, password, fathername, sendsmsNo, Dnd)
                Next
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub Send_Sms(ByVal Msg As String, ByVal MobNo As String, ByVal UserID As String, ByVal Password As String, ByVal Person As String, ByVal sendsmsNo As String, Optional ByVal Dnd As Integer = 0)
        Try

            Dim objSms As New clsSmsCommon
            Dim JobNo, DR, DRR As String
            Dim st, en As Integer
            Msg = Server.UrlEncode(Msg)
            Try

                DRR = objSms.GetDeliveryReport(UserID, Password, sendsmsNo)
                DR = DRR
                ' Dim strbalance As String = objSms.GetBalance(UserID, Password)

                ' LblMsg.Text = "<br>Your Account " & UserID & " balance is Rs." & strbalance
                st = InStr(DR, "-", CompareMethod.Text).ToString + 1
                en = InStr(InStr(DR, "-", CompareMethod.Text).ToString + 1, DR, "-", CompareMethod.Text) - st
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
                        DR = "Messages Sent Successfully."
                    End If
                    If Val(DR) = 10 Then
                        DR = "Opted Out Mobile Number"
                    End If
                    If Val(DR) = 11 Then
                        DR = "Invalid Mobile Number"
                    End If
                End If
                LblMsg.Text = DR
                SaveToTable(Msg, sendsmsNo, DR, DRR, MobNo, Person)
            Catch ex As Exception
                LblMsg.Text = ex.ToString

            End Try
            objSms = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal Message As String, ByVal Jobno As String, ByVal Status As String, ByVal DRR As String, ByVal MobileNo As String, ByVal Person As String)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String

            StrInsert = "insert into SMSLog( SentTo, Message, DdateTime,JobNo,DVReport,DVreal,PersonName,IP,UserNM ) "
            StrInsert = StrInsert + " Values('" & obj.ClearUpperQMark(MobileNo) & "','" & Server.UrlDecode(obj.ClearUpperQMark(Message)) & "','" & obj.GetIndianDateTime & "','" & Jobno & "','" & Status & "','" & DRR & "','" & obj.ClearUpperQMark(Person) & "','" & Request.ServerVariables("REMOTE_ADDR") & "','" & User.Identity.Name & "')"

            Try
                obj.FireQuery(StrInsert)
            Catch ex As Exception
                LblMsg.Text = LblMsg.Text & "<BR>" & ex.ToString & "<hr>"
            End Try

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    
End Class
