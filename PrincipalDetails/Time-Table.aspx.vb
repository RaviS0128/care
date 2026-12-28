Imports System.Data
Imports System.Data.SqlClient
Partial Class PrincipalDetails_Time_Table
    Inherits System.Web.UI.Page
    Public Shared TotalPeriod As Integer
    Public Shared RecessPeriod As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                Application("Mode") = 0
                If Not Request.QueryString("Delete") = "" Then
                    obj.FireQuery("Delete from TimeTable where tid=" & Request.QueryString("Delete"))
                End If
                GetAllClasses()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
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
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                Dim obj As New clsCommon()
                Dim StrQr As String
                Dim YrId As Integer
                YrId = obj.GetActiveAcadmicYear
                TotalPeriod = obj.GetTotalPeriods
                RecessPeriod = obj.GetRecessPeriods
                StrQr = "SELECT  * from CLASS_SUBJECT_TT  where ClassId =" & LstClass.SelectedValue & " ORDER BY  SLNO"
                obj.CreateTimeTableForClass_VarticalDays(LstClass.SelectedValue, LBLTimeTable, TotalPeriod, RecessPeriod, 6, YrId)
                obj.CloseConnection()
                obj = Nothing
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
