
Partial Class Student_StudentsDetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                If Request.QueryString("Id") <> "" Then
                    GetTeacher_details(Request.QueryString("Id"))


                    LBLSendSMS.Text = "<a href='Send-Message-Single.aspx?ToId=" & Request.QueryString("Id") & "&tsp=2' > Send Sms </a>"
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTeacher_details(ByVal loginid As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            Dreader = obj.FatchDataFromTable("Select * from ViewStudentMstClass Where STLoginId='" & loginid & "' and Yrid=" & YrId)

            While Dreader.Read()
                '<a href='SendMessageSingle.aspx?ToId=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "&tsp=1'

                If IsDBNull(Dreader("Photo")) = False Then
                    Image1.ImageUrl = "/StdImages/" & Dreader("Photo")
                End If

                If IsDBNull(Dreader("StName")) = False Then
                    LBLNAme.Text = Dreader("StName")

                End If

                If IsDBNull(Dreader("DDOB")) = False Then
                    LBLDOB.Text = Dreader("DDOB")
                End If

                If IsDBNull(Dreader("FatherName")) = False Then
                    LBLFatherName.Text = Dreader("FatherName")
                End If



            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
