Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_StudentDetails_Assion_RoleNo_DOB_AddmissionNo
    Inherits System.Web.UI.Page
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
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by slno", "ClassName", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub



    Public Sub GetDataInRepeater2(ByVal classid As Integer)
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


    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetDataInRepeater2(Val(LstClass.SelectedValue))

        End If
    End Sub




    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Dim YrId As Integer
        Dim objBlogCodes As New clsCommon()
        YrId = objBlogCodes.GetActiveAcadmicYear
        Try
            For Each ctr As Control In Repeater2.Items
                If CType(ctr.FindControl("TxtDob"), TextBox).Text = "" Then
                    UpdateToTable1(CType(ctr.FindControl("LlbId"), Label).Text, Val(CType(ctr.FindControl("TxtRollNo"), TextBox).Text), CType(ctr.FindControl("TxtAddno"), TextBox).Text, YrId)
                Else
                    UpdateToTable(CType(ctr.FindControl("LlbId"), Label).Text, Val(CType(ctr.FindControl("TxtRollNo"), TextBox).Text), CType(ctr.FindControl("TxtDob"), TextBox).Text, CType(ctr.FindControl("TxtAddno"), TextBox).Text, YrId)
                End If

            Next
            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing
            Response.Redirect("Assion_RoleNo_DOB_AddmissionNo.aspx")

        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try
    End Sub
    Public Sub UpdateToTable(ByVal StId As Integer, ByVal RollNo As Integer, ByVal Dob As Date, ByVal addno As String, ByVal YrID As Integer)

        Dim obj As New clsCommon()
        Dim StrInsert As String

        StrInsert = "update StudentDetails set RollNo=" & RollNo & ",AdmissionNo='" & addno & "',StDOB='" & Dob & "' where StID=" & StId & " and Yrid= " & YrID
        obj.FireQuery(StrInsert)
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub UpdateToTable1(ByVal StId As Integer, ByVal RollNo As Integer, ByVal addno As String, ByVal YrID As Integer)

        Dim obj As New clsCommon()
        Dim StrInsert As String

        StrInsert = "update StudentDetails set RollNo=" & RollNo & ",AdmissionNo='" & addno & "' where StID=" & StId & " and Yrid= " & YrID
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
End Class
