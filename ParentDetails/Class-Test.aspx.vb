Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_Class_Test
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim YrId, StId As Integer
            Dim obj As New clsCommon
            YrId = obj.GetActiveAcadmicYear
            StId = obj.GetStudentField_ofStudent_FromParent("STId", User.Identity.Name, YrId)

            If IsPostBack <> True Then
                GetDataInRepeater(StId, YrId)
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Public Sub GetDataInRepeater(ByVal Stid As Integer, ByVal YrID As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 20
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetMyTests(Stid, YrID)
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
            ' TotalRec.Text = " (<i>Total Assignments: " & IDSett.Tables(0).Rows.Count & ")</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try

    End Sub


    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Try

            Dim obj As New clsCommon
            Dim LBLPer As Label = DirectCast(e.Item.FindControl("LBLPer"), Label)
            Dim LBLMarks As Label = DirectCast(e.Item.FindControl("lblMarks"), Label)
            Dim LBLTeacher As Label = DirectCast(e.Item.FindControl("LBLTeacher"), Label)

            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            LBLPer.Text = Math.Round((Val(rv.Row("Mark").ToString) / Val(rv.Row("MaxMarks").ToString)) * 100, 2)
            If Val(rv.Row("Mark").ToString) < Val(rv.Row("PassMarks").ToString) Then
                LBLMarks.ForeColor = Drawing.Color.Red
            End If
            LBLTeacher.Text = obj.GetTeacherName(rv.Row("ClassId").ToString, rv.Row("SubjectId").ToString)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
