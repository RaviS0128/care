Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_TransportDetails_Student_Transport_Mark
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If IsPostBack <> True Then

            GetAllClasses()

        End If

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



    Public Sub GetDataInRepeater2(ByVal classid As Integer)
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetStudentsOfclass(YrId, classid)

            '  cnt = IDSett.Tables(0).Rows.Count
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            RPTCLass.DataSource = PDSource
            RPTCLass.DataBind()

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                ChkSelectAllclass.Checked = True
                GetDataInRepeater2(Val(LstClass.SelectedValue))
            End If

        Catch ex As Exception

        End Try
    End Sub




    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Try

            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            '  Try
            For Each ctr As Control In RPTCLass.Items
                If CType(ctr.FindControl("Chkclass"), CheckBox).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text, 1, YrId) 'school
                Else
                    SaveToTable(CType(ctr.FindControl("LlbId"), Label).Text, 0, YrId) ' self
                End If
            Next

            'Catch ex As Exception

            'End Try
            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing
            'GetDataInRepeater2(Val(LstClass.SelectedValue))

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal StId As Integer, ByVal TranType As Integer, ByVal YrID As Integer)
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String
            StrInsert = "update StudentDetails Set Transport=" & TranType & " where StID=" & StId & " and  Yrid=" & YrID
            obj.FireQuery(StrInsert)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
