Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports AjaxControlToolkit
Partial Class Student_Activity_Calendar
    Inherits System.Web.UI.Page
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim IDSettChild As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            Dim YrId, Classid, I, J As Integer
            Dim CMon As String = ""
            Dim IND As Integer
            Dim strContentContainer As String = ""
            YrId = objBlogCodes.GetActiveAcadmicYear
            Classid = objBlogCodes.GetStudentField_ofStudent("StClass", User.Identity.Name, YrId)

            IDSett = objBlogCodes.GetActivitisStudentAndParent(YrId, Classid)
            IND = -1
            'IDSett.Tables(0).Rows.Count
            For I = 0 To IDSett.Tables(0).Rows.Count - 1
                If Not CMon = IDSett.Tables(0).Rows(I)("Month") Then 'Add new header
                    CMon = IDSett.Tables(0).Rows(I)("Month")

                    Dim newAccordion As New AccordionPane()
                    newAccordion.HeaderContainer.Controls.Add(New LiteralControl(CMon))
                    IDSettChild = objBlogCodes.GetActivity_Months(YrId, CMon, Classid)
                    strContentContainer = ""
                    strContentContainer += " <table class='table thead-inverse' cellpadding='5' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0; border-collapse: collapse;'>"
                    strContentContainer += "   <tr bgcolor='Gainsboro'> <th align='center' width='5%'> S.No.</th><th align='center' width='20%'>Day </th><th align='center' width='20%'> Date </th><th align='center' width='50%'>Event</th></tr>"
                    For J = 0 To IDSettChild.Tables(0).Rows.Count - 1
                        If IDSettChild.Tables(0).Rows(J)("DayType") = 1 Then
                            strContentContainer += "<tr onmouseover=this.bgColor='#FFFF99' onmouseout=this.bgColor='#FFFFFF'>"
                        Else
                            strContentContainer += "<tr style='color:Red; font-weight:bold; font-size:15px; font-family:arial;'>"
                        End If

                        strContentContainer += "<td align='center' >" & IDSettChild.Tables(0).Rows(J)("rowNo") & "</td>"
                        strContentContainer += "<td align='center' >" & IDSettChild.Tables(0).Rows(J)("day") & "</td>"
                        strContentContainer += "<td align='center' >" & IDSettChild.Tables(0).Rows(J)("date1") & "</td>"
                        strContentContainer += "<td align='center' >" & IDSettChild.Tables(0).Rows(J)("Event") & "</td>"
                        strContentContainer += "</tr>"

                    Next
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

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetDataInRepeater()
    End Sub
End Class
