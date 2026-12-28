Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_AcadmicDetails_Add_Circular
    Inherits System.Web.UI.Page
    Public pageNo As Integer
    Dim fileExt As String
    Dim fileName As String    ' used to store the file extension (saves finding it mulitple times)
    Dim fileFld As HttpPostedFile   ' used to grab the file upload from the form
    Public Const upload_max_size As Integer = 5000


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim obj As New clsCommon()
            If IsPostBack <> True Then
                Application("Mode") = 0
                If Not Request.QueryString("Edite") = "" Then ' normal mode
                    Application("Mode") = 1

                    GetTitleDetails(Request.QueryString("Edite"))
                End If

                If Not Request.QueryString("Delete") = "" Then


                    obj.FireQuery("Delete from Circulars where CircularId=" & Request.QueryString("Delete"))

                End If
                GetDataInRepeater()
            End If
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetTitleDetails(ByVal Id As String)
        Try

            Dim Dreader As System.Data.SqlClient.SqlDataReader
            Dim obj As New clsCommon()

            Dreader = obj.FatchDataFromTable("Select * from Circulars Where CircularId=" & Id)
            Lblid.Text = ""
            While Dreader.Read()


                If IsDBNull(Dreader("CircularId")) = False Then
                    Lblid.Text = Dreader("CircularId")
                End If
                If IsDBNull(Dreader("Message")) = False Then
                    txtMessage.Content = Dreader("Message")
                End If

                If IsDBNull(Dreader("Title")) = False Then
                    TxtTitle.Text = Dreader("Title")
                End If
                If IsDBNull(Dreader("Date")) = False Then
                    txtDate.Text = Dreader("Date")
                End If

                If IsDBNull(Dreader("Active")) = False Then
                    If Val(Dreader("Active")) = 1 Then
                        Chkactive.Checked = True
                    Else
                        Chkactive.Checked = False
                    End If
                End If

                If IsDBNull(Dreader("forStudents")) = False Then
                    If Val(Dreader("forStudents")) = 1 Then
                        CHKStudents.Checked = True
                    Else
                        CHKStudents.Checked = False
                    End If
                End If

                If IsDBNull(Dreader("ForTeachers")) = False Then
                    If Val(Dreader("ForTeachers")) = 1 Then
                        chkTeacher.Checked = True
                    Else
                        chkTeacher.Checked = False
                    End If
                End If

                If IsDBNull(Dreader("Parents")) = False Then
                    If Val(Dreader("Parents")) = 1 Then
                        chkparents.Checked = True
                    Else
                        chkparents.Checked = False
                    End If
                End If


                If IsDBNull(Dreader("Isnew")) = False Then
                    If Val(Dreader("Isnew")) = 1 Then
                        CHKShowAlert.Checked = True
                    Else
                        CHKShowAlert.Checked = False
                    End If
                End If
            End While
            obj.CloseConnection()
            obj = Nothing

        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetDataInRepeater()
        Try

       
        Dim IDSett As New DataSet
        Dim objBlogCodes As New clsCommon()
        Dim NoOFRows As Integer = 10
        Dim NoOfCounter As Integer = 6
        Dim YrId As Integer
        YrId = objBlogCodes.GetActiveAcadmicYear

        IDSett = objBlogCodes.GetCirculars(YrId)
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
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Upload()
    End Sub
    Sub Upload()
        Try

            Dim curPage As Integer
            Randomize() ' used to help the cache-busting on the preview images


            If LCase(Request.ServerVariables("REQUEST_METHOD")) = "post" Then
                fileFld = Request.Files(0)  ' get the first file uploaded from the form (note:- you can use this to itterate through more than one image)

                If fileFld.ContentLength > upload_max_size * 1024 Then
                    LblMsg.Text = "Sorry, the File must be less than " & upload_max_size & "Kb"

                Else

                    Try
                        fileExt = System.IO.Path.GetExtension(fileFld.FileName).ToLower()
                        fileName = System.IO.Path.GetFileNameWithoutExtension(fileFld.FileName).ToLower()

                        fileName = "Circular_"
                        fileName = fileName & Date.Now.Month
                        fileName = fileName & Date.Now.Day
                        fileName = fileName & Date.Now.Hour
                        fileName = fileName & Date.Now.Minute
                        fileName = fileName & Date.Now.Second
                        fileName = fileName & Date.Now.Millisecond
                        If fileFld.ContentLength = 0 Then
                            fileName = ""
                        Else
                            fileName = fileName & fileExt
                            FUForDownload.SaveAs(Server.MapPath("~/DownLoadData/" & fileName))
                        End If


                        SaveToTable(fileName)

                        If Not IsNothing(Request.QueryString("Page")) Then
                            curPage = Convert.ToInt32(Request.QueryString("Page"))
                            Response.Redirect("Add-Circular.aspx?Page=" & curPage)
                        Else
                            Response.Redirect("Add-Circular.aspx?Page=1")
                        End If
                    Catch ex As Exception
                        LblMsg.Text = "Sorry, there was a problem saving the file. <br>" & ex.ToString
                    End Try

                End If


            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub SaveToTable(ByVal fileName As String)
        Dim obj As New clsCommon
        Try


            Dim StrInsert As String
            Dim Active, T, P, S, A As Integer
            Dim Aid As Integer
            Dim YrId As Integer
            YrId = obj.GetActiveAcadmicYear

            If Chkactive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If
            If chkTeacher.Checked = True Then
                T = 1
            Else
                T = 0
            End If

            If chkparents.Checked = True Then
                P = 1
            Else
                P = 0
            End If
            If CHKStudents.Checked = True Then
                S = 1
            Else
                S = 0
            End If
            If CHKShowAlert.Checked = True Then
                A = 1
            Else
                A = 0
            End If

            If chkAll.Checked = True Then
                T = 1
                P = 1
                S = 1
            End If


            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("Circulars", "CircularId")
                Lblid.Text = Aid
                StrInsert = "insert into Circulars(YrId, CircularId, Title, Date, Message, Active, forStudents, ForTeachers, Parents,Isnew,DownloadFile)" & _
               " Values(" & YrId & "," & Aid & ",'" & obj.ClearUpperQMark(TxtTitle.Text) & "','" & obj.ClearUpperQMark(txtDate.Text) & "','" & obj.ClearUpperQMark(txtMessage.Content) & "'," & Active & "," & S & "," & T & "," & P & "," & A & ",'" & fileName & "')"


            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If


                StrInsert = "update Circulars set Title='" & obj.ClearUpperQMark(TxtTitle.Text) & "',Date='" & obj.ClearUpperQMark(txtDate.Text) & "',Message='" & obj.ClearUpperQMark(txtMessage.Content) & "',Active=" & Active & ", forStudents=" & S & ", ForTeachers=" & T & ",Parents=" & P & ",Isnew=" & A
                StrInsert = StrInsert + " Where CircularId=" & Val(Lblid.Text)


            End If

            Try
                obj.FireQuery(StrInsert)
                obj.CloseConnection()
                obj = Nothing

            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Chkactive_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Chkactive.CheckedChanged

    End Sub
End Class
