Imports System

' Live bus tracking page. The map and the live data are handled by JavaScript and Bus/BusLive.ashx,
' so this page only makes sure that the visitor is logged in.
Partial Class ParentDetails_Track_Bus
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not Request.IsAuthenticated Then
            Response.Redirect("~/Default.aspx")
        End If
    End Sub

End Class
