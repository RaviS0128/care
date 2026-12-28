
Partial Class Admin_StudentDetails_Photo_Verify
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                Dim obj As New clsCommon()
                Dim YrId As Integer
                YrId = obj.GetActiveAcadmicYear
                obj.GetDataInDropDown_label(LstClass, "SELECT CLassID, Class_Name +'-'+ Section as Class FROM Class where  (Yrid = " & YrId & ") order by ClassId", "CLass", "ClassId", "Select")
                If LstClass.Items.Count > 1 Then
                    LstClass.SelectedIndex = 1
                    obj.CreateStudentlist_ToVarify(LBLStudents, YrId, LstClass.SelectedValue)
                    LBLClass.Text = LstClass.SelectedItem.ToString
                End If
                obj.CloseConnection()
                obj = Nothing

            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            If LstClass.SelectedIndex > 0 Then
                obj.CreateStudentlist_ToVarify(LBLStudents, YrId, LstClass.SelectedValue)
                LBLClass.Text = LstClass.SelectedItem.ToString
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
