Imports System.Data
Imports System.Data.SqlClient
Partial Class PrincipalDetails_All_Search
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon
            If IsPostBack <> True Then
                Dim YrId As Integer
                YrId = obj.GetActiveAcadmicYear
                obj.GetDataInDropDown_label(LstClass, "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & YrId & " Order by CLassID", "ClassName", "CLassID", "All")
                ' Session("Query") = "Select * From ViewStudentMstClass "
                '  LBLUserDetails.Text = Page.User.Identity.Name
                If Session("UT") = 2 Then
                    Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
                    sb.Append("<script language='javascript'>")
                    sb.Append("document.getElementById('DivStudent').style.display = 'none';")
                    sb.Append("document.getElementById('DivTeacher').style.display = '';")
                    ''sb.Append("document.getElementById('DivST').style.visibility = 'visible';")
                    sb.Append("</script>")
                    ScriptManager.RegisterStartupScript(TXTSEARCH, Me.GetType(), "JSCR", sb.ToString(), False)
                    rdoteacher.Checked = True
                Else
                    Dim sb As System.Text.StringBuilder = New System.Text.StringBuilder()
                    sb.Append("<script language='javascript'>")
                    sb.Append("document.getElementById('DivStudent').style.display = '';")
                    sb.Append("document.getElementById('DivTeacher').style.display = 'none';")
                    ''sb.Append("document.getElementById('DivST').style.visibility = 'visible';")
                    sb.Append("</script>")
                    rdostudent.Checked = True
                    ScriptManager.RegisterStartupScript(TXTSEARCH, Me.GetType(), "JSCR", sb.ToString(), False)
                End If
                If Session("Query") <> "" Then
                    GetDataInRepeater()
                End If
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub BtnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSearch.Click
        Try

            makeQuery()
            If Session("Query") <> "" Then
                GetDataInRepeater()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater()
        Try

            Dim IDSett As New DataSet
            Dim objBlogCodes As New clsCommon()
            Dim NoOFRows As Integer = 10
            Dim NoOfCounter As Integer = 6
            IDSett = objBlogCodes.GetSearchResult(Session("Query"))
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
            TotalRec.Text = " <i>Total Messages: " & IDSett.Tables(0).Rows.Count & "</i>"
            lblPageCountTop.Text = objBlogCodes.BuildPager(IDSett.Tables(0).Rows.Count, curPage, NoOfCounter, NoOFRows)
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Repeater1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles Repeater1.ItemDataBound
        Try

            Dim LBLnm As Label = DirectCast(e.Item.FindControl("LBLName"), Label)
            Dim Pic As Label = DirectCast(e.Item.FindControl("LBLImage"), Label)
            Dim LBLf1 As Label = DirectCast(e.Item.FindControl("LBLfld1"), Label)
            Dim LBLf2 As Label = DirectCast(e.Item.FindControl("LBLfld2"), Label)
            Dim LBLf3 As Label = DirectCast(e.Item.FindControl("LBLfld3"), Label)
            Dim LBLf4 As Label = DirectCast(e.Item.FindControl("LBLfld4"), Label)
            Dim LBLf5 As Label = DirectCast(e.Item.FindControl("LBLfld5"), Label)

            Dim LBLV1 As Label = DirectCast(e.Item.FindControl("LBLVal1"), Label)
            Dim LBLV2 As Label = DirectCast(e.Item.FindControl("LBLVal2"), Label)
            Dim LBLV3 As Label = DirectCast(e.Item.FindControl("LBLVal3"), Label)
            Dim LBLV4 As Label = DirectCast(e.Item.FindControl("LBLVal4"), Label)
            Dim LBLV5 As Label = DirectCast(e.Item.FindControl("LBLVal5"), Label)
            Dim LBLLink As Label = DirectCast(e.Item.FindControl("LBLLink"), Label)

            Dim rv As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
            If Session("UT") = 1 Then
                LBLnm.Text = rv.Row("StName").ToString
                LBLf1.Text = "Class :"
                LBLf2.Text = "Father Name : "
                LBLf3.Text = "Dob :"
                LBLf4.Text = "Con. Person :"
                LBLf5.Text = "Contact No :"
                LBLV1.Text = rv.Row("Class").ToString
                LBLV2.Text = rv.Row("FatherName").ToString
                LBLV3.Text = rv.Row("DDOB").ToString
                LBLV4.Text = rv.Row("ContactPerson").ToString
                LBLV5.Text = rv.Row("ContactMob").ToString
                LBLLink.Text = "<a href='PreviewStudents.aspx?loginID=" & rv.Row("STLoginId").ToString & "'> " & "More" & "</a>"

                Pic.Text = "<center><img src='/StudentImages/Thumbs/" & rv.Row("Photo").ToString & "' border=1/></center>"
            ElseIf Session("UT") = 2 Then
                LBLnm.Text = rv.Row("Name").ToString
                LBLf1.Text = "Address :"
                LBLf2.Text = "Dob :"
                LBLf3.Text = "Mobile :"
                LBLf4.Text = "Father / husband Name  :"
                LBLf5.Text = "Father / husband Mobile :"
                LBLV1.Text = rv.Row("Address").ToString
                LBLV2.Text = rv.Row("Dob").ToString
                LBLV3.Text = rv.Row("Mobile").ToString
                LBLV4.Text = rv.Row("FatherOrHusbandName").ToString
                LBLV5.Text = rv.Row("FatherORHusbandMob").ToString
                LBLLink.Text = "<a href='/PreviewTeacher.aspx?loginID=" & rv.Row("LoginID").ToString & "'> " & "More" & "</a>"

                Pic.Text = "<center><img src='StudentImages/Thumbs/" & rv.Row("Photo").ToString & "' border=1/></center>"

            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub makeQuery()
        Try

            Dim SqlQuery As String = ""
            Dim obj As New clsCommon
            Dim isfirst, isClassSelect As Integer
            If rdostudent.Checked = True Then
                SqlQuery = "Select * From ViewStudentMstClass "
                isfirst = 0
                If ChkName.Checked = True Then
                    SqlQuery += " Where StName like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                    isfirst = 1
                End If


                If ChkAddress.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or StAddrres like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                    Else
                        SqlQuery += " Where StAddrres like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                        isfirst = 1
                    End If
                End If

                If ChkFatherName.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or FatherName like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                    Else
                        SqlQuery += " Where FatherName like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                        isfirst = 1
                    End If
                End If

                If ChkMotherName.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or MotherName like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                    Else
                        SqlQuery += " Where MotherName like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                        isfirst = 1
                    End If
                End If

                If ChkPhone.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or FatherPhone like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or  MotherPhone like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or FatherMob2 like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or MotherMob2 like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or ContactMob  like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                    Else
                        SqlQuery += " Where FatherPhone like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or  MotherPhone like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or FatherMob2 like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or MotherMob2 like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or ContactMob  like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                        isfirst = 1
                    End If
                End If

                If ChkUserID.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or STLoginId like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or  ParentUser like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') "
                    Else
                        SqlQuery += " Where STLoginId like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or  ParentUser like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') "
                        isfirst = 1
                    End If
                End If

                If LstClass.SelectedIndex > 0 Then
                    If isfirst = 1 Then
                        SqlQuery += "  and ( " & " StClass =" & LstClass.SelectedValue & ")"
                    Else
                        SqlQuery += "  where  " & " StClass =" & LstClass.SelectedValue
                    End If
                End If

                Session("Query") = SqlQuery
                Session("UT") = 1
            ElseIf rdoteacher.Checked = True Then


            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub BtnTeacherSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnTeacherSearch.Click
        makeQuery1()
        Response.Redirect("/Management/Display.aspx")
    End Sub
    Public Sub makeQuery1()
        Try

            Dim SqlQuery As String = ""
            Dim obj As New clsCommon
            Dim isfirst, isClassSelect As Integer
            If rdoteacher.Checked = True Then
                SqlQuery = "Select * From Teachers "
                isfirst = 0
                If ChkTeacherName.Checked = True Then
                    SqlQuery += " Where Name like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%')"
                    isfirst = 1
                End If


                If ChkTeacherAddress.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or Address like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%')"
                    Else
                        SqlQuery += " Where Address like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%')"
                        isfirst = 1
                    End If
                End If

                If ChkTeacherFather.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or FatherOrHusbandName like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%')"
                    Else
                        SqlQuery += " Where FatherOrHusbandName like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%')"
                        isfirst = 1
                    End If
                End If



                If ChkTeacherPhone.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or HomePhone like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%') or  Mobile2 like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or Mobile like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or EmergencyMobileNo like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or FatherORHusbandMob  like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                    Else
                        SqlQuery += " Where HomePhone like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%') or  Mobile2 like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or Mobile like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or EmergencyMobileNo like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') or FatherORHusbandMob  like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%')"
                        isfirst = 1
                    End If
                End If

                If ChkTeacherUserId.Checked = True Then
                    If isfirst = 1 Then
                        SqlQuery += " or LoginID like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%') or  ParentUser like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') "
                    Else
                        SqlQuery += " Where LoginID like('" & obj.ClearUpperQMark(TxtSearch1.Text) & "%') or  ParentUser like('" & obj.ClearUpperQMark(TXTSEARCH.Text) & "%') "
                        isfirst = 1
                    End If
                End If

                Session("Query") = SqlQuery
                Session("UT") = 2
                LBLMsg1.Text = Session("Query")
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
