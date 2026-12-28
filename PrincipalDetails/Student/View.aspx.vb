Imports System.Data


Partial Class ViewNotice
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        getdatasingle()
    End Sub
    Public Sub getdatasingle()
        Dim dt As New DataTable
        Dim obj As New Notice
        Try

            dt = obj.GetAllNoticeDetails(Request.QueryString("News_Id"))
            If dt.Rows.Count > 0 Then
                lblheading.Text = dt.Rows(0)("Nheading").ToString
                lblnotice.Text = dt.Rows(0)("NAllNotice").ToString
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
