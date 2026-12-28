Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_Attandence_New_Student_Attendance
    Inherits System.Web.UI.Page
    Shared R As Integer
    Public Shared LineNO As Integer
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                GetAllClasses()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim FlAG As Integer
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetAttandence_dates(YrId, LstClass.SelectedValue, "", "")
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 400
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try


    End Sub


    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try


            If LstClass.SelectedIndex > 0 Then
                Dim obj As New clsCommon()
                Dim YrId As Integer
                YrId = obj.GetActiveAcadmicYear
                obj.GetDataInDropDown(LstStudent, "Select (StName +' - ' + FatherName)as student,stid from StudentDetails  where YrId=" & YrId & "and stCLass =" & LstClass.SelectedValue & " Order by stName", "student", "stid")
                obj.CloseConnection()
                obj = Nothing
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnok_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnok.Click
        GetDataInRepeater()
        LineNO = 1
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.FireQuery("Delete from Attendence where stid=" & LstStudent.SelectedValue)
            SaveAttandence()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveAttandence()
        Try

            Dim attype As Integer
            Dim AtDate As Date
            For Each ctr As Control In Repeater1.Items
                AtDate = CType(ctr.FindControl("LBLDate"), Label).Text
                If CType(ctr.FindControl("RdoP"), RadioButton).Checked = True Then
                    attype = 1

                ElseIf CType(ctr.FindControl("RdoA"), RadioButton).Checked = True Then
                    attype = 2

                ElseIf CType(ctr.FindControl("RdoL"), RadioButton).Checked = True Then
                    attype = 3

                ElseIf CType(ctr.FindControl("RdoNa"), RadioButton).Checked = True Then
                    attype = 4
                End If
                SaveToTable(attype, AtDate)

            Next

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal AtType As Integer, ByVal AtDate As Date)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            StrInsert = "insert into Attendence(YrId, ClassID, StId, Date, Attandence) " & _
               " Values(" & YrId & "," & LstClass.SelectedValue & "," & LstStudent.SelectedValue & ",'" & AtDate & "'," & AtType & ")"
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
    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            Dim at As Integer
            Dim Dt As Label = DirectCast(e.Item.FindControl("LBLDate"), Label)
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            Dt.Text = CDate(rv.Row("Date")).ToString("dd-MMM-yyyy")
            LineNO = LineNO + 1

            at = obj.GetAttandenceOfStudentInADate(LstStudent.SelectedValue, YrId, CDate(rv.Row("Date")).ToString("dd-MMM-yyyy"))
            If at = 1 Then
                Dim rd As RadioButton = DirectCast(e.Item.FindControl("RdoP"), RadioButton)
                rd.Checked = True
            ElseIf at = 2 Then
                Dim rd As RadioButton = DirectCast(e.Item.FindControl("RdoA"), RadioButton)
                rd.Checked = True
            ElseIf at = 3 Then
                Dim rd As RadioButton = DirectCast(e.Item.FindControl("RdoL"), RadioButton)
                rd.Checked = True
            Else
                Dim rd As RadioButton = DirectCast(e.Item.FindControl("RdoNa"), RadioButton)
                rd.Checked = True

            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
