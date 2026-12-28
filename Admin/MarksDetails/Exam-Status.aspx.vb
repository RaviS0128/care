Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MarksDetails_Exam_Status
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                Dim YrId As Integer
                YrId = obj.GetActiveAcadmicYear
                obj.GetDataInDropDown(LstGroupNo, "SELECT DISTINCT GroupNo FROM Exam where YrId=" & YrId, "GroupNo", "GroupNo")

            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btngo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btngo.Click
        Try
            Dim obj As New clsCommon()
            If LstGroupNo.SelectedIndex > 0 Then
                If ChkActive.Checked = True Then
                    obj.FireQuery("Update exam set active=1 where groupNo=" & LstGroupNo.SelectedValue)
                    LblMsg.Text = "Activated for group no:" & LstGroupNo.SelectedValue
                Else
                    obj.FireQuery("Update exam set active=0 where groupNo=" & LstGroupNo.SelectedValue)
                    LblMsg.Text = "De-activated for group no:" & LstGroupNo.SelectedValue
                End If

            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class

