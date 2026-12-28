Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Student_Circuler_Display
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim YrId As Integer
            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                YrId = obj.GetActiveAcadmicYear
                GetDataInRepeater(YrId)
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetDataInRepeater(ByVal yrid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetCirculars_Active_ForStudents(yrid)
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
            TotalRec.Text = " <i>Total Circulars: " & IDSett.Tables(0).Rows.Count & "</i>"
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
                        LblDownload.Text = "<a href='/main/Download.aspx?Doc=" & DirectCast(e.Item.FindControl("LBLDload"), Label).Text & "' target='_blank' > <img src='/StudentImages/download.jpg' border=0  alt='Download'  title='Download' /> </a><br>"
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
            Dim Slno As Label = DirectCast(e.Item.FindControl("LBlTitle"), Label)
            Dim dt As Label = DirectCast(e.Item.FindControl("LblDate"), Label)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            If rv.Row("Isnew").ToString = "1" Then
                lb.Text = "<b>" & rv.Row("Title").ToString & "</b>"
                Slno.Text = "<b>" & rv.Row("RowNo").ToString & "</b>"
                dt.Text = "<b>" & rv.Row("date1").ToString & "</b>"

            Else
                lb.Text = rv.Row("Title").ToString
                Slno.Text = rv.Row("RowNo").ToString
                dt.Text = rv.Row("date1").ToString
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
