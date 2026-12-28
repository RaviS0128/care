Imports System
Imports System.Data
Imports System.Configuration
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Data.SqlClient
Partial Class _Downloads
    Inherits System.Web.UI.Page
    Public i As Integer = 0
    Public iii As Integer = 1
    Public Shared Pg As Integer
    Public Shared cnt As Integer
    Dim ar(900) As Integer

    Sub DownloadAttachment(ByVal str As String)
        Dim sAttachmentFileName As String = "1.gif"
        Dim sFilePath As String = "~/DownLoadData/" & str
        Dim path As String = Server.MapPath(sFilePath)
        Dim file As System.IO.FileInfo = New System.IO.FileInfo(path)
        Response.Write(file.Name)
        Response.Clear()
        Response.AppendHeader("content-disposition", "attachment; filename=" + file.Name)
        Response.AddHeader("Content-Length", file.Length.ToString())
        Response.ContentType = "application/octet-stream"
        Response.WriteFile(sFilePath)
        Response.Flush()
        Response.End()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Request.QueryString("Doc") = "" Then
            Try
                DownloadAttachment(Request.QueryString("Doc"))
            Catch ex As Exception
                Response.Write(ex.ToString)
            End Try
        End If
    End Sub
End Class
