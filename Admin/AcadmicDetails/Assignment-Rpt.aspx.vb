Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class ParentDetails_Assignment_Rpt
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                GetAllSender()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllSender()
        Try

            Dim obj As New clsCommon()
            Dim Yrid As Integer
            Yrid = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstTeacher, "Select SId,(FirstName +' '+ LastName)as PName FROM Teachers order by FirstName", "PName", "SId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub LstTeacher_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstTeacher.SelectedIndexChanged
        If LstTeacher.SelectedIndex > 0 Then
            GetAssignedTeacherClass(LstTeacher.SelectedValue)
        Else
            LstClass.Items.Clear()
        End If
    End Sub
    Public Sub GetAssignedTeacherClass(ByVal SId As Integer)
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstClass, "SELECT Subject_Class_Teacher_Relation.CLassID,(Class_Name +' '+ Section) as Class  FROM Subject_Class_Teacher_Relation INNER JOIN Class ON Subject_Class_Teacher_Relation.CLassID = Class.CLassID and Subject_Class_Teacher_Relation.Yrid = Class.YrId where TeacherId=" & SId & "order by slno", "Class", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                GetAssignedTeacherClassSbuject(LstTeacher.SelectedValue, LstClass.SelectedValue)
            Else
                LstSubject.Items.Clear()
            End If
            lblAssignDate.Text = ""
            'lblSubDate.Text = ""

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedTeacherClassSbuject(ByVal SId As Integer, ByVal ClassId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName as SubjectName ,Subject_Class_Teacher_Relation.SubjectId as SubjectId  FROM Subject_Class_Teacher_Relation INNER JOIN Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId where ClassId=" & ClassId & "and TeacherId = " & SId & "", "SubjectName", "SubjectId")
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
            obj.GetDataInDropDown(ddlAssignName, "Select * FROM Assignment where yrid='" & YrId & "' and ClassId= '" & LstClass.SelectedValue & "' and SubjectID='" & LstSubject.SelectedValue & "' and assignmentby='" & LstTeacher.SelectedValue & "' ", "Title", "assignId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub LstSubject_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstSubject.SelectedIndexChanged
        Try

       
        GetTitle()
        lblAssignDate.Text = ""
            'lblSubDate.Text = ""
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub ddlAssignName_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAssignName.SelectedIndexChanged
        GetDate()
        If LstClass.SelectedIndex > 0 And ddlAssignName.SelectedIndex > 0 Then
            GetDataInRepeater2()

        Else
            Response.Redirect("Assignment-Rpt.aspx")
        End If
    End Sub
    Public Sub GetDate()
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()
            Dreader = obj.FatchDataFromTable("Select * from Assignment Where assignId = '" & ddlAssignName.SelectedValue & "' ")
            While Dreader.Read()
                If IsDBNull(Dreader("Date")) = False Then
                    lblAssignDate.Text = GetFormatDate(Dreader("Date"))
                End If
                If IsDBNull(Dreader("SubDate")) = False Then
                    'lblSubDate.Text = GetFormatDate(Dreader("SubDate"))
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
    Public Sub GetDataInRepeater2()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim obj As New clsClassDairy
            Dim FlAG As Integer
            Dim YrId, cnt As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = obj.GetAssignmentRptForAdmin(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlAssignName.SelectedValue)

            FlAG = 0
            If IDSett.Tables(0).Rows.Count <= 0 Then
                'IDSett.Clear()
                'IDSett = objBlogCodes.GetStudents(Application("AtiveYrID"), LstClass.SelectedValue)
                ' insert in attandence 
                IDSett = obj.GetStID_ofStuForParentNew(YrId, LstClass.SelectedValue)
                FlAG = 1
            End If
            If FlAG = 0 Then
                LblMsg.Text = "Old Entry"
            Else
                LblMsg.Text = "New Entry"
            End If

            'IDSett.Clear()
            'IDSett = obj.GetAssignmentRptForAdmin(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlAssignName.SelectedValue)
            'IDSett = obj.GetStID_ofStuForParentNew(YrId, LstClass.SelectedValue)
            '    Dim IDSett, GetRpt As New DataSet
            '    Dim objBlogCodes As New clsCommon()
            '    Dim obj As New clsClassDairy
            '    Dim YrId, cnt, StID As Integer
            '    YrId = objBlogCodes.GetActiveAcadmicYear
            '    'GetRpt = obj.GetStID_ofStuForParent(YrId, classid)
            '    GetRpt = obj.GetStID_ofStuForParentNew(YrId, classid)
            'GetRpt = obj.GetAssignmentRptForStu(YrId, classid, LstSubject.SelectedValue, ddlAssignName.SelectedValue, StID)
            Dim DView As DataView
            cnt = IDSett.Tables(0).Rows.Count
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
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
                If rv.Row("status").ToString = 0 Then
                    DirectCast(e.Item.FindControl("rdbNotSub"), RadioButton).Checked = True
                ElseIf rv.Row("status").ToString = 1 Then
                    DirectCast(e.Item.FindControl("rdbSub"), RadioButton).Checked = True
                ElseIf rv.Row("status").ToString = 2 Then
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

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try
            Dim stt As Integer
            Dim Gtt As String

            For Each ctr As Control In Repeater2.Items
                If CType(ctr.FindControl("rdbNotSub"), RadioButton).Checked = True Then
                    stt = 0
                ElseIf CType(ctr.FindControl("rdbSub"), RadioButton).Checked = True Then
                    stt = 1
                ElseIf CType(ctr.FindControl("rdbLate"), RadioButton).Checked = True Then
                    stt = 2
                End If
                If CType(ctr.FindControl("ddlGrade"), DropDownList).SelectedValue = 1 Then
                    Gtt = "A"
                ElseIf CType(ctr.FindControl("ddlGrade"), DropDownList).SelectedValue = 2 Then
                    Gtt = "B"
                ElseIf CType(ctr.FindControl("ddlGrade"), DropDownList).SelectedValue = 3 Then
                    Gtt = "C"
                ElseIf CType(ctr.FindControl("ddlGrade"), DropDownList).SelectedValue = 4 Then
                    Gtt = "D"
                ElseIf CType(ctr.FindControl("ddlGrade"), DropDownList).SelectedValue = 5 Then
                    Gtt = "E"
                End If
                SaveToTable(CType(ctr.FindControl("LblStId"), Label).Text, stt, Gtt)
            Next

        Catch ex As Exception

        End Try
        ClearAll()
        Lblid.Text = "Assigment Report Saved Successfully "
    End Sub
    Public Sub SaveToTable(ByVal StudentId As Integer, ByVal Stt As Integer, ByVal Gtt As String)
        Try
            Dim obj As New clsCommon()

            Dim StrInsert As String
            Dim YrId, Aid As Integer
            If LblMsg.Text = "New Entry" Then
                YrId = obj.GetActiveAcadmicYear
                Aid = obj.GetMaxID("AssignmentMST", "AsID")
                Lblid.Text = Aid
                StrInsert = "insert into AssignmentMST(YrId,AsID,StID,SubID,AsgDate,SubDate,status,Grade,ClassID,TeacherID,AssignID )" & _
               " Values(" & YrId & "," & Aid & "," & StudentId & "," & LstSubject.SelectedValue & ",'" & lblAssignDate.Text & "','" & obj.ClearUpperQMark(txtSubDate.Text) & "','" & Stt & "','" & Gtt & "'," & LstClass.SelectedValue & ",'" & LstTeacher.SelectedValue & "'," & ddlAssignName.SelectedValue & ")"
            Else
                StrInsert = "update AssignmentMST set status=" & Stt & ",Grade='" & Gtt & "',SubDate='" & txtSubDate.Text & "'"
                StrInsert = StrInsert + " Where StID=" & StudentId & " "
            End If
            Try
                obj.FireQuery(StrInsert)
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
       
    End Sub
    Public Sub ClearAll()
        Try

            Repeater2.DataSource = Nothing
            Repeater2.DataBind()
            LblMsg.Text = " "
            txtSubDate.Text = ""

        Catch ex As Exception

        End Try
    End Sub
End Class
