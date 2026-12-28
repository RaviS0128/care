Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Imaging
Imports AjaxControlToolkit
Imports System.Web.UI.DataVisualization.Charting
Partial Class Student_Syllabus
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If IsPostBack <> True Then
                GetAllClasses()
                LstClass.SelectedIndex = 1
                GetAssignedSubjects(LstClass.SelectedValue)
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllClasses()
        Dim obj As New clsCommon
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstClass, "Select * from ViewStudentMstClass Where STLoginId='" & User.Identity.Name & "' and YrId=" & YrId & "", "Class", "StClass")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Protected Sub LstClass_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstClass.SelectedIndexChanged
        If LstClass.SelectedIndex > 0 Then
            GetAssignedSubjects(LstClass.SelectedValue)
        Else
            LstSubject.Items.Clear()
        End If
    End Sub
    Public Sub GetAssignedSubjects(ByVal ClassId As Integer)
        Dim obj As New clsCommon()
        Dim YrId As Integer
        YrId = obj.GetActiveAcadmicYear
        obj.GetDataInDropDown(LstSubject, "Select distinct SubjectName,SubjectId FROM TeacherClass where Yrid=" & YrId & "  and ClassId=" & ClassId, "SubjectName", "SubjectId")
        obj.CloseConnection()
        obj = Nothing
    End Sub
    Public Sub GetDataInRepeater()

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

        IDSett = obj.GetSyllabusForAdmin(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlTearm.SelectedItem.Text.ToString)
        If IDSett.Tables(0).Rows.Count < 1 Then
            lblMsg.Visible = True
            btnOk.Visible = True
        Else
            lblMsg.Visible = False
            btnOk.Visible = False
        End If
        For I = 0 To IDSett.Tables(0).Rows.Count - 1
            'Label1.Text = Label1.Text + " P  " & I + 1 & " > "
            CMon = IDSett.Tables(0).Rows(I)("SubTearm")
            Label1.Text = CMon
            Dim newAccordion As New AccordionPane()
            newAccordion.HeaderContainer.Controls.Add(New LiteralControl(CMon))
            IDSettChild = obj.GetSyllabusForAdminSub(YrId, LstClass.SelectedValue, LstSubject.SelectedValue, ddlTearm.SelectedItem.Text, CMon)

            strContentContainer = ""
            strContentContainer += " <table cellpadding='0' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0; border-collapse: collapse;'>"
            strContentContainer += "   <tr bgcolor='Gainsboro'> <th align='left'  >Details of Syllabus</th></tr>"
            For J = 0 To IDSettChild.Tables(0).Rows.Count - 1

                strContentContainer += "<tr><td>" & IDSettChild.Tables(0).Rows(J)("SyllabusMatter") & "</td></tr>"

                If IDSettChild.Tables(0).Rows(J)("SyllabusTxt") <> "File-Not-Available.jpg" Then
                    strContentContainer += "<td style='line-height:30px; font-weight:bold; text-transform:uppercase; color:#513D00;'><a href='Download.aspx?Doc=" & IDSettChild.Tables(0).Rows(J)("SyllabusTxt").ToString & "' taget='_blank'><img src='/images/downloadbutton.png'style='margin-bottom:-12px; margin-left:10px;' >&nbsp;&nbsp;&nbsp;Click here to download </a></td></tr>"
                End If
            Next
            strContentContainer += "</table>"
            newAccordion.ContentContainer.Controls.Add(New LiteralControl(strContentContainer))
            Accordion1.Panes.Add(newAccordion)
        Next
        objBlogCodes.CloseConnection()
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Try


      
            GetDataInRepeater()
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub btnOk_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Try


            Response.Redirect("Syllabus.aspx")
        Catch ex As Exception

        End Try
    End Sub
End Class
