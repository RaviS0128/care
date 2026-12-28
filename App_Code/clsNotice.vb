Imports CClass
Imports System.Data.SqlClient
Imports System.Data
Imports System.Collections.Generic

Public Class Notice
    Public Function GetAllNewsNotice() As Data.DataTable
        Dim objdb As New CClass()
        GetAllNewsNotice = objdb.TableWithOutParam("Select *  From News_Notice_Table where action=1 order by News_ID desc")
    End Function
    Public Function wordwrap(s As String, length As Integer) As String
        Dim words As String() = Clear(s).Split(" ")
        If words(0).Length > length Then
            Return words(0)
        End If
        Dim sb = New StringBuilder()
        For Each word As String In words
            If (sb.ToString & word.Trim).Length > length Then
                Return String.Format("{0}...", sb.ToString().TrimEnd(" "))
            End If
            sb.Append(word + " ")
        Next
        Return String.Format("{0}", sb.ToString().TrimEnd(" "))
    End Function
    Public Function Clear(ByVal htmlString As String) As String
        Dim pattern As String
        pattern = "<(.|\n)*?>"
        Return Regex.Replace(htmlString, pattern, String.Empty).Trim()
        Clear = ""
    End Function


    Public Function getreq() As Data.DataTable
        Dim objdb As New CClass()
        getreq = objdb.TableWithOutParam("Select *  From job_requirement_Table_1 ")
    End Function


    Public Function GetPAlbum() As Data.DataTable
        Dim objdb As New CClass()
        GetPAlbum = objdb.TableWithOutParam("Select *  From N_PhotoAlbum where act=1 order by ALID desc")
    End Function
    Public Function GetAllNoticeDetails(ByVal id As String) As DataTable
        Dim objdb As New CClass()
        Dim parameters As New List(Of SqlParameter)
        parameters.Add(New SqlParameter("@id", Data.SqlDbType.VarChar) With {.Value = id})
        Return objdb.GetData("Select *  From News_Notice_Table where  News_ID=@id ", parameters)
    End Function
    Public Function GetAllNotice() As DataTable
        Dim objdb As New CClass()
       
        GetAllNotice = objdb.TableWithOutParam("Select *  From News_Notice_Table where action=1 ")
    End Function
    Public Function GetcalendarDetails(ByVal id As String) As DataTable
        Dim objdb As New CClass()
        Dim parameters As New List(Of SqlParameter)
        parameters.Add(New SqlParameter("@id", Data.SqlDbType.VarChar) With {.Value = id})
        Return objdb.GetData("Select *  From calendar where  AID=@id ", parameters)
    End Function
End Class
