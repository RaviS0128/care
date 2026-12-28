Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_Assignment_Rpt
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                GetAllClasses()
                LstClass.SelectedIndex = 1
                GetAssignedSubjects(LstClass.SelectedValue)
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select * from ViewStudentMstClass Where ParentUser='" & User.Identity.Name & "' and YrId=" & YrId & "", "Class", "StClass")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                GetAssignedSubjects(LstClass.SelectedValue)
            Else
                LstSubject.Items.Clear()
            End If
            lblAssignDate.Text = ""
            lblSubDate.Text = ""

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedSubjects(ByVal ClassId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            'obj.GetDataInDropDown(LstSubject, "Select distinct SubjectName,SubjectId FROM TeacherClass where Yrid=" & YrId & "  and ClassId=" & ClassId, "SubjectName", "SubjectId")
            obj.GetDataInDropDown(LstSubject, "SELECT distinct Subjects.SubjectName as SubjectName ,Subject_Class_Teacher_Relation.SubjectId as SubjectId  FROM Subject_Class_Teacher_Relation INNER JOIN Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId where Yrid=" & YrId & "  and ClassId=" & ClassId, "SubjectName", "SubjectId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTitle()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            'obj.GetDataInDropDown(ddlAssignName, "Select * FROM AssignmentMST where yrid='" & YrId & "' and ClassId= '" & LstClass.SelectedValue & "' and SubID='" & LstSubject.SelectedValue & "' ", "AssignmentName", "AsId")
            obj.GetDataInDropDown(ddlAssignName, "Select distinct * FROM Assignment where yrid='" & YrId & "' and ClassId= '" & LstClass.SelectedValue & "' and SubjectID='" & LstSubject.SelectedValue & "'", "Title", "assignId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub LstSubject_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstSubject.SelectedIndexChanged
        Try

       
        GetTitle()
        lblAssignDate.Text = ""
            lblSubDate.Text = ""
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub ddlAssignName_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAssignName.SelectedIndexChanged
        GetDate()
        If LstClass.SelectedIndex > 0 And ddlAssignName.SelectedIndex > 0 Then
            GetDataInRepeater2(Val(LstClass.SelectedValue))
        Else
            Response.Redirect("AssignmentCollectionRpt.aspx")
        End If
    End Sub
    Public Sub GetDate()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from AssignmentMST Where AssignID = '" & ddlAssignName.SelectedValue & "' ")
            While Dreader.Read()
                If IsDBNull(Dreader("AsgDate")) = False Then
                    lblAssignDate.Text = GetFormatDate(Dreader("AsgDate"))
                End If
                If IsDBNull(Dreader("SubDate")) = False Then
                    lblSubDate.Text = GetFormatDate(Dreader("SubDate"))
                End If
            End While

        Catch ex As Exception

        End Try
    End Sub
    Public Function GetFormatDate(ByVal strdate As String) As System.String
        Try
            If IsNothing(strdate) = True Then
                Return ""
            Else
                Return Convert.ToDateTime(strdate).ToString("dd,MMM yyyy")
            End If
        Catch ex As Exception
            Return ex.Message.ToString()
        End Try
    End Function
    Public Sub GetDataInRepeater2(ByVal classid As Integer)
        Try

            Dim IDSett, GetRpt As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim obj As New clsClassDairy
            Dim YrId, cnt, StID As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            StID = obj.GetStID_ofStuForParent("StID", User.Identity.Name)
            GetRpt = obj.GetAssignmentRptForStu(YrId, classid, LstSubject.SelectedValue, ddlAssignName.SelectedValue, StID)
            Dim DView As DataView
            cnt = GetRpt.Tables(0).Rows.Count
            DView = New DataView(GetRpt.Tables(0))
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
    Protected Sub Repeater2_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater2.ItemDataBound
        Try

            Dim DS, GetRpt As New DataSet
            Dim obj As New clsClassDairy
            Dim YrId, cnt As Integer
            Dim Status As Integer = Nothing

            YrId = obj.GetActiveAcadmicYear
            GetRpt = obj.GetAssignmentRptForAdmin(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlAssignName.SelectedValue)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            cnt = GetRpt.Tables(0).Rows.Count
            If cnt >= 1 And ddlAssignName.SelectedIndex > 0 Then
                If rv.Row("Status").ToString = 0 Then
                    DirectCast(e.Item.FindControl("rdbNotSub"), RadioButton).Checked = True
                ElseIf rv.Row("Status").ToString = 1 Then
                    DirectCast(e.Item.FindControl("rdbSub"), RadioButton).Checked = True
                ElseIf rv.Row("Status").ToString = 2 Then
                    DirectCast(e.Item.FindControl("rdbLate"), RadioButton).Checked = True
                End If
                If rv.Row("Grade").ToString = "A" Then
                    DirectCast(e.Item.FindControl("ddlGrade"), DropDownList).SelectedValue = 1
                ElseIf rv.Row("Grade").ToString = "B" Then
                    DirectCast(e.Item.FindControl("ddlGrade"), DropDownList).SelectedValue = 2
                ElseIf rv.Row("Grade").ToString = "C" Then
                    DirectCast(e.Item.FindControl("ddlGrade"), DropDownList).SelectedValue = 3
                ElseIf rv.Row("Grade").ToString = "D" Then
                    DirectCast(e.Item.FindControl("ddlGrade"), DropDownList).SelectedValue = 4
                ElseIf rv.Row("Grade").ToString = "E" Then
                    DirectCast(e.Item.FindControl("ddlGrade"), DropDownList).SelectedValue = 5
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
