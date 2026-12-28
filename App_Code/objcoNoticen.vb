Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient

Public Class objcoNoticen
    Private constring As String
    Public Con As SqlConnection
    Dim Dreader As System.Data.SqlClient.SqlDataReader
    Public cmd As SqlCommand
    Dim selectstringCmd As String
    Dim Adapter As SqlDataAdapter
    Dim ds As DataSet

    Public Sub New()

        constring = System.Web.Configuration.WebConfigurationManager.ConnectionStrings("netcare").ToString()
        Con = New SqlConnection(constring)
        Try
            Con.Open()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub CloseConnection()
        Con.Close()
        Con.Dispose()
    End Sub
    Public Function Removesymble(ByVal Strword As String) As String
        Dim data As String = ""
        For m As Integer = 1 To Strword.Length
            If Mid(Strword, m, 1) <> Chr(39) Then
                data = data & Mid(Strword, m, 1)
            Else
                data = data & Chr(39) & Chr(39)
            End If
        Next
        Removesymble = data
    End Function
    Public Sub ExeFireQuery(ByVal Query As String)
        Dim cmd As SqlCommand
        Dim selectstringCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectstringCmd = Query
        cmd = New SqlCommand(selectstringCmd, Con)
        cmd.ExecuteNonQuery()
    End Sub
    Public Function InsertNewsNotice(ByVal updatedate As DateTime,
                                 ByVal notice As String,
                                 ByVal heading As String,
                                 ByVal filename As String,
                                 ByVal action As Integer) As Integer

        Dim cmd As SqlCommand = Nothing
        Dim result As Integer = 0

        Try
            If Con.State <> ConnectionState.Open Then
                Con.Open()
            End If

            Dim sql As String = "INSERT INTO dbo.News_Notice_Table " &
                            "(Updatedate, NAllNotice, action, Nheading, NoticeType) " &
                            "VALUES (@Updatedate, @NAllNotice, @action, @Nheading, @NoticeType); " &
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);"

            cmd = New SqlCommand(sql, Con)

            cmd.Parameters.Add("@Updatedate", SqlDbType.DateTime).Value = updatedate
            cmd.Parameters.Add("@NAllNotice", SqlDbType.NVarChar, 4000).Value = If(notice Is Nothing, "", notice)
            cmd.Parameters.Add("@action", SqlDbType.Int).Value = action
            cmd.Parameters.Add("@Nheading", SqlDbType.NVarChar, 4000).Value = If(heading Is Nothing, "", heading)
            cmd.Parameters.Add("@NoticeType", SqlDbType.VarChar, 100).Value = If(filename Is Nothing, "", filename)

            result = Convert.ToInt32(cmd.ExecuteScalar())

            Return result

        Finally
            If cmd IsNot Nothing Then
                cmd.Dispose()
            End If

            If Con.State = ConnectionState.Open Then
                Con.Close()
            End If
        End Try

    End Function

    Public Function Getdataforrepeater() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From News_Notice_Table order by News_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Getdataforrepeater = ds
    End Function
    Public Function GetdatabyId(ByRef Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From News_Notice_Table where News_Id=" & Id & " order by News_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetdatabyId = ds
    End Function

    Public Function GetAllJobspostAdmin(ByVal J_Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From job_requirement_Table_1 where J_Id=" & J_Id & " order by J_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllJobspostAdmin = ds
    End Function


    Public Function Getdataforjob() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From job_requirement_Table_1 order by j_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Getdataforjob = ds
    End Function


    Public Function Getdatagallery() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From N_PhotoAlbum"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Getdatagallery = ds
    End Function
    Public Function GetAllAlbumAdmin(ByVal ALID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From N_PhotoAlbum where ALID=" & ALID & " order by ALID desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllAlbumAdmin = ds
    End Function

    Public Function GetphotoAlbumAdmin(ByVal ALID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From N_Photodetails where ALID=" & ALID & " order by ALID desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetphotoAlbumAdmin = ds
    End Function

    Public Function GetAdmindetails(ByVal ALID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From N_Photodetails where ID=" & ALID & ""
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAdmindetails = ds
    End Function
    Public Function GetDeletedetails(ByVal ALID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "delete  From N_Photodetails where ID=" & ALID & " and action=1  order by ID desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetDeletedetails = ds
    End Function


    Public Function Getcalendardata() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select *  from calendar"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Getcalendardata = ds
    End Function
    Public Function GetCalendar() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From calendar "
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetCalendar = ds
    End Function
    Public Function GetAllEventsAdmin(ByVal Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From calendar where AId=" & Id & " order by AId desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllEventsAdmin = ds
    End Function
    Public Function GethomegalleryImage() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From Homegallery order by HId desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GethomegalleryImage = ds
    End Function
    Public Function GetEditeImage(ByVal ID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From Homegallery where HId=" & ID & ""
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetEditeImage = ds
    End Function
    Public Function GetEditethought(ByVal Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From Thought_db where T_Id=" & Id & " order by T_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetEditethought = ds
    End Function
    Public Function GetAllthought() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From Thought_db order by T_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllthought = ds
    End Function
    Public Function GetAllFlyer() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From Flyer_Data_table order by F_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllFlyer = ds
    End Function
    Public Function GetFlyerById(ByRef Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From Flyer_Data_table where F_Id=" & Id & " order by F_Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetFlyerById = ds
    End Function
    Public Function Getdataforrepeater1() As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From PTRL_GEST_BOOK order by Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Getdataforrepeater1 = ds
    End Function
    Public Function GetdatabyId1(ByRef Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim strCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        strCmd = "Select * From PTRL_GEST_BOOK where Id=" & Id & " order by Id desc"
        cmd = New SqlCommand(strCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetdatabyId1 = ds
    End Function
    Public Function BuildPager(ByVal TotalCount As Integer, ByVal curPage As Integer, ByVal PageCounterLimit As Integer, ByVal NumberfRowsInpage As Integer, ByVal ALID As String) As String
        Dim start, endn As Integer
        Dim Counter As Integer = 1
        Dim lastpage As Integer
        'TotalRec.Text = " (<i>Total Records: " & TotalCount & ")</i>"
        If (TotalCount \ NumberfRowsInpage) = (TotalCount / NumberfRowsInpage) Then
            lastpage = TotalCount \ NumberfRowsInpage
        Else
            lastpage = (TotalCount \ NumberfRowsInpage) + 1
        End If


        If curPage + PageCounterLimit >= lastpage Then
            ' records are few and less then pagecounter limit 
            If lastpage <= PageCounterLimit Then
                start = 1
                ' Counter = start
                endn = lastpage
            Else
                start = lastpage - PageCounterLimit
                ' Counter = start
                endn = lastpage
            End If
        Else

            '------------ for shifting sloat wize demine the start of a sloat
            '
            Dim Sloat As Integer = 0
            If (curPage \ PageCounterLimit) = (curPage / PageCounterLimit) Then
                Sloat = (curPage \ PageCounterLimit)
                If Sloat = 0 Then
                    Sloat = 1
                End If
            Else
                Sloat = (curPage \ PageCounterLimit) + 1
            End If

            start = (Sloat * PageCounterLimit) - (PageCounterLimit - 1)




            ' start = curPage
            ' Counter = curPage
            endn = start + PageCounterLimit
        End If


        Dim tmpString As String = ""

        Dim curQueryString As String = "?"



        For i As Integer = start To endn Step 1

            If i = curPage Then
                tmpString = tmpString & "<Div class='PagerCurPage'>" & i.ToString & "</Div>"
            Else
                tmpString = tmpString & "<Div class='PagerPageLink'><a href='" & curQueryString & "Page=" & i.ToString & "&id=" & ALID & "'>" & i.ToString & "</a></Div>"
            End If
            '  Counter = Counter + 1

        Next
        If curPage > 1 Then
            tmpString = "<Div class='PagerPrevious'><a href='" & curQueryString & "Page=" & (curPage - 1).ToString & "&id=" & ALID & "'></a></Div>" & tmpString
            tmpString = "<Div class='Pagerfirst'><a href='" & curQueryString & "Page=1&id=" & ALID & "'></a></Div>" & tmpString
        Else
            tmpString = "<Div class='PagerPreviousDisabled'></Div>" & tmpString
            tmpString = "<Div class='PagerfirstDisabled'></Div>" & tmpString
        End If
        If Not curPage = lastpage Then
            tmpString = tmpString & "<Div class='PagerNext'><a href='" & curQueryString & "Page=" & (curPage + 1).ToString & "&id=" & ALID & "'></a></Div>"
            tmpString = tmpString & "<Div class='PagerNext'><a href='" & curQueryString & "Page=" & lastpage & "&id=" & ALID & "'></a></Div>"
        Else
            tmpString = tmpString & "<Div class='PagerNextDisabled'></Div>"
            tmpString = tmpString & "<Div class='PagerNextDisabled'></Div>"
        End If
        Return tmpString

    End Function

    Public Function BuildPagerForAdmin(ByVal TotalCount As Integer, ByVal curPage As Integer, ByVal PageCounterLimit As Integer, ByVal NumberfRowsInpage As Integer, ByVal ALID As String, ByVal pic As String) As String
        Dim start, endn As Integer
        Dim Counter As Integer = 1
        Dim lastpage As Integer
        'TotalRec.Text = " (<i>Total Records: " & TotalCount & ")</i>"
        If (TotalCount \ NumberfRowsInpage) = (TotalCount / NumberfRowsInpage) Then
            lastpage = TotalCount \ NumberfRowsInpage
        Else
            lastpage = (TotalCount \ NumberfRowsInpage) + 1
        End If


        If curPage + PageCounterLimit >= lastpage Then
            ' records are few and less then pagecounter limit 
            If lastpage <= PageCounterLimit Then
                start = 1
                ' Counter = start
                endn = lastpage
            Else
                start = lastpage - PageCounterLimit
                ' Counter = start
                endn = lastpage
            End If
        Else

            '------------ for shifting sloat wize demine the start of a sloat
            '
            Dim Sloat As Integer = 0
            If (curPage \ PageCounterLimit) = (curPage / PageCounterLimit) Then
                Sloat = (curPage \ PageCounterLimit)
                If Sloat = 0 Then
                    Sloat = 1
                End If
            Else
                Sloat = (curPage \ PageCounterLimit) + 1
            End If

            start = (Sloat * PageCounterLimit) - (PageCounterLimit - 1)




            ' start = curPage
            ' Counter = curPage
            endn = start + PageCounterLimit
        End If


        Dim tmpString As String = ""

        Dim curQueryString As String = "?"



        For i As Integer = start To endn Step 1

            If i = curPage Then
                tmpString = tmpString & "<Div class='PagerCurPage'>" & i.ToString & "</Div>"
            Else
                tmpString = tmpString & "<Div class='PagerPageLink'><a href='" & curQueryString & "Page=" & i.ToString & "&ALID=" & ALID & "&pic=" & pic & "'>" & i.ToString & "</a></Div>"
            End If
            '  Counter = Counter + 1

        Next



        If curPage > 1 Then

            tmpString = "<Div class='PagerPrevious'><a href='" & curQueryString & "Page=" & (curPage - 1).ToString & "&ALID=" & ALID & "&pic=" & pic & "'>Previous</a></Div>" & tmpString
            tmpString = "<Div class='Pagerfirst'><a href='" & curQueryString & "Page=1&ALID=" & ALID & "&pic=" & pic & "'>First</a></Div>" & tmpString
        Else


            tmpString = "<Div class='PagerPreviousDisabled'>Previous</Div>" & tmpString
            tmpString = "<Div class='PagerPreviousDisabled'>First</Div>" & tmpString
        End If



        If Not curPage = lastpage Then
            tmpString = tmpString & "<Div class='PagerNext'><a href='" & curQueryString & "Page=" & (curPage + 1).ToString & "&ALID=" & ALID & "&pic=" & pic & "'>Next</a></Div>"
            tmpString = tmpString & "<Div class='PagerNext'><a href='" & curQueryString & "Page=" & lastpage & "&ALID=" & ALID & "&pic=" & pic & "'>Last</a></Div>"
        Else

            tmpString = tmpString & "<Div class='PagerNextDisabled'>Next</Div>"
            tmpString = tmpString & "<Div class='PagerNextDisabled'>Last</Div>"
        End If


        Return tmpString

    End Function
    Public Function GetDataFromTable(ByVal str As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = str
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetDataFromTable = ds
    End Function
    Public Function GetMaxID(ByVal TblName As String, ByVal FieldName As String) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  Max(" & FieldName & ") maxid from " & TblName
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            GetMaxID = Val(ds.Tables(0).Rows(0)("maxid").ToString()) + 1
        Else
            GetMaxID = 1
        End If

    End Function
    Public Function ClearUpperQMark(ByVal Str As String) As String
        Dim temp As String = ""
        For m As Integer = 1 To Str.Length
            If Mid(Str, m, 1) <> Chr(39) Then
                temp = temp & Mid(Str, m, 1)
            Else
                temp = temp & Chr(39) & Chr(39)
            End If
        Next
        ClearUpperQMark = temp
    End Function
    Public Sub FireQuery(ByVal Query As String)

        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = Query

        cmd = New SqlCommand(selectCmd, Con)
        cmd.ExecuteNonQuery()

    End Sub
End Class
