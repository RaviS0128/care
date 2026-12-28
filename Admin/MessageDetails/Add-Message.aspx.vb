Imports System.Data
Imports System.Data.SqlClient
Partial Class Admin_MessageDetails_Add_Message
    Inherits System.Web.UI.Page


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
                    ' If obj.Validate_DeleteMessage(Request.QueryString("DL")) = True Then
                    obj.FireQuery("Delete from MessageMst where MID=" & Request.QueryString("Delete"))
                    'Else
                    '    LblMsg.Text = "Message  is being used"
                    'End If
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

            Dreader = obj.FatchDataFromTable("Select * from MessageMst Where MID=" & Id)
            Lblid.Text = ""
            While Dreader.Read()

                If IsDBNull(Dreader("MessageTitle")) = False Then
                    TXTMsgTitle.Text = Dreader("MessageTitle")
                End If
                If IsDBNull(Dreader("MID")) = False Then
                    Lblid.Text = Dreader("MID")
                End If
                If IsDBNull(Dreader("Subject")) = False Then
                    TXTSubject.Text = Dreader("Subject")
                End If
                If IsDBNull(Dreader("Message")) = False Then
                    txtmsg.Text = Dreader("Message")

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
            IDSett = objBlogCodes.GetMessage(Application("AtiveYrID"))

            '  cnt = IDSett.Tables(0).Rows.Count
            Dim DView As DataView
            DView = New DataView(IDSett.Tables(0))
            Dim PDSource As New PagedDataSource()
            PDSource.DataSource = DView
            PDSource.AllowPaging = True
            PDSource.PageSize = 100
            'PDSource.CurrentPageIndex = Pg
            objBlogCodes.CloseConnection()
            Repeater1.DataSource = PDSource
            Repeater1.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnsave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsave.Click
        SaveToTable()
        clear()
    End Sub

    Public Sub SaveToTable()
        Try

            Dim obj As New clsCommon()
            Dim StrInsert As String

            Dim Aid As Integer
            Dim Active, T, P, S As Integer

            'If Chkactive.Checked = True Then
            '    Active = 1
            'Else
            '    Active = 0
            'End If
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

            If Application("Mode") = 0 Then

                LblMsg.Text = ""
                Aid = obj.GetMaxID("MessageMst", "MID")
                Lblid.Text = Aid
                StrInsert = "insert into MessageMst(MID, MessageTitle, Subject, Message, forStudents, ForTeachers, Parents)" & _
               " Values(" & Aid & ",'" & obj.ClearUpperQMark(TXTMsgTitle.Text) & "','" & obj.ClearUpperQMark(TXTSubject.Text) & "','" & obj.ClearUpperQMark(txtmsg.Text) & "'," & S & "," & T & "," & P & ")"


            ElseIf Application("Mode") = 1 Then
                If Lblid.Text = "" Then
                    LblMsg.Text = "Nothing to Change"
                    Exit Sub
                End If
                StrInsert = "update MessageMst set MessageTitle='" & obj.ClearUpperQMark(TXTMsgTitle.Text) & "',Subject='" & obj.ClearUpperQMark(TXTSubject.Text) & "',Message='" & obj.ClearUpperQMark(txtmsg.Text) & "', forStudents=" & S & ", ForTeachers=" & T & ",Parents=" & P
                StrInsert = StrInsert + " Where MID=" & Val(Lblid.Text)

            End If
            Try
                obj.FireQuery(StrInsert)
            Catch ex As Exception
                LblMsg.Text = ex.ToString
            End Try
            Response.Redirect("Add-Message.aspx")

        Catch ex As Exception

        End Try
    End Sub
    Public Function GetLength(ByVal str As String) As Integer
        GetLength = str.Length
    End Function
    Public Sub clear()
        Try

            txtmsg.Text = ""
            TXTMsgTitle.Text = ""
            TXTSubject.Text = ""

        Catch ex As Exception

        End Try
    End Sub

End Class
