Imports System
Imports System.Configuration
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls
Imports System.Net.Mail
Imports System.Net
Partial Class _Default
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim Strloging As String = ""
            If Not Request.QueryString("ReturnUrl") = "" Then
                Strloging = Request.QueryString("ReturnUrl")
            End If

            If User.IsInRole("Principal") Then
                Response.Redirect("/PrincipalDetails/Default.aspx")
            End If
            If User.IsInRole("Parent") Then
                SaveToTable("Parent")
                Response.Redirect("/ParentDetails/Default.aspx")
            End If
            If User.IsInRole("Teacher") Then
                SaveToTable("Teacher")
                Response.Redirect("/TeacherDetails/Default.aspx")
            End If
            If User.IsInRole("Student") Then
                SaveToTable("Student")
                Response.Redirect("/Student/Default.aspx")
            End If
           
            If User.IsInRole("Admin") Then
                SaveToTable("Admin")
                Response.Redirect("/Admin/Default.aspx")
            End If
           
           

            LoginBox.FailureText = "Invalid entery please try again. "
        Catch ex As Exception

        End Try

    End Sub
    Public Sub SaveToTable(ByVal RoleName As String)
        Try
            Dim MyIP As String = ""
            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim Aid As Integer
            MyIP = Request.ServerVariables("REMOTE_ADDR")

            lblmsg.Text = ""
            Aid = obj.GetMaxID("VisitingUserDetails", "ID")

            StrInsert = "insert into VisitingUserDetails(ID,Username, UserType,FromIp,LogindateTime )" & _
           " Values(" & Aid & ",'" & User.Identity.Name & "','" & RoleName & "','" & MyIP & "','" & obj.GetIndianDateTime() & "')"
            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing

            Catch ex As Exception
                obj.CloseConnection()
                obj = Nothing

            End Try

        Catch ex As Exception

        End Try
    End Sub

End Class
