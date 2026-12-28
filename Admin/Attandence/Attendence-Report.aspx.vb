Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_Attandence_Attendence_Report
    Inherits System.Web.UI.Page
    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        Try

            Dim Dset_Dates, Dset_Students As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim TotalDates As Integer
            Dim YrId, Students, atDates, CP, CA, CL, AT, A As Integer
            Dim str, AtText As String

            YrId = objBlogCodes.GetActiveAcadmicYear
            If txtDateFrom.Text = "" Or IsDate(txtDateFrom.Text) = False Then
                Dset_Dates = objBlogCodes.GetAttandence_dates(YrId, LstClass.SelectedValue, "", "")
            Else
                Dset_Dates = objBlogCodes.GetAttandence_dates(YrId, LstClass.SelectedValue, txtDateFrom.Text, txtDateTo.Text)
            End If
            Dset_Students = objBlogCodes.GetAttandence_Students(YrId, LstClass.SelectedValue)

            TotalDates = Dset_Dates.Tables(0).Rows.Count
            If TotalDates > 0 Then

                LBLRept.Text = "<table id='t1'  border=1 cellspacing=0 style='border: 1px solid #C0C0C0;border-collapse: collapse; width=auto;'> "

                'header row
                'str = "<tr >"
                'str += "<td nowrap></td><td nowrap></td>"
                'For i = 0 To TotalDates - 1
                '    str += "<td nowrap>" & i + 1 & "</td>"
                'Next
                'str += "<td nowrap></td>"
                'str += "<td nowrap></td>"
                'str += "<td nowrap></td>"
                'str += "</tr>"
                'LBLRept.Text += str
                'LBLRept.Text += "<tr> <td colspan=" & TotalDates + 5 & "> " & LstClass.SelectedItem.Text & "  </td> </tr>"
                'LBLRept.Text += "<tr><td colspan=" & TotalDates + 5 & "> Total Working Days : " & TotalDates & "  </td> </tr>"

                str = "<tr bgcolor='Gainsboro'>"
                str += "<td nowrap></td><td nowrap></td>"
                For i = 0 To TotalDates - 1
                    str += "<td nowrap>" & i + 1 & "</td>"
                Next
                str += "<td nowrap>.</td>"
                str += "<td nowrap>.</td>"
                str += "<td nowrap>.</td>"
                str += "</tr>"
                LBLRept.Text += str

                str = "<tr bgcolor='Gainsboro'>"
                str += "<td nowrap>Roll No</td><td nowrap>Student Name</td>"
                For i = 0 To TotalDates - 1
                    str += "<td nowrap>" & CDate(Dset_Dates.Tables(0).Rows(i)(0)).ToString("dd-MMM-yy") & "</td>"
                Next
                str += "<td nowrap>Total (P) </td>"
                str += "<td nowrap>Total (A) </td>"
                str += "<td nowrap>Total (L) </td>"
                str += "</tr>"
                LBLRept.Text += str

                'Students, atDates
                str = ""
                For Students = 0 To Dset_Students.Tables(0).Rows.Count - 1
                    str += "<tr>"
                    str += "<td bgcolor='Gainsboro'>" & Dset_Students.Tables(0).Rows(Students)("RollNo").ToString & "</td>"
                    'str += "<td nowrap>" & Students & "</td>"
                    str += "<td nowrap bgcolor='Gainsboro'>" & Dset_Students.Tables(0).Rows(Students)("StName").ToString & "</td>"
                    CP = 0
                    CA = 0
                    CL = 0
                    AtText = ""
                    For i = 0 To TotalDates - 1
                        'str += "<td>" & CDate(Dset_Dates.Tables(0).Rows(i)(0)).ToString("dd-MMM-yy") & "</td>"

                        AT = objBlogCodes.GetAttendance_(CDate(Dset_Dates.Tables(0).Rows(i)(0)), Dset_Students.Tables(0).Rows(Students)("Stid"), YrId)

                        If AT = 1 Then
                            CP += 1
                            AtText = "P"
                        ElseIf AT = 2 Then
                            CA += 1
                            AtText = "A"
                        ElseIf AT = 3 Then
                            CL += 1
                            AtText = "L"
                        ElseIf AT = 4 Then

                            AtText = "Na"
                        Else
                            AtText = " "

                        End If

                        str += "<td nowrap>" & AtText & "</td>"
                    Next
                    str += "<td nowrap>" & CP & " </td>"
                    str += "<td nowrap>" & CA & " </td>"
                    str += "<td nowrap>" & CL & " </td>"
                    str += "</tr>"
                Next
                LBLRept.Text += str
                LBLRept.Text += "</table>"
                LBLClass.Text = "<CENTER><B> " & LstClass.SelectedItem.Text & "<BR>"
                LBLClass.Text += " Total Working Days : " & TotalDates & "  </B></CENTER>"
                LblForPrint.Text = LBLClass.Text
                LblForPrint.Text += LBLRept.Text
            End If

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                GetAllClasses()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetAllClasses()
        Try

            Dim obj As New clsCommon()
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear
            obj.GetDataInDropDown(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by Slno", "ClassName", "CLassID")
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
End Class
