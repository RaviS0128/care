Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_Attandence_Attendence
    Inherits System.Web.UI.Page
    Shared R As Integer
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
        Dim obj As New clsCommon()
        If IsPostBack <> True Then
            GetAllClasses()
        End If
    End Sub
    Public Sub GetDataInRepeater()
        Try


            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim FlAG As Integer
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetAttandence(YrId, LstClass.SelectedValue, txtDate.Text)

            FlAG = 0
            If IDSett.Tables(0).Rows.Count <= 0 Then
                'IDSett.Clear()
                'IDSett = objBlogCodes.GetStudents(Application("AtiveYrID"), LstClass.SelectedValue)
                ' insert in attandence 
                objBlogCodes.GetStudentsAndInsertattandence(YrId, LstClass.SelectedValue, txtDate.Text)
                FlAG = 1
            End If
            If FlAG = 0 Then
                LblMsg.Text = "Old Entry"
            Else
                LblMsg.Text = "New Entry"
            End If

            IDSett.Clear()
            IDSett = objBlogCodes.GetAttandence(YrId, LstClass.SelectedValue, txtDate.Text)

            ' cnt = IDSett.Tables(0).Rows.Count
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try


    End Sub
    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        GetDataInRepeater()
    End Sub

   

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try

            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("RdoP"), RadioButton).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LblStId"), Label).Text, 1)

                ElseIf CType(ctr.FindControl("RdoA"), RadioButton).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LblStId"), Label).Text, 2)

                ElseIf CType(ctr.FindControl("RdoL"), RadioButton).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LblStId"), Label).Text, 3)

                ElseIf CType(ctr.FindControl("RdoNa"), RadioButton).Checked = True Then
                    SaveToTable(CType(ctr.FindControl("LblStId"), Label).Text, 4)

                End If
            Next

        Catch ex As Exception

        End Try
    End Sub
    Public Sub SaveToTable(ByVal StudentId As Integer, ByVal Att As Integer)
        Try

            Dim obj As New clsCommon()

            Dim StrInsert As String
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            StrInsert = "update Attendence set Attendence.Attandence=" & Att & _
                          " where YrId =" & YrId & "  and ClassID=" & LstClass.SelectedValue & "  and  StId=" & StudentId & "  and Date='" & txtDate.Text & "'"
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

            Dim tb As HtmlTable = e.Item.FindControl("tb")
            If Val(CType(e.Item.FindControl("LBlAtt"), Label).Text) = 1 Then
                CType(e.Item.FindControl("RdoP"), RadioButton).Checked = True


            ElseIf Val(CType(e.Item.FindControl("LBlAtt"), Label).Text) = 2 Then
                CType(e.Item.FindControl("RdoA"), RadioButton).Checked = True


            ElseIf Val(CType(e.Item.FindControl("LBlAtt"), Label).Text) = 3 Then
                CType(e.Item.FindControl("RdoL"), RadioButton).Checked = True


            ElseIf Val(CType(e.Item.FindControl("LBlAtt"), Label).Text) = 4 Then
                CType(e.Item.FindControl("RdoNa"), RadioButton).Checked = True


            End If


        Catch ex As Exception

        End Try

    End Sub
    Public Function SetBgColor(ByVal thedate As String) As String

        If thedate = 1 Then
            SetBgColor = "white"
        ElseIf thedate = 2 Then
            SetBgColor = "#FF9D9D"
        ElseIf thedate = 3 Then
            SetBgColor = "#BA75FF"
        ElseIf thedate = 4 Then
            SetBgColor = "#DBDBDB"
        End If
    End Function

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button2.Click
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim FlAG As Integer
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = objBlogCodes.GetAttandence(YrId, LstClass.SelectedValue, txtDate.Text)


            If IDSett.Tables(0).Rows.Count <= 0 Then
                LblMsg.Text = "No Entry Found"
            Else
                LblMsg.Text = "Old Entry"
            End If


            ' cnt = IDSett.Tables(0).Rows.Count
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub SaveButton0_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton0.Click
        Try

            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            objBlogCodes.FireQuery("Delete  from Attendence where Date='" & txtDate.Text & "' and ClassID=" & LstClass.SelectedValue & " and YrId=" & YrId)

            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub SaveButton1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton1.Click
        Try

            Dim objBlogCodes As New clsCommon()
            Dim YrId As Integer
            YrId = objBlogCodes.GetActiveAcadmicYear
            objBlogCodes.FireQuery("Delete  from Attendence where Date='" & txtDate.Text & "' and YrId=" & YrId)

            objBlogCodes.CloseConnection()
            objBlogCodes = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
