Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports AjaxControlToolkit
Partial Class TeacherDetails_Syllabus
    Inherits System.Web.UI.Page
    
    Public Sub GetTitleDetails()
        Try

            Dim IDSett As New DataSet
            Dim IDSettChild As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            Dim YrId, I, J, Classid As Integer
            Dim CMon As String = ""
            Dim strContentContainer As String = ""
            YrId = objBlogCodes.GetActiveAcadmicYear
            Classid = LstClass.SelectedValue
            IDSett = objBlogCodes.GetSyllabus_of_Class(YrId, Classid)

            'IDSett.Tables(0).Rows.Count
            For I = 0 To IDSett.Tables(0).Rows.Count - 1

                CMon = IDSett.Tables(0).Rows(I)("SubjectName")
                Dim newAccordion As New AccordionPane()
                newAccordion.HeaderContainer.Controls.Add(New LiteralControl(CMon))

                IDSettChild = objBlogCodes.GetActivity_Months(YrId, CMon, Classid)
                strContentContainer = "<table cellpadding='5' cellspacing='0' width='95%' border='1' style='border: 1px solid #C0C0C0; border-collapse: collapse;'>"
                ' strContentContainer += "<tr><th>View</th><th>Download</th></tr>"
                strContentContainer += "<tr><td><a href='/DownLoad/" & IDSett.Tables(0).Rows(I)("SyllabusTxt") & "' target='_blank'>Click here to view </a></td>"
                strContentContainer += "<td><a href='/main/Download.aspx?Doc=" & IDSett.Tables(0).Rows(I)("SyllabusTxt") & "' taget='_blank'>Click here to download </a></td></tr></table>"
                '  strContentContainer = "<div>"
                newAccordion.ContentContainer.Controls.Add(New LiteralControl(strContentContainer))
                Accordion1.Panes.Add(newAccordion)



            Next


            objBlogCodes.CloseConnection()

        Catch ex As Exception

        End Try
    End Sub

    Public Sub GetAssignedClass(ByVal TeacherId As Integer)
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            obj.GetDataInDropDown(LstClass, "Select  DISTINCT class, ClassId FROM TeacherClass where yrid=" & YrId & " and TeacherId=" & TeacherId, "class", "ClassId")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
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

    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetTitleDetails()
        End If
    End Sub
End Class
