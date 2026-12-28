Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports AjaxControlToolkit
Partial Class ParentDetails_Attendence
    Inherits System.Web.UI.Page
    Public Sub GetDataInRepeater()

        Dim IDSett As New DataSet
        Dim IDSettChild As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 10
        Dim NoOfCounter As Integer = 6
        Dim YrId, I, J, STID, TP, TA, TL As Integer
        Dim CMon As String = ""
        Dim Att As String
        Dim strContentContainer As String = ""
        Dim IND As Integer = -1
        YrId = objBlogCodes.GetActiveAcadmicYear
        STID = objBlogCodes.GetStudentField_ofStudent_FromParent("StId", User.Identity.Name, YrId)
        IDSett = objBlogCodes.GetAttendence(YrId, STID)
        TP = 0
        TA = 0
        TL = 0
        'IDSett.Tables(0).Rows.Count
        For I = 0 To IDSett.Tables(0).Rows.Count - 1
            If Not CMon = IDSett.Tables(0).Rows(I)("Month") Then 'Add new header
                CMon = IDSett.Tables(0).Rows(I)("Month")
                Dim newAccordion As New AccordionPane()
                newAccordion.HeaderContainer.Controls.Add(New LiteralControl(CMon))
                IDSettChild = objBlogCodes.GetAttendence_Months(YrId, CMon, STID)
                strContentContainer = ""
                strContentContainer += " <table class='table thead-inverse' cellpadding='0' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0; border-collapse: collapse;'>"
                strContentContainer += "   <tr bgcolor='Gainsboro'> <th align='left' width='5%'> Sl.No.</th><th align='left' width='30%'>Day</th><th align='left' width='30%'>Date</th><th align='left' width='60%'>Attandence</th></tr>"
                For J = 0 To IDSettChild.Tables(0).Rows.Count - 1
                    If IDSettChild.Tables(0).Rows(J)("Attandence") = 1 Then
                        strContentContainer += "<tr onmouseover=this.bgColor='#FFFF99' onmouseout=this.bgColor='#FFFFFF'>"
                        Att = "Present"
                        TP = TP + 1
                    ElseIf IDSettChild.Tables(0).Rows(J)("Attandence") = 2 Then
                        strContentContainer += "<tr style='color:Red;'>"
                        Att = "Absent"
                        TA = TA + 1
                    ElseIf IDSettChild.Tables(0).Rows(J)("Attandence") = 3 Then

                        strContentContainer += "<tr style='color:Blue;'>"
                        Att = "Leave"
                        TL = TL + 1
                    Else
                        strContentContainer += "<tr style='color:Gray;'>"
                        Att = "NA"
                    End If

                    strContentContainer += "<td>" & IDSettChild.Tables(0).Rows(J)("rowNo") & "</td>"
                    strContentContainer += "<td>" & IDSettChild.Tables(0).Rows(J)("day") & "</td>"
                    strContentContainer += "<td>" & IDSettChild.Tables(0).Rows(J)("date1") & "</td>"
                    strContentContainer += "<td>" & Att & "</td>"
                    strContentContainer += "</tr>"

                Next
                strContentContainer += "<tr><td  class='style2'></td><td class='style2'>Total(Present)</td>"
                strContentContainer += "<td class='style2'>Total(Absent)</td>"
                strContentContainer += "<td class='style2'>Total(Leave)</td></tr>"
                strContentContainer += "<tr><td  class='style2'></td><td class='style2'>" & TP & "</td>"
                strContentContainer += "<td class='style2'>" & TA & "</td>"
                strContentContainer += "<td class='style2'>" & TL & "</td></tr>"
                strContentContainer += "</table>"
                newAccordion.ContentContainer.Controls.Add(New LiteralControl(strContentContainer))
                Accordion1.Panes.Add(newAccordion)
                IND = IND + 1

                If UCase(CMon) = UCase(Date.Today.ToString("MMMM")) Then
                    Accordion1.SelectedIndex = IND

                End If
            End If


        Next


        objBlogCodes.CloseConnection()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetDataInRepeater()
    End Sub
End Class
