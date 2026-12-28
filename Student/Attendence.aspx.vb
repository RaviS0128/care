Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Imaging
Imports AjaxControlToolkit
Imports System.Web.UI.DataVisualization.Charting
Partial Class Student_Attendence
    Inherits System.Web.UI.Page
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim IDSettChild As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            Dim YrId, I, J, STID, TP, TA, TL As Integer
            Dim CMon As String = ""
            Dim Att As String
            Dim IND As Integer = -1
            Dim strContentContainer As String = ""
            YrId = objBlogCodes.GetActiveAcadmicYear
            STID = objBlogCodes.GetStudentField_ofStudent("StId", User.Identity.Name, YrId)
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
                    strContentContainer += " <table class='table thead-inverse' cellpadding='4' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0; border-collapse: collapse;'>"
                    strContentContainer += "   <tr> <th align='left' width='5%'> Sl.No.</th><th align='left' width='30%'>Day</th><th align='left' width='30%'>Date</th><th align='left' width='60%'>Attendance</th></tr>"
                    For J = 0 To IDSettChild.Tables(0).Rows.Count - 1
                        If IDSettChild.Tables(0).Rows(J)("Attandence") = 1 Then
                            strContentContainer += "<tr onmouseover=this.bgColor='#DAF1C0' onmouseout=this.bgColor='#FFFFFF'>"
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

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       

        GetDataInRepeater()
    End Sub

    Public Sub GetMyMonthList(ByVal MyddlMonthList As DropDownList, ByVal SetCurruntMonth As Boolean)
        Try

            Dim month As DateTime = Convert.ToDateTime("1/1/2000")
            For i As Integer = 0 To 11

                Dim NextMont As DateTime = month.AddMonths(i)
                Dim list As New ListItem()
                list.Text = NextMont.ToString("MMMM")
                list.Value = NextMont.Month.ToString()
                MyddlMonthList.Items.Add(list)
            Next
            MyddlMonthList.Items.Add("All")

        Catch ex As Exception

        End Try

    End Sub

    

    Public Function GetDataTable(ByVal stid As Integer, ByVal yrid As Integer, ByVal month As String) As System.Data.DataTable

        Dim dt As New DataTable
        Dim ds As New DataSet()
        Dim obj As New clsCommon
        ds = obj.GetDataFromTable("select count(absent) as absent,count(present) as present,count(leave) as leave from myatt where stid=" & stid & " and yrid=" & yrid & " and datename(MM,date)='" & month & "'")


        dt.Columns.Add(New DataColumn("Attendance", GetType(String)))
        dt.Columns.Add(New DataColumn("Value", GetType(Integer)))

        Dim dtrow As DataRow
        dtrow = dt.NewRow
        dtrow("Attendance") = "Present"
        dtrow("Value") = CType(ds.Tables(0).Rows(0)("present").ToString(), Integer)
        dt.Rows.Add(dtrow)
        dtrow = dt.NewRow
        dtrow("Attendance") = "Absent"
        dtrow("Value") = CType(ds.Tables(0).Rows(0)("Absent").ToString(), Integer)
        dt.Rows.Add(dtrow)
        dtrow = dt.NewRow
        dtrow("Attendance") = "Leave"
        dtrow("Value") = CType(ds.Tables(0).Rows(0)("Leave").ToString(), Integer)
        dt.Rows.Add(dtrow)
        GetDataTable = dt

    End Function

    
End Class

