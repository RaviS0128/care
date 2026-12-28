Imports System.Data

Partial Class Notice1
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try

            GetAllNotice()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllNotice()
        Try
            Dim objNews As New Notice
            Dim dt As DataTable
            dt = objNews.GetAllNewsNotice()
            Dim row As DataRow
            lblnoticedays.Text = "<ul>"
            For Each row In dt.Rows

                If (row("NoticeType").ToString() = "") Then
                    lblnoticedays.Text += "<li style='height:70px; width:100%; float:left;'>"
                    lblnoticedays.Text += "<div>"

                    lblnoticedays.Text += "</div><div class='news-right'>" & objNews.wordwrap(row("Nheading"), 70) & ""

                    lblnoticedays.Text += " </div><div style='float:right; margin-top:-20px; margin-right:20px;'><a href='/TeacherDetails/View.aspx?News_Id=" & row("News_Id") & "' style='verticle-align:center;font-size:12px;text-decoration:none; color:#A60000; font-style:italic;'>&nbsp;Read More...</a></div>"
                    lblnoticedays.Text += "<div class='news-right'>" & objNews.wordwrap(row("NAllNotice"), 70) & "</div>"
                    lblnoticedays.Text += "</li>"
                Else
                    lblnoticedays.Text += "<li style='height:70px'>"
                    lblnoticedays.Text += "<div>"

                    lblnoticedays.Text += "</div><div class='news-right'>" & objNews.wordwrap(row("Nheading"), 70) & ""
                    lblnoticedays.Text += " </div><div style='float:right; margin-top:-20px; margin-right:20px;'><a href='/Download.aspx?file=" & row("NoticeType") & "' style='verticle-align:center;ont-size:12px;text-decoration:none; color:#A60000; font-style:italic;'>&nbsp;Download...</a></div>"
                    lblnoticedays.Text += "<div class='news-right'>" & objNews.wordwrap(row("NAllNotice"), 70) & "</div>"
                    lblnoticedays.Text += "</li>"
                End If

            Next
            lblnoticedays.Text += "</ul>"
        Catch ex As Exception
        End Try
    End Sub
    Public Function datetimeformate(ByVal tt As DateTime) As String

        If tt.Date.Day = 1 Or tt.Date.Day = 21 Or tt.Date.Day = 31 Then
            Return "st"
        Else
            If tt.Date.Day = 2 Or tt.Date.Day = 22 Then
                Return "nd"
            Else
                If tt.Date.Day = 3 Or tt.Date.Day = 23 Then
                    Return "rd"
                Else
                    Return "th"
                End If
            End If
        End If
    End Function
End Class
