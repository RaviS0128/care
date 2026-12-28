Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_StudentDetails_Assign_RollNo
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        If IsPostBack <> True Then

            Application("Mode") = 0

            GetAllClasses()
           
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by slno", "ClassName", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetAssignedClass(ByVal TeacherId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select * FROM TeacherClass where yrid=" & YrId & " and TeacherId=" & TeacherId, "class", "ClassId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetDataInRepeater2(ByVal classid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetStudentsOfclass(YrId, classid)

            ' cnt = IDSett.Tables(0).Rows.Count

            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            Repeater2.DataSource = PDSource
            Repeater2.DataBind()

        Catch ex As Exception

        End Try

    End Sub



    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Dim YrId As Integer
        Dim objBlogCodes As New clsCommon()
        YrId = objBlogCodes.GetActiveAcadmicYear
        Try
            For Each ctr As Control In Repeater2.Items

                UpdateToTable(CType(ctr.FindControl("LlbId"), Label).Text, Val(CType(ctr.FindControl("TxtRollNo"), TextBox).Text), YrId)

            Next
            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing
            Response.Redirect("AssignRollno.aspx")

        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try
    End Sub
    Public Sub UpdateToTable(ByVal StId As Integer, ByVal RollNo As Integer, ByVal YrID As Integer)

        Dim obj As New clsCommon()
        Dim StrInsert As String
        StrInsert = "update StudentDetails set RollNo=" & RollNo & " where StID=" & StId & " and Yrid= " & YrID
        obj.FireQuery(StrInsert)
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub Btnassign_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Btnassign.Click
        Dim YrId As Integer
        Dim i As Integer
        i = 1
        Try
            For Each ctr As Control In Repeater2.Items

                CType(ctr.FindControl("TxtRollNo"), TextBox).Text = i
                i = i + 1

            Next

        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetDataInRepeater2(Val(LstClass.SelectedValue))
        End If
    End Sub
End Class
