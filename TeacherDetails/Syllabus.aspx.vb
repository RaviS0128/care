Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Imaging
Imports AjaxControlToolkit
Partial Class ParentDetails_Syllabus
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim TeacherId As Integer
            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                '
                TeacherId = obj.GetTeachersField("SId", User.Identity.Name)
                GetAssignedClass(TeacherId)

            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedClass(ByVal TeacherId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select CLassID ,(Class_Name +' '+ Section)as Class FROM class where yrid=" & YrId & "  order by slno", "Class", "CLassID")
            'obj.GetDataInDropDown(LstClass, "Select  DISTINCT class, ClassId FROM TeacherClass where yrid=" & YrId & " and TeacherId=" & TeacherId, "class", "ClassId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        Try

            If LstClass.SelectedIndex > 0 Then
                GetAssignedSubjects(LstClass.SelectedValue)
            Else
                LstSubject.Items.Clear()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAssignedSubjects(ByVal ClassId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstSubject, "SELECT Subjects.SubjectName as SubjectName ,SubjectRelateClass.SubjectId as SubjectId  FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where Yrid=" & YrId & " and ClassId=" & ClassId, "SubjectName", "SubjectId")
            'obj.GetDataInDropDown(LstSubject, "Select distinct SubjectName,SubjectId FROM TeacherClass where Yrid=" & YrId & "  and ClassId=" & ClassId, "SubjectName", "SubjectId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim IDSettChild As New DataSet
            Dim obj As New clsClassDairy
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            Dim YrId, I, J, STID, TP, TA, TL As Integer
            Dim CMon As String = ""
            Dim Att As String
            Dim IND As Integer = -1
            Dim strContentContainer As String = ""
            YrId = objBlogCodes.GetActiveAcadmicYear

            IDSett = obj.GetSyllabusForAdmin(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlTearm.SelectedValue)
            If IDSett.Tables(0).Rows.Count < 1 Then
                lblMsg.Visible = True
                btnOk.Visible = True
            Else
                lblMsg.Visible = False
                btnOk.Visible = False
            End If
            For I = 0 To IDSett.Tables(0).Rows.Count - 1
                'Label1.Text = Label1.Text + " P  " & I + 1 & " > "
                CMon = IDSett.Tables(0).Rows(I)("SubjectName")
                Label1.Text = CMon
                Dim newAccordion As New AccordionPane()
                newAccordion.HeaderContainer.Controls.Add(New LiteralControl(CMon))
                'IDSettChild = obj.GetSyllabusForAdminSub(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlTearm.SelectedValue, CMon)
                IDSettChild = obj.GetSyllabusForAdmin(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlTearm.SelectedValue)
               
                strContentContainer = "<table class='table' cellpadding='5' cellspacing='0' width='95%' border='1'>"

                strContentContainer += "<tr><td><a href='/DownLoadData/" & IDSett.Tables(0).Rows(I)("SyllabusTxt") & "' target='_blank'> view </a></td>"
                strContentContainer += "<td><a href='/Download.aspx?Doc=" & IDSett.Tables(0).Rows(I)("SyllabusTxt") & "' taget='_blank'> download </a></td></tr></table>"

                newAccordion.ContentContainer.Controls.Add(New LiteralControl(strContentContainer))
                Accordion1.Panes.Add(newAccordion)



            Next


            objBlogCodes.CloseConnection()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        GetDataInRepeater()
    End Sub
    Protected Sub btnOk_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Response.Redirect("Syllabus.aspx")
    End Sub

    Protected Sub LstSubject_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstSubject.SelectedIndexChanged
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        Try

            If LstSubject.SelectedIndex > 0 Then
                obj.GetDataInDropDown(ddlTearm, "Select term,tid FROM TermMst ", "term", "tid")
            Else
                ddlTearm.Items.Clear()
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
