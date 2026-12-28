Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_SchoolDetails_Transfer_Acadmic_Session
    Inherits System.Web.UI.Page
    Private counter1 As Integer = 0
    Public pageNo As Integer


    Public Sub GetAllClassesAndAcadmicYear()
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by Slno", "ClassName", "CLassID")
        obj.GetDataInDropDown(DDLCurrentActiveYear, "Select * from AcadmicYear  where IsCur=1  Order by YrID", "Academic_Year", "YrID")
        obj.GetDataInDropDown(DDLNewAcad, "Select * from AcadmicYear  where IsCur=0 and YearPacked=0 Order by YrID", "Academic_Year", "YrID")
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
        obj.GetDataInDropDown(LstCl, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & DDLNewAcad.SelectedValue & "  Order by Slno", "ClassName", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub BtnSaveRpt_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSaveRpt.Click
        Dim obj As New clsCommon()
        Dim StrInsert, StID, subid, ClassId As String
        Try
            For Each ctr As Control In Repeater1.Items
                If CType(ctr.FindControl("LstNewClass"), DropDownList).SelectedIndex > 0 Then
                    StID = CType(ctr.FindControl("LBLSLNO"), Label).Text
                    obj.FireQuery("delete From StudentDetails where stid=" & StID & " and YrId=" & DDLNewAcad.SelectedValue)
                    ClassId = CType(ctr.FindControl("LstNewClass"), DropDownList).SelectedValue
                    StrInsert = "Insert into StudentDetails (SRId, STLoginId, YrId, StID, StClass, AdmissionNo, StName, StDOB, StDOAd, StAddrres, StContact, FatherName, FatherDesignation, FatherPhone,"
                    StrInsert += "FatherDob, MotherName, MotherDesignation, MotherPhone, Motherdob, ContactPerson, ContactMob, ContactEmail, Photo, BloodGroup, Relegion, "
                    StrInsert += "Nationality, MedicalHistory, Gender, RollNo, House, StPassword, ParentUser, ParentPassword, FatherRAddress, FatherOfficeAddress, FatherEmail1,"
                    StrInsert += "FatherEmail2, FatherMob2, FatherProfession, MotherRAddress, MotherOfficeAddress, MotherEmail1, MotherEmail2, MotherMob2, motherProfession, "
                    StrInsert += " Transport, Sibling, DateOfanniversary, Active, Student_Email, ParentStaus,IsDnd) select "
                    StrInsert += " SRId, STLoginId, " & DDLNewAcad.SelectedValue & ", StID, " & ClassId & ", AdmissionNo, StName, StDOB, StDOAd, StAddrres, StContact, FatherName, FatherDesignation, FatherPhone,"
                    StrInsert += "FatherDob, MotherName, MotherDesignation, MotherPhone, Motherdob, ContactPerson, ContactMob, ContactEmail, Photo, BloodGroup, Relegion, "
                    StrInsert += "Nationality, MedicalHistory, Gender, RollNo, House, StPassword, ParentUser, ParentPassword, FatherRAddress, FatherOfficeAddress, FatherEmail1,"
                    StrInsert += "FatherEmail2, FatherMob2, FatherProfession, MotherRAddress, MotherOfficeAddress, MotherEmail1, MotherEmail2, MotherMob2, motherProfession, "
                    StrInsert += " Transport, Sibling, DateOfanniversary, Active, Student_Email, ParentStaus,IsDnd from StudentDetails where stid=" & StID & " and Yrid=" & DDLCurrentActiveYear.SelectedValue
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
End Class
