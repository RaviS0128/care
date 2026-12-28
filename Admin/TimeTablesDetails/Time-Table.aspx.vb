Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_Time_Tables_Details_Time_Table
    Inherits System.Web.UI.Page
    Private counter1 As Integer = 0
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon
            Dim Yrid As Integer
            Yrid = obj.GetActiveAcadmicYear
            If IsPostBack <> True Then
                Application("Mode") = 0
                If Not Request.QueryString("Update") = "" Then
                    obj.FireQuery("Update TimeTable set SubjectID='' ,TeacherID='' where tid=" & Request.QueryString("Update") & " And Yrid=" & Yrid)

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

            Dim obj As New clsCommon
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by Slno", "ClassName", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                Dim TotalPeriod, RecessPeriod, Yrid As Integer
                Dim obj As New clsCommon

                Yrid = obj.GetActiveAcadmicYear
                TotalPeriod = obj.GetTotalPeriodsInClass(LstClass.SelectedValue, Yrid)
                RecessPeriod = obj.GetRecessPeriodsInClass(LstClass.SelectedValue, Yrid)

                '  Dim StrQr As String
                '  StrQr = "SELECT  SubjectRelateClass.SubjectId, SubjectRelateClass.ClassId, Subjects.SubjectName, Subjects.SLNO FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where SubjectRelateClass.ClassId =" & LstClass.SelectedValue & " ORDER BY SubjectRelateClass.ClassId, Subjects.SLNO"
                GetDataInRepeater()

                obj.CreateTimeTableForClass_VarticalDays(LstClass.SelectedValue, LBLTimeTable, TotalPeriod, RecessPeriod, 6, Yrid)
                If LstClass.SelectedIndex > 0 Then
                    obj.CloseConnection()
                End If
                obj = Nothing
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub BTNCreateTimetable_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BTNCreateTimetable.Click
        Try

            Dim i, j, Aid, TotalPeriod, RecessPeriod, WD, Yrid As Integer
            Dim obj As New clsCommon()

            Dim StrInsert As String
            Yrid = obj.GetActiveAcadmicYear
            obj.FireQuery("Delete from TimeTable where ClassId=" & LstClass.SelectedValue & " and Yrid=" & Yrid)
            Yrid = obj.GetActiveAcadmicYear
            TotalPeriod = obj.GetTotalPeriodsInClass(LstClass.SelectedValue, Yrid)
            RecessPeriod = obj.GetRecessPeriodsInClass(LstClass.SelectedValue, Yrid)
            ' WD = obj.GetRecessPeriodsInClass(LstClass.SelectedValue, Yrid)
            For i = 1 To 6
                For j = 1 To TotalPeriod
                    Aid = obj.GetMaxID("TimeTable", "Tid")
                    Lblid.Text = Aid
                    StrInsert = "insert into TimeTable(Yrid,Tid, ClassId, Day, Peroid )" & _
                               " Values(" & Yrid & "," & Aid & "," & LstClass.SelectedValue & "," & i & "," & j & ")"
                    obj.FireQuery(StrInsert)
                Next
            Next
            obj.CreateTimeTableForClass_VarticalDays(LstClass.SelectedValue, LBLTimeTable, TotalPeriod, RecessPeriod, 6, Yrid)
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 100
            Dim NoOfCounter As Integer = 6
            Dim YrId = objBlogCodes.GetActiveAcadmicYear
            IDSett = objBlogCodes.GetStartingTimeTable(LstClass.SelectedValue, YrId)
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = NoOFRows
            Dim curPage As Integer
            If Not IsNothing(Request.QueryString("Page")) Then
                curPage = Convert.ToInt32(Request.QueryString("Page"))
                pageNo = curPage
            Else
                curPage = 1
                pageNo = 1
            End If
            PDSource.CurrentPageIndex = curPage - 1
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub




    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        GetDataInRepeater()
    End Sub
    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Try

            'Dim LstD As DropDownList = DirectCast(e.Item.FindControl("LstDay"), DropDownList)
            'Dim LstP As DropDownList = DirectCast(e.Item.FindControl("LstPeriods"), DropDownList)
            Dim LstT As DropDownList = DirectCast(e.Item.FindControl("LstTeacher"), DropDownList)

            Dim LstS As DropDownList = DirectCast(e.Item.FindControl("LstSubjects"), DropDownList)

            Dim StrQr As String
            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            StrQr = "SELECT  SubjectRelateClass.SubjectId, SubjectRelateClass.ClassId, Subjects.SubjectName, Subjects.SLNO FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where SubjectRelateClass.ClassId =" & LstClass.SelectedValue & "  and YrId =" & YrId & " ORDER BY SubjectRelateClass.ClassId, Subjects.SLNO"
            obj.GetDataInDropDown(LstS, StrQr, "SubjectName", "SubjectId")
            ' StrQr = "SELECT  * from CLASS_SUBJECT_TT where ClassId =" & LstClass.SelectedValue & " and YrId =" & YrId & " ORDER BY SLNO"
          '  obj.GetDataInDropDown(LstS, StrQr, "MainSubject", "SubjectId")
            obj.GetDataInDropDown(LstT, "Select * from Teachers where active=1 order by name", "Name", "SId")
            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)

            'If IsDBNull(rv.Row("Day")) = False Then
            '    LstD.SelectedValue = (rv.Row("Day")).ToString()
            'End If
            'If IsDBNull(rv.Row("Peroid")) = False Then
            '    LstP.SelectedValue = (rv.Row("Peroid")).ToString()
            'End If
            If IsDBNull(rv.Row("SubjectID")) = False Then
                LstS.SelectedValue = (rv.Row("SubjectID")).ToString()
            End If

            If IsDBNull(rv.Row("TeacherID")) = False Then
                LstT.SelectedValue = (rv.Row("TeacherID")).ToString()
            End If

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub BtnSaveRpt_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSaveRpt.Click
        Try

            Dim obj As New clsCommon()
            Dim StrInsert, tID, subid, TeacherID As String
            Dim Yrid As Integer
            Yrid = obj.GetActiveAcadmicYear

            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("LstSubjects"), DropDownList).SelectedIndex > 0 Then

                    tID = CType(ctr.FindControl("LBLID"), Label).Text
                    subid = CType(ctr.FindControl("LstSubjects"), DropDownList).SelectedValue
                    TeacherID = CType(ctr.FindControl("LstTeacher"), DropDownList).SelectedValue
                    If CType(ctr.FindControl("LstTeacher"), DropDownList).SelectedIndex > 0 Then
                        StrInsert = "update TimeTable set SubjectID=" & subid & ",TeacherID=" & TeacherID & " where tid =" & tID
                    Else
                        StrInsert = "update TimeTable set SubjectID=" & subid & " where tid =" & tID

                    End If
                    obj.FireQuery(StrInsert)
                End If

            Next
            obj.CreateTimeTableForClass_VarticalDays(LstClass.SelectedValue, LBLTimeTable, 8, 5, 6, Yrid)

            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class

