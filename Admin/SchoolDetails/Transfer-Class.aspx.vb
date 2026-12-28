Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_SchoolDetails_Transfer_Class
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Public Sub GetAllClassesAndAcadmicYear()
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by Slno", "ClassName", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        If IsPostBack <> True Then
            GetAllClassesAndAcadmicYear()
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetDataInRepeater(ByVal ClassId As Integer)
        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear
        Dim NoOFRows As Integer = 100
        IDSett = objBlogCodes.GetStudents(YrId, ClassId)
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
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        GetDataInRepeater(LstClass.Items(LstClass.SelectedIndex).Value)
    End Sub

    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Dim StrQr As String
        Dim LstCl As DropDownList = DirectCast(e.Item.FindControl("LstNewClass"), DropDownList)
        Dim obj As New clsCommon()
        Dim Yrid As Integer
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        Yrid = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstCl, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & Yrid & "  Order by Slno", "ClassName", "CLassID")
        LstCl.SelectedValue = rv.Row("stclass").ToString()

        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub BtnSaveRpt_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSaveRpt.Click
        Dim obj As New clsCommon()
        Dim StrInsert, StID, subid, ClassId As String
        Dim Yrid As Integer
        Yrid = obj.GetActiveAcadmicYear
        Try
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("LstNewClass"), DropDownList).SelectedIndex > 0 Then
                    StID = CType(ctr.FindControl("LBLSLNO"), Label).Text
                    ClassId = CType(ctr.FindControl("LstNewClass"), DropDownList).SelectedValue
                    StrInsert = "update StudentDetails set StClass =" & ClassId & " where StID =" & Val(StID) & " and Yrid=" & Yrid
                    obj.FireQuery(StrInsert)
                End If
            Next
            LblMsg.Text = "Done"
        Catch ex As Exception
            LblMsg.Text = ex.ToString + "<br>" + StrInsert
        End Try



        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub BtnUnActive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnUnActive.Click
        Dim obj As New clsCommon()
        Dim StrInsert, StID, subid, ClassId As String
        Dim Yrid As Integer
        Yrid = obj.GetActiveAcadmicYear
        Try
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("LstNewClass"), DropDownList).SelectedIndex > 0 Then
                    StID = CType(ctr.FindControl("LBLSLNO"), Label).Text
                    MakeStudentAndParent(StID, 0)
                End If
            Next
            ' LblMsg.Text = "Done"
        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try
        obj.CloseConnection()
        obj = Nothing
    End Sub



    Public Sub MakeStudentAndParent(ByVal ID As Integer, ByVal Action As Integer)
        Dim obj As New clsCommon()
        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim Logins, LoginP As String
        Dreader = obj.FatchDataFromTable("Select * from StudentDetails Where StID=" & ID)

        While Dreader.Read()
            If IsDBNull(Dreader("STLoginId")) = False Then
                Logins = Dreader("STLoginId")
            Else
                Logins = ""
            End If
            If IsDBNull(Dreader("ParentUser")) = False Then
                LoginP = Dreader("ParentUser")
            Else
                LoginP = ""
            End If
        End While
        Dreader.Close()
        If Action = 0 Then
            If Logins <> "" Then
                obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=1 where UserName='" & Logins & "'")
            End If
            If LoginP <> "" Then
                obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=1 where UserName='" & LoginP & "'")
            End If
            LblMsg.Text = "Locked " & Logins & " and " & LoginP
        Else
            If Logins <> "" Then
                obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=0 where UserName='" & Logins & "'")
            End If
            If LoginP <> "" Then
                obj.FireQuery("update Users_Roles_and_Passwords set IsLockedOut=0 where UserName='" & LoginP & "'")
            End If
            LblMsg.Text = "UnLocked " & Logins & " and " & LoginP
        End If
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub BtnActive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnActive.Click
        Dim obj As New clsCommon()
        Dim StID As String
        Dim Yrid As Integer
        Yrid = obj.GetActiveAcadmicYear
        Try
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("LstNewClass"), DropDownList).SelectedIndex > 0 Then
                    StID = CType(ctr.FindControl("LBLSLNO"), Label).Text
                    MakeStudentAndParent(StID, 1)
                End If
            Next
            LblMsg.Text = "Done"
        Catch ex As Exception
            LblMsg.Text = ex.ToString
        End Try
        obj.CloseConnection()
        obj = Nothing
    End Sub
End Class
