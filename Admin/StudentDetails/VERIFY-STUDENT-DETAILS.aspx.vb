Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls
Imports System.Net.Mail
Imports System.IO
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System
Imports System.Web
Imports System.Configuration
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls.WebParts
Partial Class Admin_StudentDetails_VERIFY_STUDENT_DETAILS
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Private counter1 As Integer = 0
    Public Shared Pg As Integer
    Public Shared cnt As Integer

    Const Lx As Integer = 144  ' max width for thumbnails
    Const Ly As Integer = 167  ' max height for thumbnails
    Const Lx1 As Integer = 55  ' max width for thumbnails
    Const Ly1 As Integer = 64  ' max height for thumbnails
    'Const upload_dir = "/Uploaded/" ' directory to upload file
    'Const upload_original = "sample"    ' filename to save original as (suffix added by script)
    'Const upload_thumb = "thumb"    ' filename to save thumbnail as (suffix added by script)
    Public Const upload_max_size As Integer = 5000   ' max size of the upload (KB) note: this doesn't override any server upload limits
    Dim fileExt As String
    Dim fileName As String    ' used to store the file extension (saves finding it mulitple times)
    Dim newWidth, newHeight As Integer ' new width/height for the thumbnail
    Dim l2 As Integer ' temp variable used when calculating new size
    Dim fileFld As HttpPostedFile   ' used to grab the file upload from the form
    Dim originalimg As System.Drawing.Image ' used to hold the original image
    'Dim msg ' display results
    Public upload_ok As Boolean    ' did the upload work ?



    Public Sub GetDataInRepeater(ByVal ClassId As Integer)
        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear

        Dim NoOFRows As Integer = 50
        Dim NoOfCounter As Integer = 6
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
        TotalRec.Text = " <i>Total Records: " & IDSett.Tables(0).Rows.Count & "</i>"
        lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
        objBlogCodes.CloseConnection()
        Repeater1.DataSource = PDSource
        Repeater1.DataBind()

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim obj As New clsCommon()
        If IsPostBack <> True Then
            Application("Mode") = 0
            GetAllClasses()
            If Request.QueryString("Edite") = "" Then
                GetDataInRepeater(0)
            End If
            If Not Request.QueryString("Edite") = "" Then ' edit mode
                Application("Mode") = 1
                If Not Request.QueryString("Img") = "" Then
                    ' obj.FireQuery("Delete from PhotoMst where PHoto='" & Request.QueryString("Img") & "'")
                    If UCase(Request.QueryString("IMG")) <> UCase("NoImage.jpg") Then
                        obj.FireQuery("update StudentDetails set Photo='NoImage.jpg' where StID=" & Request.QueryString("Edite"))
                        DelteImageinSRV(Request.QueryString("IMG"))
                    End If
                End If
                ' GetTitleDetails(Request.QueryString("Delete"))
                GetDataInRepeater(0)
                If LstClass.SelectedIndex > 0 Then
                    GetDataInRepeater(LstClass.SelectedValue)
                End If
            End If
            If Not Request.QueryString("Delete") = "" Then
                If obj.Validate_DeleteStudent(Request.QueryString("Delete")) = True Then
                    obj.FireQuery("Delete from StudentDetails where StID=" & Request.QueryString("Delete"))
                Else
                    ' LblMsg.Text = "Student Has an entry of attendence cannot delete"
                End If
                GetDataInRepeater(0)
            End If

        End If

        obj.CloseConnection()
        obj = Nothing
    End Sub





    Public Sub DelteImageinSRV(ByVal FileName As String)
        Try
            'Lblmsg.Text = MapPath("..\..") & "\ImageGalary\Thumb\" & FileName
            Dim TheFile As FileInfo = New FileInfo(MapPath("..\..\..") & "\StdImages\" & FileName)
            If TheFile.Exists Then
                File.Delete(MapPath("..\..\..") & "\StdImages\" & FileName)
            Else

                Throw New FileNotFoundException()
            End If

        Catch ex As FileNotFoundException

            ' LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("..\..\..") & "\StdImages\" & FileName
        Catch ex As Exception

            'LblMsg.Text += " Image deletion Error:" & ex.Message & ":" & MapPath("..\..\..") & "\StdImages\" & FileName
        End Try

    End Sub
    Public Sub GetAllClasses()
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear

        obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by slno", "ClassName", "CLassID")
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetDataInRepeater(LstClass.SelectedValue)
        End If
    End Sub
    Public Function GetFirstName(ByVal Name As String) As String
        Dim TempStr As String = ""
        For i As Integer = 0 To Name.Length - 1
            If Name(i) = " " Then
                GoTo over
            Else
                TempStr += Name(i)
            End If
        Next
over:
        Return TempStr
    End Function


    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound

        Dim img1 As Label = DirectCast(e.Item.FindControl("img1"), Label)
        Dim img2 As Label = DirectCast(e.Item.FindControl("img2"), Label)
        Dim rdomale As RadioButton = DirectCast(e.Item.FindControl("RadioButton1"), RadioButton)
        Dim rdofemale As RadioButton = DirectCast(e.Item.FindControl("RadioButton2"), RadioButton)
        Dim rdotrans1 As RadioButton = DirectCast(e.Item.FindControl("rdotrans1"), RadioButton)
        Dim rdotrans2 As RadioButton = DirectCast(e.Item.FindControl("rdotrans2"), RadioButton)
        Dim rdoSibling1 As RadioButton = DirectCast(e.Item.FindControl("rdoSibling1"), RadioButton)
        Dim rdoSibling2 As RadioButton = DirectCast(e.Item.FindControl("rdoSibling2"), RadioButton)
        Dim rdoPStat1 As RadioButton = DirectCast(e.Item.FindControl("RdoPstatus1"), RadioButton)
        Dim rdoPStat2 As RadioButton = DirectCast(e.Item.FindControl("RdoPstatus2"), RadioButton)
        Dim rdoPStat3 As RadioButton = DirectCast(e.Item.FindControl("RdoPstatus3"), RadioButton)
        Dim rdoPStat4 As RadioButton = DirectCast(e.Item.FindControl("RdoPstatus4"), RadioButton)

        Dim dob As TextBox = DirectCast(e.Item.FindControl("txtdob"), TextBox)
        Dim doa As TextBox = DirectCast(e.Item.FindControl("txtdoad"), TextBox)
        Dim Fdob As TextBox = DirectCast(e.Item.FindControl("txtfatherdob"), TextBox)
        Dim Mdob As TextBox = DirectCast(e.Item.FindControl("txtmdob"), TextBox)
        Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
        img1.Text = "<img src='/StdImages/" & rv.Row("photo").ToString & "' />"
        img2.Text = "<img src='/StdImages/Thumbs/" & rv.Row("photo").ToString & "' />"
        If IsDBNull(rv.Row("StDOB")) = False Then
            dob.Text = CDate(rv.Row("StDOB")).ToString("dd-MMM-yyyy")
        End If
        If IsDBNull(rv.Row("StDOAd")) = False Then
            doa.Text = CDate(rv.Row("StDOAd")).ToString("dd-MMM-yyyy")
        End If
        If IsDBNull(rv.Row("FatherDob")) = False Then
            Fdob.Text = CDate(rv.Row("FatherDob")).ToString("dd-MMM-yyyy")
        End If
        If IsDBNull(rv.Row("Motherdob")) = False Then
            Mdob.Text = CDate(rv.Row("Motherdob")).ToString("dd-MMM-yyyy")
        End If
        If IsDBNull(rv.Row("Gender")) = False Then
            If rv.Row("Gender") = 1 Then 'Boy
                rdomale.Checked = True
            Else ' Girl
                rdofemale.Checked = True
            End If
        End If
        If IsDBNull(rv.Row("Transport")) = False Then
            If rv.Row("Transport") = 1 Then
                rdotrans2.Checked = True
            Else
                rdotrans1.Checked = True
            End If
        End If
        If IsDBNull(rv.Row("Sibling")) = False Then
            If rv.Row("Sibling") = 1 Then
                rdoSibling1.Checked = True
            Else
                rdoSibling2.Checked = True
            End If
        End If

        If IsDBNull(rv.Row("ParentStaus")) = False Then
            If rv.Row("ParentStaus") = 1 Then
                rdoPStat1.Checked = True
            ElseIf rv.Row("ParentStaus") = 2 Then
                rdoPStat2.Checked = True
            ElseIf rv.Row("ParentStaus") = 3 Then
                rdoPStat3.Checked = True
            ElseIf rv.Row("ParentStaus") = 4 Then
                rdoPStat4.Checked = True
            End If
        End If


    End Sub
    Protected Sub Repeater1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles Repeater1.ItemCommand
        Dim obj As New clsCommon()
        Dim lblSPId As Label = DirectCast(e.Item.FindControl("LblID"), Label)
        Dim msg As Label = DirectCast(e.Item.FindControl("LBLMessage"), Label)
        Dim gender, Sib, Tran, Pstatus As Integer

        Dim str As String
        Select Case e.CommandName
            Case Is = "ChangePassword"
                If DirectCast(e.Item.FindControl("RadioButton1"), RadioButton).Checked = True Then
                    gender = 1
                Else
                    gender = 2
                End If
                If DirectCast(e.Item.FindControl("rdoSibling1"), RadioButton).Checked = True Then
                    Sib = 1
                Else
                    Sib = 2
                End If


                If DirectCast(e.Item.FindControl("rdotrans1"), RadioButton).Checked = True Then
                    Tran = 0
                Else
                    Tran = 1
                End If
                '
                If DirectCast(e.Item.FindControl("RdoPstatus1"), RadioButton).Checked = True Then
                    Pstatus = 1
                ElseIf DirectCast(e.Item.FindControl("RdoPstatus2"), RadioButton).Checked = True Then
                    Pstatus = 2
                ElseIf DirectCast(e.Item.FindControl("RdoPstatus3"), RadioButton).Checked = True Then
                    Pstatus = 3
                ElseIf DirectCast(e.Item.FindControl("RdoPstatus4"), RadioButton).Checked = True Then
                    Pstatus = 4
                End If

                str = "update StudentDetails  set StName='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtName"), TextBox).Text) & _
                  "',StAddrres='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TextAddress"), TextBox).Text) & "',StDOB='" & _
                  DirectCast(e.Item.FindControl("txtdob"), TextBox).Text & "',StDOAd='" & _
                  DirectCast(e.Item.FindControl("txtdoad"), TextBox).Text & _
                  "',Relegion='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtrelegion"), TextBox).Text) & "',FatherName='" & _
                  obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtFname"), TextBox).Text) & "',FatherPhone='" & _
                  obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtFathermob"), TextBox).Text) & "',FatherEmail1='" & _
                  obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtfatheremail"), TextBox).Text) & _
                  "',FatherDob='" & DirectCast(e.Item.FindControl("txtfatherdob"), TextBox).Text & _
                  "',MotherName='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtmName"), TextBox).Text) & _
                  "',MotherPhone='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtmmob"), TextBox).Text) & "',MotherEmail1='" & _
                  DirectCast(e.Item.FindControl("txtmemail"), TextBox).Text & "',Motherdob='" & _
                 DirectCast(e.Item.FindControl("txtmdob"), TextBox).Text & "',AdmissionNo='" & _
                 obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtadmission"), TextBox).Text) & "',ContactMob='" & _
                  obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtComNo"), TextBox).Text) & "' , Gender=" & gender & _
                  ", Student_Email='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("Txt_S_Email"), TextBox).Text) & _
                  "',Transport=" & Tran & ",Sibling=" & Sib & ",  FatherRAddress='" & _
                  obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtfatherRAd"), TextBox).Text) & _
                  "', FatherOfficeAddress='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtfatherOAd"), TextBox).Text) & _
                  "', FatherProfession='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("FatherProfession"), TextBox).Text) & _
                "',MotherRAddress='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtmRAD"), TextBox).Text) & _
                  "',MotherOfficeAddress='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtmOAD"), TextBox).Text) & _
                  "', motherProfession='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtmprof"), TextBox).Text) & _
                  "',  ContactPerson='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtConPerson"), TextBox).Text) & _
                  "',  StContact='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtStConPhone"), TextBox).Text) & _
                  "',  FatherDesignation='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtFatherdesig"), TextBox).Text) & _
                  "',  FatherEmail2='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtFatherEmail2"), TextBox).Text) & _
                  "',  FatherMob2='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("txtFatherMob2"), TextBox).Text) & _
                  "',  MotherDesignation='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtMotherDesig"), TextBox).Text) & _
                  "',  MotherEmail2='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtMotherEmail2"), TextBox).Text) & _
                  "',  MotherMob2='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtMotherMob2"), TextBox).Text) & _
                  "',  ContactEmail='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtConEmail"), TextBox).Text) & _
                  "',  BloodGroup='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtBloodGr"), TextBox).Text) & _
                  "',  Nationality='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("Txtnationlity"), TextBox).Text) & _
                  "',  DateOfanniversary='" & obj.ClearUpperQMark(DirectCast(e.Item.FindControl("TxtDateOFAni"), TextBox).Text) & _
                  "', ParentStaus=" & Pstatus & ""
                str = str + " where stid=" & Val(DirectCast(e.Item.FindControl("lblid"), Label).Text)
                obj.FireQuery(str)
                obj.CloseConnection()
                obj = Nothing
                msg.Text = " <br/>Saved  "

        End Select
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim STId As Integer
        Dim obj As New clsCommon()
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkImg"), CheckBox).Checked = True Then
                STId = CType(ctr.FindControl("LBLId"), Label).Text
                obj.FireQuery("update StudentDetails set photo='NoImage.jpg' where stid=" & STId)
            End If
        Next
        obj.CloseConnection()
        obj = Nothing
    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim STId As Integer
        Dim obj As New clsCommon()
        For Each ctr As Control In Repeater1.Items
            If CType(ctr.FindControl("chkImg"), CheckBox).Checked = True Then

                STId = CType(ctr.FindControl("LBLId"), Label).Text
                obj.FireQuery("update StudentDetails set photo='" & STId & ".jpg' where stid=" & STId)


            End If
        Next
        obj.CloseConnection()
        obj = Nothing
    End Sub
End Class
