Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_Assignments
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim YrId, Classid As Integer
            Dim obj As New clsCommon
            YrId = obj.GetActiveAcadmicYear
            Classid = obj.GetStudentField_ofStudent_FromParent("StClass", User.Identity.Name, YrId)
            If IsPostBack <> True Then
                GetDataInRepeater(Classid)
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Public Sub GetDataInRepeater(ByVal ClassID As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetAssignments_ForCalss(ClassID)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = NoOFRows
            Dim curPage As Integer
            If Not IsNothing(Request.QueryString("Page")) Then
                curPage = Convert.ToInt32(Request.QueryString("Page"))
                pageNo = curPage
            Else
                curPage = 1
                pageNo = 1
            End If
            PDSource.CurrentPageIndex = curPage - 1
            TotalRec.Text = " <i>Total Assignments: " & IDSett.Tables(0).Rows.Count & "</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Repeater1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles Repeater1.ItemCommand
        Try


            Dim lblSPId As Label = DirectCast(e.Item.FindControl("LblID"), Label)
            Select Case e.CommandName
                Case Is = "ChangePassword"
                    LBLMsgshow.Text = DirectCast(e.Item.FindControl("LBLMsg"), Label).Text
                    If DirectCast(e.Item.FindControl("LBLDload"), Label).Text <> "" Then
                        LblDownload.Text = "<a href='/Download.aspx?Doc=" & DirectCast(e.Item.FindControl("LBLDload"), Label).Text & "' target='_blank' > <img src='/StdImages/download.jpg' border=0 alt='Download' title='Download' /> </a><br>"
                        'LblDownload.Text = DirectCast(e.Item.FindControl("LBLDload"), Label).Text
                    Else
                        LblDownload.Text = ""
                    End If
                    MPPhotosUpload.Show()
            End Select

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Try


            Dim lb As LinkButton = DirectCast(e.Item.FindControl("lbChangePassword"), LinkButton)
            Dim Subgname As Label = DirectCast(e.Item.FindControl("LBLSubjectName"), Label)
            Dim dt As Label = DirectCast(e.Item.FindControl("LBlDate"), Label)
            Dim LBLBy As Label = DirectCast(e.Item.FindControl("LBLBy"), Label)

            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            If rv.Row("Isnew").ToString = "1" Then
                lb.Text = "<b>" & rv.Row("Title").ToString & "</b>"
                Subgname.Text = "<b>" & rv.Row("SubjectName").ToString & "</b>"
                dt.Text = "<b>" & rv.Row("Date1").ToString & "</b>"
                LBLBy.Text = "<b>" & rv.Row("Name").ToString & "</b>"
            Else
                lb.Text = rv.Row("Title").ToString
                Subgname.Text = rv.Row("SubjectName").ToString
                dt.Text = rv.Row("Date1").ToString
                LBLBy.Text = rv.Row("Name").ToString

            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
