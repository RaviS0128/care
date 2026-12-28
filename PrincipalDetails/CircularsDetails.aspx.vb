
Partial Class PrincipalDetails_CircularsDetails
    Inherits System.Web.UI.Page


    Public Sub GetTitleDetails()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from Circulars Where Active=1 and forStudents=1 and CircularId=" & Request.QueryString("CC"))
            While Dreader.Read()
                If IsDBNull(Dreader("Message")) = False Then
                    LBLCircular.Text = Dreader("Message")
                End If
            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            GetTitleDetails()
        End If
    End Sub
End Class
