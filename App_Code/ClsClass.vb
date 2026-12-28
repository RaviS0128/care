Imports System.Data.SqlClient
Imports System.Data
Imports System.Collections.Generic
Public Class CClass
    Inherits NConnection
    Implements IDisposable
    Private _connection As SqlConnection
    Private _command As SqlCommand
    Private _adapter As SqlDataAdapter
    Private _reader As SqlDataReader
    Private _sqlParameter As New SqlParameter()
    Public Sub New()
        Me._connection = MyBase.connectioncreate()
    End Sub
    Private Sub OpenConnection()
        If Me._connection Is Nothing Then
            Me._connection = MyBase.connectioncreate()
        End If
        If Me._connection.State = System.Data.ConnectionState.Closed Then
            Me._connection.Open()
        End If
        _command = New SqlCommand()
        _command.Connection = _connection
    End Sub
    Private Sub CloseConnection()
        If _connection.State = ConnectionState.Open Then
            _connection.Close()
        End If
    End Sub
    Public Sub Dispose() Implements IDisposable.Dispose
        If _connection IsNot Nothing Then
            _connection.Dispose()
        End If
        _connection = Nothing
    End Sub
    Public Function TableWithOutParam(_procedureName As String) As DataTable
        Me.OpenConnection()
        Dim _objTable As New DataTable()
        _adapter = New SqlDataAdapter()
        Dim _sqlParameter As New SqlParameter()
        _command.CommandType = CommandType.Text
        _command.CommandText = _procedureName
        If _command.Parameters.Count > 0 Then
            _command.Parameters.Clear()
        End If
        _adapter.SelectCommand = _command
        _adapter.Fill(_objTable)
        Me.CloseConnection()
        Return _objTable
    End Function
    Public Function GetData(_procedureName As String, _Parameters As List(Of SqlParameter)) As DataTable
        Me.OpenConnection()
        Dim _objTable As New DataTable()
        _adapter = New SqlDataAdapter()
        Dim _sqlParameter As New SqlParameter()
        _command.CommandType = CommandType.Text
        _command.CommandText = _procedureName
        If _command.Parameters.Count > 0 Then
            _command.Parameters.Clear()
        End If
        _adapter.SelectCommand = _command
        For Each LoopVar_Param As SqlParameter In _Parameters
            _sqlParameter = LoopVar_Param
            _command.Parameters.Add(_sqlParameter)
        Next
        _adapter.Fill(_objTable)
        Me.CloseConnection()
        Return _objTable
    End Function
End Class
