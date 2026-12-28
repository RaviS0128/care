Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_SchoolDetails_Add_Class_Teachers
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack <> True Then
            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstTeacher, "Select * from Teachers where active=1 order by FirstName,sid", "Name", "SId")
            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by slno", "ClassName", "CLassID")

            If Not Request.QueryString("Delete") = "" Then
                obj.FireQuery("Delete from ClassTeachers where Rid=" & Request.QueryString("Delete"))
            End If
            obj.CloseConnection()
            obj = Nothing
            GetDataInRepeater()
        End If
    End Sub
    Public Sub GetDataInRepeater()
        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 50
        Dim NoOfCounter As Integer = 3
        IDSett = objBlogCodes.GetAllCLassTeachers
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
        TotalRec.Text = " <i>Total Records: " & IDSett.Tables(0).Rows.Count & "</i>"
        lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()
    End Sub
    Public Sub SaveToTable()

        Dim obj As New clsCommon()
        Dim StrInsert As String
        Dim Active As Integer
        Dim Aid As Integer
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear



        obj.FireQuery("Delete from ClassTeachers where ClassId=" & LstClass.SelectedValue)
        LblMsg.Text = ""
        Aid = obj.GetMaxID("ClassTeachers", "Rid")
        Lblid.Text = Aid

        StrInsert = "insert into ClassTeachers(YrID,TeacherId, ClassId,Rid )" & _
       " Values(" & YrId & "," & LstTeacher.SelectedValue & "," & LstClass.SelectedValue & "," & Aid & ")"




        Try
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing
            Response.Redirect("Add-Class-Teachers.aspx")
        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try

    End Sub

    Protected Sub BTNCreateTimetable_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BTNCreateTimetable.Click
        SaveToTable()
    End Sub
End Class
