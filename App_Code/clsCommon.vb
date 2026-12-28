Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient

Public Class clsCommon
    '  member declaration
    Private connString As String
    Private Con As SqlConnection
    Dim Dreader As System.Data.SqlClient.SqlDataReader
    Dim cmd As SqlCommand
    Dim selectCmd As String
    Dim Adapter As SqlDataAdapter
    Dim ds As DataSet

    Public Sub New()

        connString = System.Web.Configuration.WebConfigurationManager.ConnectionStrings("netcare").ToString()
        Con = New SqlConnection(connString)
        Try
            Con.Open()
        Catch ex As Exception
        End Try
        
    End Sub

    Public Sub CloseConnection()
        Con.Close()
        Con.Dispose()
    End Sub
    Public Function GetDataFromTable_1(ByVal str As String) As Data.DataTable
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataTable
        selectCmd = str
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetDataFromTable_1 = ds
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
    Public Function RemoveUpperQMark(ByVal Str As String) As String
        Dim temp As String = ""
        For m As Integer = 1 To Str.Length
            If Mid(Str, m, 1) <> Chr(39) Then
                temp = temp & Mid(Str, m, 1)
            Else
                'temp = temp & Chr(39) & Chr(39)
            End If
        Next
        RemoveUpperQMark = temp
    End Function
    Public Function GetDataFieldTable(ByVal Query As String, ByVal FieldName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = Query
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetDataFieldTable = ds.Tables(0).Rows(0)(FieldName).ToString()
        Else
            GetDataFieldTable = " "
        End If
        'GetDataFieldTable = ds
    End Function
    Public Sub GetDataInDropDown(ByRef Lst As DropDownList, ByVal Query As String, ByVal FldTxt As String, ByVal FldVal As String)
        cmd = New System.Data.SqlClient.SqlCommand(Query, Con)
        Dim i As Integer
        Dreader = cmd.ExecuteReader()
        Lst.Items.Clear()
        Lst.Items.Add("")
        Lst.Items(0).Value = ""
        Lst.Items(0).Text = "Select"
        i = 1
        While Dreader.Read
            If IsDBNull(Dreader(FldVal)) = False Then
                Lst.Items.Add("")
                Lst.Items(i).Value = Dreader(FldVal)
                Lst.Items(i).Text = Dreader(FldTxt)
                i = i + 1
            End If

        End While
        Dreader.Close()
        Dreader = Nothing
        cmd = Nothing
    End Sub
    Public Sub GetDataInDropDown_label(ByRef Lst As DropDownList, ByVal Query As String, ByVal FldTxt As String, ByVal FldVal As String, ByVal LABEL As String)
        cmd = New System.Data.SqlClient.SqlCommand(Query, Con)
        Dim i As Integer
        Dreader = cmd.ExecuteReader()
        Lst.Items.Clear()
        Lst.Items.Add("")
        Lst.Items(0).Value = ""
        Lst.Items(0).Text = LABEL
        i = 1
        While Dreader.Read
            If IsDBNull(Dreader(FldVal)) = False Then
                Lst.Items.Add("")
                Lst.Items(i).Value = Dreader(FldVal)
                Lst.Items(i).Text = Dreader(FldTxt)
                i = i + 1
            End If
        End While
        Dreader.Close()
        Dreader = Nothing
        cmd = Nothing
    End Sub
    Public Function GetSchool(ByVal Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select * From SchoolDetails where SchoolId=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSchool = ds

    End Function

    '*    Acadmic year */


    Public Function GetAllAcadmicYear() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from AcadmicYear order by YrID"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllAcadmicYear = ds
    End Function

    Public Function GetAcadmicYear(ByVal Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from AcadmicYear where YrID=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAcadmicYear = ds
    End Function

    Public Function Validate_DeleteAcadmicYear(ByVal YrId As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from StudentDetails where YrID=" & YrId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteAcadmicYear = False
        Else
            Validate_DeleteAcadmicYear = True
        End If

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

    Public Function FatchDataFromTable(ByVal Query As String) As SqlDataReader
        cmd = New System.Data.SqlClient.SqlCommand(Query, Con)
        Dreader = cmd.ExecuteReader()
        FatchDataFromTable = Dreader
        cmd = Nothing
    End Function
    'Public Function GetMaxID(ByVal Query As String) As Integer
    '    Dim Maxid As Integer

    '    cmd = New System.Data.SqlClient.SqlCommand(Query, Con)

    '    Dreader = cmd.ExecuteReader()
    '    Maxid = 0
    '    While Dreader.Read
    '        Maxid = IIf(IsDBNull(Dreader(0)) = False, Dreader(0), 0)
    '    End While
    '    Dreader.Close()
    '    Dreader = Nothing
    '    cmd = Nothing
    '    GetMaxID = Maxid + 1

    'End Function
    '
    '          Classs 
    '

    Public Function GetClass(ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,(Class_Name +' '+ Section)as ClassName from class where YrID=" & YrId & " order by slno"


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetClass = ds
    End Function

    Public Function Validate_DeleteClass(ByVal Id As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from StudentDetails where StClass=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteClass = False
        Else
            Validate_DeleteClass = True
        End If

    End Function

    '
    '        Student 
    '

    Public Function GetStudents(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If ClassId = 0 Then
            selectCmd = " SELECT  StudentDetails.*,  "
            selectCmd += "Class.Class_Name + ' ' + Class.Section AS Class,ROW_NUMBER() OVER (ORDER BY StudentDetails.StClass,StudentDetails.StName,StudentDetails.RollNo) AS rowNo   "
            selectCmd += "FROM StudentDetails INNER JOIN "
            selectCmd += " Class ON StudentDetails.YrId = Class.YrId AND StudentDetails.StClass = Class.CLassID and StudentDetails.YrId=" & Yrid
        Else
            selectCmd = " SELECT StudentDetails.*, "
            selectCmd += "Class.Class_Name + ' ' + Class.Section AS Class,ROW_NUMBER() OVER (ORDER BY StudentDetails.StClass,StudentDetails.StName,StudentDetails.RollNo) AS rowNo   "
            selectCmd += "FROM StudentDetails INNER JOIN "
            selectCmd += " Class ON StudentDetails.YrId = Class.YrId AND StudentDetails.StClass = Class.CLassID and StudentDetails.YrId=" & Yrid & " and StudentDetails.StClass =" & ClassId

        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudents = ds
    End Function
    Public Function GetStudentsOfclass(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If ClassId > 0 Then
            selectCmd = " SELECT Class.CLassID, StudentDetails.YrId, StudentDetails.StID, StudentDetails.AdmissionNo, StudentDetails.StName, "
            selectCmd += "StudentDetails.StDOB, StudentDetails.StDOAd, StudentDetails.StAddrres, StudentDetails.StContact, StudentDetails.FatherName, "
            selectCmd += "StudentDetails.FatherDesignation, StudentDetails.FatherPhone, StudentDetails.MotherName, StudentDetails.MotherDesignation, "
            selectCmd += "StudentDetails.MotherPhone, StudentDetails.ContactPerson, StudentDetails.ContactMob, StudentDetails.ContactEmail, "
            selectCmd += "StudentDetails.Photo, StudentDetails.BloodGroup, StudentDetails.Relegion, StudentDetails.Nationality, "
            selectCmd += "StudentDetails.MedicalHistory, StudentDetails.Gender, StudentDetails.StClass, StudentDetails.RollNo, StudentDetails.House, "
            selectCmd += "Class.Class_Name + ' ' + Class.Section AS Class,ROW_NUMBER() OVER (ORDER BY StudentDetails.StClass,StudentDetails.RollNo,StudentDetails.StName) AS rowNo,Transport, Sibling, DateOfanniversary, StudentDetails.isdnd "
            selectCmd += "FROM StudentDetails INNER JOIN "
            selectCmd += " Class ON StudentDetails.YrId = Class.YrId AND StudentDetails.StClass = Class.CLassID and StudentDetails.YrId=" & Yrid & " and StudentDetails.Active=1 and StudentDetails.StClass=" & ClassId
        Else
            selectCmd = " SELECT Class.CLassID, StudentDetails.YrId, StudentDetails.StID, StudentDetails.AdmissionNo, StudentDetails.StName, "
            selectCmd += "StudentDetails.StDOB, StudentDetails.StDOAd, StudentDetails.StAddrres, StudentDetails.StContact, StudentDetails.FatherName, "
            selectCmd += "StudentDetails.FatherDesignation, StudentDetails.FatherPhone, StudentDetails.MotherName, StudentDetails.MotherDesignation, "
            selectCmd += "StudentDetails.MotherPhone, StudentDetails.ContactPerson, StudentDetails.ContactMob, StudentDetails.ContactEmail, "
            selectCmd += "StudentDetails.Photo, StudentDetails.BloodGroup, StudentDetails.Relegion, StudentDetails.Nationality, "
            selectCmd += "StudentDetails.MedicalHistory, StudentDetails.Gender, StudentDetails.StClass, StudentDetails.RollNo, StudentDetails.House, "
            selectCmd += "Class.Class_Name + ' ' + Class.Section AS Class,ROW_NUMBER() OVER (ORDER BY StudentDetails.StClass,StudentDetails.RollNo,StudentDetails.StName) AS rowNo,Transport, Sibling, DateOfanniversary , StudentDetails.isdnd   "
            selectCmd += "FROM StudentDetails INNER JOIN "
            selectCmd += " Class ON StudentDetails.YrId = Class.YrId AND StudentDetails.StClass = Class.CLassID and StudentDetails.Active=1 and StudentDetails.YrId=" & Yrid

        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudentsOfclass = ds
    End Function
    Public Function GetStudentsOfclass_UsingTransport(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT * from ViewStudentMstClass  where YrId=" & Yrid & " and Active=1 and Transport=1 and StClass=" & ClassId
        cmd = New SqlCommand(selectCmd, Con)
            Adapter.SelectCommand = cmd
            Adapter.Fill(ds)
        GetStudentsOfclass_UsingTransport = ds
    End Function
    Public Function Validate_DeleteStudent(ByVal Id As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Attendence where StId=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteStudent = False
        Else
            Validate_DeleteStudent = True
        End If
    End Function

    Public Sub GetStudentsAndInsertattandence(ByVal Yrid As Integer, ByVal ClassID As String, ByVal Dt As Date)
        Dim cmd As SqlCommand
        Dim selectCmd, InsertSt As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim i As Integer
        selectCmd = "SELECT Class.CLassID, StudentDetails.YrId, StudentDetails.StID, StudentDetails.AdmissionNo, StudentDetails.StName, "
        selectCmd += "StudentDetails.StDOB, StudentDetails.StDOAd, StudentDetails.StAddrres, StudentDetails.StContact, StudentDetails.FatherName, "
        selectCmd += "StudentDetails.FatherDesignation, StudentDetails.FatherPhone, StudentDetails.MotherName, StudentDetails.MotherDesignation, "
        selectCmd += "StudentDetails.MotherPhone, StudentDetails.ContactPerson, StudentDetails.ContactMob, StudentDetails.ContactEmail, "
        selectCmd += "StudentDetails.Photo, StudentDetails.BloodGroup, StudentDetails.Relegion, StudentDetails.Nationality, "
        selectCmd += "StudentDetails.MedicalHistory, StudentDetails.Gender, StudentDetails.StClass, StudentDetails.RollNo, StudentDetails.House, "
        selectCmd += "Class.Class_Name + ' ' + Class.Section AS Class "
        selectCmd += "FROM StudentDetails INNER JOIN "
        selectCmd += " Class ON StudentDetails.YrId = Class.YrId AND StudentDetails.StClass = Class.CLassID and StudentDetails.YrId=" & Yrid & " and StudentDetails.active=1 and Class.CLassID=" & ClassID & " Order by StudentDetails.RollNo,StudentDetails.StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        For i = 0 To ds.Tables(0).Rows.Count - 1
            InsertSt = "insert into Attendence(  YrId, ClassID, StId, Date, Attandence) " & _
                       " Values(" & ds.Tables(0).Rows(i)("YrId") & "," & ds.Tables(0).Rows(i)("CLassID") & "," & ds.Tables(0).Rows(i)("StID") & ",'" & Dt & "',1)"
            FireQuery(InsertSt)
        Next
    End Sub








    'Public Function GetAttandence(ByVal Yrid As Integer, ByVal ClassID As String, ByVal dt As Date) As Data.DataSet
    '    Dim cmd As SqlCommand
    '    Dim selectCmd As String
    '    Dim Adapter As New SqlDataAdapter
    '    Dim ds As New DataSet
    '    selectCmd = "SELECT Class, RollNo, StName,FatherName, dbo.GetAttOfDay(StID, '" & dt & "') AS Attandence,ViewStudentMstClass.StID,StClass FROM ViewStudentMstClass WHERE (StClass = " & ClassID & " and active=1 and yrid=" & Yrid & "  ) ORDER BY RollNo, StName "
    '    cmd = New SqlCommand(selectCmd, Con)
    '    Adapter.SelectCommand = cmd
    '    Adapter.Fill(ds)
    '    GetAttandence = ds
    'End Function
    '
    '
    ' Message
    '
    Public Function GetAttandence(ByVal Yrid As Integer, ByVal ClassID As String, ByVal dt As Date) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT Class.Class_Name + ' ' + Class.Section AS Class, StudentDetails.RollNo, StudentDetails.StName, StudentDetails.FatherName,Attendence.Attandence,"
        selectCmd += " StudentDetails.StID, StudentDetails.StClass FROM Attendence INNER JOIN"
        selectCmd += " StudentDetails ON Attendence.YrId = StudentDetails.YrId AND Attendence.ClassID = StudentDetails.StClass and Attendence.StId = StudentDetails.StID INNER JOIN"
        selectCmd += " Class ON StudentDetails.StClass = Class.CLassID AND dbo.StudentDetails.YrId = dbo.Class.YrId where Attendence.YrId=" & Yrid & " and Attendence.ClassID=" & ClassID & " and Attendence.Date='" & dt & "' order by StudentDetails.RollNo, StudentDetails.StName"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAttandence = ds
    End Function
    Public Function GetMessage(ByVal Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY MessageTitle) AS rowNo from MessageMst"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessage = ds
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
    Public Function Validate_DeleteMessage(ByVal Id As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from MessageLog where MId=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteMessage = False
        Else
            Validate_DeleteMessage = True
        End If

    End Function
    '
    '
    ' Sender
    '
    Public Function GetSender() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY name) AS rowNo from Teachers"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSender = ds
    End Function
    Public Function GetFacilitator() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY Slno) AS rowNo from Facilitator"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetFacilitator = ds
    End Function
    Public Function Validate_DeleteSender(ByVal Id As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Subject_Class_Teacher_Relation where TeacherId=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteSender = False
        Else
            Validate_DeleteSender = True
        End If

    End Function
    Public Function GetMessagetxt(ByVal Id As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from MessageMst where MID=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessagetxt = ds.Tables(0).Rows(0)("Message").ToString()
    End Function


    Public Function GetSentMessage(ByVal MessageId As Integer, ByVal SentDate As Date, ByVal Sentby As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim st As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        If SentDate = "01/01/1900" And MessageId = 0 And Sentby = 0 Then
            selectCmd = " SELECT * from SentMsgDetails"
        ElseIf SentDate = "01/01/1900" And MessageId = 0 And Sentby <> 0 Then
            selectCmd = " SELECT * from SentMsgDetails where SId=" & Sentby

        ElseIf SentDate = "01/01/1900" And MessageId <> 0 And Sentby = 0 Then
            selectCmd = " SELECT * from SentMsgDetails where MId=" & MessageId & ""

        ElseIf SentDate = "01/01/1900" And MessageId <> 0 And Sentby <> 0 Then
            selectCmd = " SELECT * from SentMsgDetails where SId=" & Sentby & " and MId=" & MessageId & ""
        ElseIf SentDate <> "01/01/1900" And MessageId = 0 And Sentby = 0 Then
            selectCmd = " SELECT * from SentMsgDetails where SentDate='" & SentDate & "'"
        ElseIf SentDate <> "01/01/1900" And MessageId = 0 And Sentby <> 0 Then
            selectCmd = " SELECT * from SentMsgDetails where SentDate='" & SentDate & "' and SId=" & Sentby & ""
        ElseIf SentDate <> "01/01/1900" And MessageId <> 0 And Sentby = 0 Then
            selectCmd = " SELECT * from SentMsgDetails where SentDate='" & SentDate & "' and MId=" & MessageId & ""
        ElseIf SentDate <> "01/01/1900" And MessageId <> 0 And Sentby = 0 Then
            selectCmd = " SELECT * from SentMsgDetails where SentDate='" & SentDate & "' and SId=" & Sentby & " and MId=" & MessageId & ""

        End If




        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSentMessage = ds
    End Function


    '
    ' **************************** Subject 
    '
    '
    Public Function GetSubjects() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY SubjectName) AS rowNo  from Subjects "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSubjects = ds
    End Function
    Public Function GetMainSubjects() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY SubjectName) AS rowNo  from SubjectsMain "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMainSubjects = ds
    End Function
    Public Function Validate_DeleteSubject(ByVal Id As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from SubjectRelateClass where SubjectId=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteSubject = False
        Else
            Validate_DeleteSubject = True
        End If

    End Function

    ' 
    '  Subject assign to class
    '  

    '
    Public Function GetAssignedSubjects(ByVal ClassId As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT Subjects.SLNO, Subjects.SubjectName,SubjectRelateClass.Yrid,SubjectRelateClass.SubjectId,SubjectRelateClass.ClassId FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where SubjectRelateClass.ClassId=" & ClassId & " and SubjectRelateClass.Yrid =" & Yrid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignedSubjects = ds
    End Function
    Public Function GetAssignedSubjectsTT(ByVal ClassId As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * from CLASS_SUBJECT_TT where Classid=" & ClassId & " Order by Slno"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignedSubjectsTT = ds
    End Function

    Public Function GetRelatedSubjects_T_Class1(ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT Subject_Class_Teacher_Relation.RelationID, Subject_Class_Teacher_Relation.Yrid, Subject_Class_Teacher_Relation.SubjectId, " & _
                    " Subject_Class_Teacher_Relation.ClassId, Class.Class_Name + '-' + Class.Section AS Class, Subjects.SubjectName, dbo.Subject_Class_Teacher_Relation.TeacherId, Teachers.Name" & _
                    " FROM  Subject_Class_Teacher_Relation INNER JOIN" & _
                    " Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId INNER JOIN" & _
                    " Class ON Subject_Class_Teacher_Relation.ClassId = Class.CLassID INNER JOIN Teachers ON Subject_Class_Teacher_Relation.TeacherId = Teachers.SId" & _
                    " where Subject_Class_Teacher_Relation.Yrid=" & Yrid

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetRelatedSubjects_T_Class1 = ds
    End Function
    Public Function GetRelatedSubjects_T_Class2(ByVal Yrid As Integer, ByVal Tid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = "SELECT Subject_Class_Teacher_Relation.RelationID, Subject_Class_Teacher_Relation.Yrid, Subject_Class_Teacher_Relation.SubjectId, " & _
                    " Subject_Class_Teacher_Relation.ClassId, Class.Class_Name + '-' + Class.Section AS Class, Subjects.SubjectName, dbo.Subject_Class_Teacher_Relation.TeacherId, Teachers.Name" & _
                    " FROM  Subject_Class_Teacher_Relation INNER JOIN" & _
                    " Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId INNER JOIN" & _
                    " Class ON Subject_Class_Teacher_Relation.ClassId = Class.CLassID INNER JOIN Teachers ON Subject_Class_Teacher_Relation.TeacherId = Teachers.SId" & _
                    " where Subject_Class_Teacher_Relation.Yrid=" & Yrid & " and dbo.Subject_Class_Teacher_Relation.TeacherId =" & Tid

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetRelatedSubjects_T_Class2 = ds
    End Function
    Public Function GetRelatedSubjects_T_Class3(ByVal Yrid As Integer, ByVal Tid As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = "SELECT Subject_Class_Teacher_Relation.RelationID, Subject_Class_Teacher_Relation.Yrid, Subject_Class_Teacher_Relation.SubjectId, " & _
                    " Subject_Class_Teacher_Relation.ClassId, Class.Class_Name + '-' + Class.Section AS Class, Subjects.SubjectName, dbo.Subject_Class_Teacher_Relation.TeacherId, Teachers.Name" & _
                    " FROM  Subject_Class_Teacher_Relation INNER JOIN" & _
                    " Subjects ON Subject_Class_Teacher_Relation.SubjectId = Subjects.SubjectId INNER JOIN" & _
                    " Class ON Subject_Class_Teacher_Relation.ClassId = Class.CLassID INNER JOIN Teachers ON Subject_Class_Teacher_Relation.TeacherId = Teachers.SId" & _
                    " where Subject_Class_Teacher_Relation.Yrid=" & Yrid & " and dbo.Subject_Class_Teacher_Relation.TeacherId =" & Tid & " and Subject_Class_Teacher_Relation.ClassId =" & ClassId

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetRelatedSubjects_T_Class3 = ds
    End Function
    Public Function GetTotalPeriods() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  No_periods,RecessPeriod from SchoolDetails "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            GetTotalPeriods = ds.Tables(0).Rows(0)("No_periods").ToString()
        Catch ex As Exception
            GetTotalPeriods = 0
        End Try
    End Function
    Public Function GetTotalPeriodsInClass(ByVal ClassID As Integer, ByVal Yrid As Integer) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  No_periods from Class where Yrid=" & YrID & " and ClassId=" & ClassID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            GetTotalPeriodsInClass = ds.Tables(0).Rows(0)("No_periods").ToString()
        Catch ex As Exception
            GetTotalPeriodsInClass = 0
        End Try
    End Function
    Public Function GetRecessPeriods() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  No_periods,RecessPeriod from SchoolDetails "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            GetRecessPeriods = ds.Tables(0).Rows(0)("RecessPeriod").ToString()
        Catch ex As Exception
            GetRecessPeriods = 4
        End Try
    End Function
    Public Function GetRecessPeriodsInClass(ByVal ClassID As Integer, ByVal Yrid As Integer) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  RecessPeriod from Class where Yrid=" & Yrid & " and ClassId=" & ClassID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            GetRecessPeriodsInClass = ds.Tables(0).Rows(0)("RecessPeriod").ToString()
        Catch ex As Exception
            GetRecessPeriodsInClass = 0
        End Try
    End Function
    'Public Sub CreateTibleTableForClass(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer)
    '    Dim i, j As Integer

    '    lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
    '    For i = 0 To 6
    '        lbl.Text += " <tr>"
    '        For j = 0 To TotalPeriods
    '            ' i =1 means the header row
    '            If i = 0 Then
    '                If j = 0 Then
    '                    lbl.Text += "<td>" & "</td>"


    '                Else
    '                    lbl.Text += "<td>" & j & "</td>"

    '                End If
    '            Else
    '                If j = 0 Then
    '                    lbl.Text += "<td>" & GetDay(i) & "</td>"
    '                Else
    '                    'call funtion
    '                    'j = period
    '                    'i = day
    '                    lbl.Text += "<td><b>" & GetSubjectOFTimetable(classid, i, j) & " </b><br>" & GetTIDOFTimetable(classid, i, j) & "</td>"
    '                End If

    '            End If
    '        Next

    '        lbl.Text += " </tr>"
    '    Next
    '    lbl.Text += " </table>"
    'End Sub

    'for day hozontal and periods vertical
    'Public Sub CreateTibleTableForClass(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer)
    '    Dim I, J As Integer

    '    lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
    '    For I = 0 To TotalPeriods
    '        If I = RecessP Then
    '            lbl.Text += " <tr>"
    '            lbl.Text += " <td colspan='7' valign='top' > <center> <img src='\StdImages\lunch.jpg' /> </center> "
    '            lbl.Text += " </td>"
    '            lbl.Text += " </tr>"
    '        End If
    '        lbl.Text += " <tr>"
    '        For J = 0 To 6
    '            ' i =1 means the header row
    '            If I = 0 Then
    '                If J = 0 Then
    '                    lbl.Text += "<td>" & "" & "</td>"
    '                Else
    '                    lbl.Text += "<td style='text-align: center;valign=top'><b>" & GetDay(J) & "</b></td>"

    '                End If
    '            Else
    '                If J = 0 Then
    '                    lbl.Text += "<td style='text-align: center;' valign=top><b>" & I & "</b></td>"
    '                Else
    '                    'call funtion
    '                    'j = period
    '                    'i = day
    '                    lbl.Text += "<td style='text-align: center;' valign=top>" & GetSubjectImage(classid, J, I) & "<br>" & GetSubject_OF_Time_table(classid, J, I) & "<br>" & Get_Delete_link(classid, J, I) & "</td>"
    '                End If
    '            End If
    '        Next

    '        lbl.Text += " </tr>"
    '    Next
    '    lbl.Text += " </table>"
    'End Sub

    Public Sub CreateTimeTableForClass_VarticalDays(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal WrkDays As Integer, ByVal YrId As Integer)
        Dim I, J As Integer

        lbl.Text = "<table cellpadding='5' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        For I = 0 To WrkDays
            lbl.Text += " <tr>"
            For J = 0 To TotalPeriods
                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td style='background:#C0C0C0;'>" & "" & "</td>"
                    Else
                        If J = RecessP Then
                            lbl.Text += "<td rowspan = '" & WrkDays + 1 & "'> Break</td>"
                        End If
                        lbl.Text += "<td style='text-align: center;background:#E0E0E0; valign=top'><b>" & J & "</b></td>"

                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='text-align: center;background:#E0E0E0;' valign=top><b>" & GetDay(I) & "</b></td>"
                    Else
                        lbl.Text += "<td style='text-align: center;' valign=top><span style='color:#497911;'><b>" & GetSubject_OF_Time_table(classid, I, J, YrId) & "</b></span><br><span style='color:#272727;'><b>" & GetTeacher_OF_Time_table(classid, I, J, YrId) & "</b></span><br>" & Get_Delete_link(classid, I, J, YrId) & "</td>"

                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
    End Sub
    Public Sub CreateTimeTableForClass_VarticalDays_ST(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal Yrid As Integer)
        Dim I, J As Integer

        lbl.Text = "<table cellpadding='5' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        For I = 0 To 6
           
            lbl.Text += " <tr valign='middle'>"
            For J = 0 To TotalPeriods
                ' i =1 means the header row
                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td style='background-color:#fff'>" & "" & "</td>"
                    Else
                        If J = RecessP Then
                            lbl.Text += "<td rowspan = '8'> LUNCH</td>"
                        End If
                        lbl.Text += "<td style='background-color:#fff; text-align: center;' valign=middle><b>" & J & "</b></td>"
                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='background-color:#fff; text-align: center;' valign=middle><b>" & GetDay(I) & "</b></td>"
                    Else
                        'call funtion
                        'j = period
                        'i = day
                        'lbl.Text += "<td style='text-align: center;' valign=top>" & GetSubjectImage(classid, I, J) & "<br>" & GetSubject_OF_Time_table(classid, I, J) & "<br>" & Get_Delete_link(classid, I, J) & "</td>"
                        lbl.Text += "<td style='text-align: center;' valign=middle> <span style='color:#272727;'><b>" & GetSubject_OF_Time_table(classid, I, J, Yrid) & "</b></span><br><span style='color:#497911;'><b>" & GetTeacher_OF_Time_table(classid, I, J, Yrid) & "</b></span></td>"

                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
    End Sub
    Public Sub CreateTimeTableForClass_VarticalDays_ST_OneTeacher(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal teachername As String, ByVal YrId As Integer)
        Dim I, J As Integer
        Dim Tnm As String
        lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0; float:left; border-collapse: collapse;'>"
        For I = 0 To 6

            lbl.Text += " <tr>"
            For J = 0 To TotalPeriods
                ' i =1 means the header row
                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td >" & "" & "</td>"
                    Else
                        If J = RecessP Then
                            lbl.Text += "<td rowspan = '8'>LUNCH</td>"
                        End If
                        lbl.Text += "<td style='text-align: center;'valign=top ><b>" & J & "</b></td>"
                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='text-align: center;' valign=top><b>" & GetDay(I) & "</b></td>"
                    Else
                        Tnm = GetTeacher_OF_Time_table(classid, I, J, YrId)
                        If Tnm = teachername Then
                            lbl.Text += "<td style='text-align: center;height: 60px;' valign=top> <span style='color:#61A4CF;'><b>" & GetSubject_OF_Time_table(classid, I, J, YrId) & "</b></span><br><span style='color:#F8C335;'><b></b></span></td>"
                        Else
                            lbl.Text += "<td style='text-align: center;height: 60px;' valign=top>" & GetSubject_OF_Time_table(classid, I, J, YrId) & "<span style='color:#F8C335;'> </span></td>"
                        End If

                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
    End Sub
    Public Function CreateTimeTableTeacher_VT(ByVal TeacherID As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal WKD As Integer, ByVal Yrid As Integer) As Integer
        Dim I, J, MyP As Integer
        Dim Mystr As String
        MyP = 0
        lbl.Text = "<table cellpadding='5' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        For I = 0 To WKD

            lbl.Text += " <tr>"
            For J = 0 To TotalPeriods
                ' i =1 means the header row



                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td style='background-color:silver'>" & "" & "</td>"
                    Else
                        If J = RecessP Then
                            lbl.Text += "<td rowspan = '" & WKD + 1 & "'> LUNCH</td>"
                        End If
                        lbl.Text += "<td style=' text-align: center;valign=middle'><b>" & J & "</b></td>"

                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='text-align: center;' valign=middle><b>" & GetDay(I) & "</b></td>"
                    Else
                        Mystr = GetSubject_OF_Time_table_fromTeacher(TeacherID, I, J, Yrid)
                        If UCase(Mystr) <> UCase("Free") Then
                            MyP = MyP + 1
                        End If
                        lbl.Text += "<td style='text-align: center;' valign=middle>" & Mystr & "</td>"

                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
        CreateTimeTableTeacher_VT = MyP
    End Function





    Public Sub CreateTimeTableForStudent(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal YrId As Integer)
        Dim I, J As Integer

        lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        For I = 0 To TotalPeriods
            If I = RecessP Then
                lbl.Text += " <tr>"
                lbl.Text += " <td colspan='7' valign='top' > <center> <img src='\StdImages\lunch.jpg' /> </center> "
                lbl.Text += " </td>"
                lbl.Text += " </tr>"
            End If
            lbl.Text += " <tr>"
            For J = 0 To 6
                ' i =1 means the header row
                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td>" & "" & "</td>"
                    Else
                        lbl.Text += "<td style='text-align: center;valign=top'><b>" & GetDay(J) & "</b></td>"

                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='text-align: center;' valign=top><b>" & I & "</b></td>"
                    Else
                        'call funtion
                        'j = period
                        'i = day
                        lbl.Text += "<td style='text-align: center;' valign=top>" & GetSubjectImage(classid, J, I) & "<br>" & GetSubject_OF_Time_table(classid, J, I, YrId) & "</td>"
                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
    End Sub

    Public Sub CreateTimeTableForStudentNoImage(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal YrId As Integer)
        Dim I, J As Integer

        lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        For I = 0 To TotalPeriods
            If I = RecessP Then
                lbl.Text += " <tr>"
                lbl.Text += " <td colspan='7' valign='top' > <center> <img src='\StdImages\lunch.jpg' /> </center> "
                lbl.Text += " </td>"
                lbl.Text += " </tr>"
            End If
            lbl.Text += " <tr>"
            For J = 0 To 6
                ' i =1 means the header row
                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td>" & "" & "</td>"
                    Else
                        lbl.Text += "<td style='text-align: center;valign=top'><b>" & GetDay(J) & "</b></td>"

                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='text-align: center;' valign=top><b>" & I & "</b></td>"
                    Else
                        'call funtion
                        'j = period
                        'i = day
                        lbl.Text += "<td style='text-align: center;' valign=top>" & GetSubject_OF_Time_table(classid, J, I, YrId) & "</td>"
                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
    End Sub

    Public Sub CreateTableForStudent_Teacher(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal Yrid As Integer)
        Dim I, J As Integer

        lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        For I = 0 To TotalPeriods
            If I = RecessP Then
                lbl.Text += " <tr>"
                lbl.Text += " <td colspan='7' valign='top' > <center> <img src='\StdImages\lunch.jpg' /> </center> "
                lbl.Text += " </td>"
                lbl.Text += " </tr>"
            End If
            lbl.Text += " <tr>"
            For J = 0 To 6
                ' i =1 means the header row
                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td>" & "" & "</td>"
                    Else
                        lbl.Text += "<td style='text-align: center;valign=top'><b>" & GetDay(J) & "</b></td>"

                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='text-align: center;' valign=top><b>" & I & "</b></td>"
                    Else
                        'call funtion
                        'j = period
                        'i = day
                        lbl.Text += "<td style='text-align: center;' valign=top>" & GetTeacherImage(classid, J, I) & "<br>" & GetTeacher_OF_Time_table(classid, J, I, Yrid) & "</td>"
                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
    End Sub
    Public Sub CreateTableForStudent_Teacher_NoImage(ByVal classid As Integer, ByRef lbl As Label, ByVal TotalPeriods As Integer, ByVal RecessP As Integer, ByVal Yrid As Integer)
        Dim I, J As Integer

        lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        For I = 0 To TotalPeriods
            If I = RecessP Then
                lbl.Text += " <tr>"
                lbl.Text += " <td colspan='7' valign='top' > <center> <img src='\StdImages\lunch.jpg' /> </center> "
                lbl.Text += " </td>"
                lbl.Text += " </tr>"
            End If
            lbl.Text += " <tr>"
            For J = 0 To 6
                ' i =1 means the header row
                If I = 0 Then
                    If J = 0 Then
                        lbl.Text += "<td>" & "" & "</td>"
                    Else
                        lbl.Text += "<td style='text-align: center;valign=top'><b>" & GetDay(J) & "</b></td>"

                    End If
                Else
                    If J = 0 Then
                        lbl.Text += "<td style='text-align: center;' valign=top><b>" & I & "</b></td>"
                    Else
                        'call funtion
                        'j = period
                        'i = day
                        lbl.Text += "<td style='text-align: center;' valign=top>" & GetTeacher_OF_Time_table(classid, J, I, yrid) & "</td>"
                    End If
                End If
            Next

            lbl.Text += " </tr>"
        Next
        lbl.Text += " </table>"
    End Sub

    Public Function GetTeacher_OF_Time_table(ByVal classid As Integer, ByVal day As Integer, ByVal Period As Integer, ByVal YrId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim i As Integer
        Dim TeacherNm As String = ""
        selectCmd = "SELECT  * FROM  View_TimeTable " & _
                    " where ClassId=" & classid & " and Peroid=" & Period & " and Day=" & day & " and Yrid=" & YrId & "   order by SubjectID"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            For i = 0 To ds.Tables(0).Rows.Count - 1
                If IsDBNull(ds.Tables(0).Rows(i)("Name").ToString()) = False Then
                    TeacherNm = TeacherNm & " / " & ds.Tables(0).Rows(i)("Name").ToString()
                Else
                    TeacherNm = TeacherNm & " / " & "NA"
                End If
            Next
        Catch ex As Exception
            TeacherNm = " / NA"
        End Try
        GetTeacher_OF_Time_table = Mid(TeacherNm, 4)
    End Function

    Public Function GetSubject_OF_Time_table(ByVal classid As Integer, ByVal day As Integer, ByVal Period As Integer, ByVal YrId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim i As Integer
        Dim Subject As String = ""
        selectCmd = "SELECT TimeTable.ClassId, TimeTable.Peroid, TimeTable.Day, SubjectsMain.SubjectName,SubjectsMain.ShortName" & _
                    " FROM TimeTable INNER JOIN" & _
                    " SubjectsMain ON TimeTable.SubjectID = SubjectsMain.MnSubtId where " & _
                    " TimeTable.ClassId=" & classid & " and TimeTable.Peroid=" & Period & " and TimeTable.Day=" & day & " and YrId=" & YrId & "order by TimeTable.SubjectID"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            For i = 0 To ds.Tables(0).Rows.Count - 1
                If IsDBNull(ds.Tables(0).Rows(i)("ShortName").ToString()) = False Then
                    Subject = Subject & " / " & ds.Tables(0).Rows(i)("ShortName").ToString()
                Else
                    Subject = Subject & " / " & "NA"
                End If
            Next

        Catch ex As Exception
            Subject = " / NA"
        End Try
        GetSubject_OF_Time_table = Mid(Subject, 3)
    End Function


    Public Function GetSubject_OF_Time_table_fromTeacher(ByVal TeacherID As Integer, ByVal day As Integer, ByVal Period As Integer, ByVal YrId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd, Str As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim I As Integer
        selectCmd = "SELECT * from View_TimeTable where " & _
                    " TeacherID=" & TeacherID & " and Peroid=" & Period & " and Day=" & day & " and Yrid=" & YrId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        For I = 0 To ds.Tables(0).Rows.Count - 1
            If IsDBNull(ds.Tables(0).Rows(I)("SubjectName").ToString()) = False Then
                Str += "<span style='color:#497911;'><b>" & ds.Tables(0).Rows(I)("SubjectName").ToString() & "<b></span><br><span style='color:#272727;'><b>" & ds.Tables(0).Rows(I)("Class").ToString() & "</b></span><br>"
            End If
        Next
        If Str = "" Then
            GetSubject_OF_Time_table_fromTeacher = "Free"
        Else
            GetSubject_OF_Time_table_fromTeacher = Str
        End If
    End Function



    Public Function Get_Delete_link(ByVal classid As Integer, ByVal day As Integer, ByVal Period As Integer, ByVal Yrid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim i As Integer
        Dim dellnk As String = ""
        selectCmd = "SELECT TimeTable.tid, TimeTable.ClassId, TimeTable.Peroid, TimeTable.Day, SubjectsMain.SubjectName" & _
                    " FROM TimeTable INNER JOIN" & _
                    " SubjectsMain ON TimeTable.SubjectID = SubjectsMain.MnSubtId where " & _
                    " TimeTable.ClassId=" & classid & " and TimeTable.Peroid=" & Period & " and TimeTable.Day=" & day & " and TimeTable.Yrid=" & Yrid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            For i = 0 To ds.Tables(0).Rows.Count - 1
                dellnk = dellnk & " / " & "<a href='Time-Table.aspx?DT=" & ds.Tables(0).Rows(i)("tid").ToString() & "' onclick=return confirm('Are you sure you want to delete this record?')> Delete </a>"
            Next i
        Catch ex As Exception
            dellnk = ""
        End Try
        Get_Delete_link = Mid(dellnk, 3)
    End Function

    Public Function GetSubjectImage(ByVal classid As Integer, ByVal day As Integer, ByVal Period As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT SubjectsMain.SubPhoto" & _
                    " FROM TimeTable INNER JOIN" & _
                    " SubjectsMain ON TimeTable.SubjectID = SubjectsMain.MnSubtId where " & _
                    " TimeTable.ClassId=" & classid & " and TimeTable.Peroid=" & Period & " and TimeTable.Day=" & day
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            If IsDBNull(ds.Tables(0).Rows(0)("SubPhoto").ToString()) = False Then
                GetSubjectImage = "<img src='/StdImages/" & ds.Tables(0).Rows(0)("SubPhoto").ToString() & "' />"
            Else
                GetSubjectImage = " "
            End If

        Catch ex As Exception
            GetSubjectImage = ""
        End Try

    End Function

    Public Function GetTeacherImage(ByVal classid As Integer, ByVal day As Integer, ByVal Period As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT  *  FROM  ViewTimeTable " & _
                   " where ClassId=" & classid & " and Peroid=" & Period & " and Day=" & day
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            If IsDBNull(ds.Tables(0).Rows(0)("Photo").ToString()) = False Then
                GetTeacherImage = "<img src='/StdImages/" & ds.Tables(0).Rows(0)("Photo").ToString() & "' />"
            Else
                GetTeacherImage = " "
            End If

        Catch ex As Exception
            GetTeacherImage = ""
        End Try

    End Function

    Public Function GetDay(ByVal D As Integer) As String
        If D = 1 Then
            GetDay = "Mon"

        ElseIf D = 2 Then
            GetDay = "Tue"
        ElseIf D = 3 Then
            GetDay = "Wed"
        ElseIf D = 4 Then
            GetDay = "Thurs"
        ElseIf D = 5 Then
            GetDay = "Fri"
        ElseIf D = 6 Then
            GetDay = "Sat"
        ElseIf D = 7 Then
            GetDay = "Sun"
        End If
    End Function
    '
    '   Route 
    '

    Public Function GetRoute(ByVal Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY BusRouteNO) AS rowNo from BusrouteMst"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetRoute = ds
    End Function

    Public Function Validate_DeleteRoute(ByVal Id As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from BusrouteDtl where BusrouteID=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteRoute = False
        Else
            Validate_DeleteRoute = True
        End If

    End Function
    Public Function GetRoute_andStops(ByVal Id As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Id = 0 Then
            selectCmd = " SELECT BusrouteMst.BusRouteNO, BusrouteDtl.Id, BusrouteDtl.BusrouteID,BusrouteDtl.BusstopNo, BusrouteDtl.BusStopName,BusrouteDtl.arrivalTimeMorning, BusrouteDtl.arrivalTimeAfterNoon " & _
            " ,ROW_NUMBER() OVER (ORDER BY BusrouteMst.BusRouteNO,BusrouteDtl.BusstopNo) AS rowNo FROM BusrouteDtl INNER JOIN " & _
            " BusrouteMst ON BusrouteDtl.BusrouteID = BusrouteMst.BusrouteID "
        Else
            selectCmd = " SELECT BusrouteMst.BusRouteNO, BusrouteDtl.Id, BusrouteDtl.BusrouteID,BusrouteDtl.BusstopNo, BusrouteDtl.BusStopName,BusrouteDtl.arrivalTimeMorning, BusrouteDtl.arrivalTimeAfterNoon " & _
          " ,ROW_NUMBER() OVER (ORDER BY BusrouteMst.BusRouteNO,BusrouteDtl.BusstopNo) AS rowNo FROM BusrouteDtl INNER JOIN " & _
          " BusrouteMst ON BusrouteDtl.BusrouteID = BusrouteMst.BusrouteID " & _
         " where BusrouteID=" & Id
        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetRoute_andStops = ds
    End Function
    Public Function Validate_DeleteRoute_stand(ByVal Id As Integer) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Rute_Relation where BusStopId=" & Id
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count > 0 Then
            Validate_DeleteRoute_stand = False
        Else
            Validate_DeleteRoute_stand = True
        End If
    End Function

    Public Function GetAssignedRoutes(ByVal ClasId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If ClasId = 0 Then
            selectCmd = "Select  * from RouteView order by BusRouteNO,BusstopNo,CLassID"
        Else
            selectCmd = "Select  * from RouteView where CLassID=" & ClasId & "  order by BusRouteNO,BusstopNo,CLassID "
        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignedRoutes = ds
    End Function

    'Public Function GetAssignedRoutes_ForStudent(ByVal StudentID As Integer) As Data.DataSet
    '    Dim cmd As SqlCommand
    '    Dim selectCmd As String
    '    Dim Adapter As New SqlDataAdapter
    '    Dim ds As New DataSet

    '    selectCmd = "Select  * from RouteView where StID=" & StudentID

    '    cmd = New SqlCommand(selectCmd, Con)
    '    Adapter.SelectCommand = cmd
    '    Adapter.Fill(ds)
    '    GetAssignedRoutes_ForStudent = ds
    'End Function
    '
    '
    ' thought s
    '

    Public Function GetThoughts() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY thoughtId desc) AS rowNo from thought"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetThoughts = ds
    End Function
    ' assignment 
    Public Function GetAssignments(ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY Date desc) AS rowNo from AssignmentsView where YrId=" & YrId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignments = ds
    End Function
    Public Function GetAssignmentsBy_Teacher(ByVal YrId As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY Date desc) AS rowNo from AssignmentsView where YrId=" & YrId & " and assignmentby=" & TeacherID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignmentsBy_Teacher = ds
    End Function
    Public Function GetReportBy_Teacher(ByVal YrId As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY Date desc) AS rowNo from ReportsView where YrId=" & YrId & " and reportby=" & TeacherID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetReportBy_Teacher = ds
    End Function
    Public Function GetAssignments_ForCalss(ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY Date desc) AS rowNo,CONVERT(VARCHAR(11), date, 106) AS date1 from AssignmentsView where classId=" & ClassId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignments_ForCalss = ds
    End Function
    '
    ' Circulars
    '
    Public Function GetCirculars(ByVal YearId As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY Date desc) AS rowNo,CONVERT(VARCHAR(11), date, 106) AS date1 from Circulars where YrId=" & YearId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetCirculars = ds
    End Function

    Public Function GetCirculars_Active_ForStudents(ByVal YearId As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY Date desc) AS rowNo,CONVERT(VARCHAR(11), date, 106) AS date1 from Circulars where YrId=" & YearId & " and forStudents=1 and Active=1"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetCirculars_Active_ForStudents = ds
    End Function
    Public Function GetCirculars_Active_ForTeachers(ByVal YearId As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY Date desc) AS rowNo,CONVERT(VARCHAR(11), date, 106) AS date1 from Circulars where YrId=" & YearId & " and ForTeachers=1 and Active=1"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetCirculars_Active_ForTeachers = ds
    End Function
    Public Function GetSyllabus(ByVal YrID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        ' selectCmd = "SELECT Class.Class_Name +'-'+ Class.Section as Class, Syllabus.*,ROW_NUMBER() OVER (ORDER BY Syllabus.ClassId ) AS rowNo FROM Class INNER JOIN Syllabus ON Class.CLassID = Syllabus.ClassId where Syllabus.YrId=" & YrID
        'selectCmd = "SELECT SubjectsMain.SubjectName AS SubjectName , Class.Class_Name +'-'+ Class.Section as Class, Syllabus.*, ROW_NUMBER() OVER (ORDER BY Class.class_Std ) AS rowNo FROM Syllabus INNER JOIN SubjectsMain ON Syllabus.SubjectID = SubjectsMain.MnSubtId INNER JOIN Class ON Syllabus.YrId = Class.YrId AND Syllabus.ClassId = Class.CLassID AND Syllabus.YrId=" & YrID
        '//modify24may by ravi//
        selectCmd = "SELECT SubjectsMain.SubjectName AS SubjectName , Class.Class_Name +'-'+ Class.Section as Class,TermMst.term as Term, Syllabus.*, ROW_NUMBER() OVER (ORDER BY Class.class_Std ) AS rowNo FROM Syllabus INNER JOIN SubjectsMain ON Syllabus.SubjectID = SubjectsMain.MnSubtId INNER JOIN Class ON Syllabus.YrId = Class.YrId AND Syllabus.ClassId = Class.CLassID INNER JOIN TermMSt ON Syllabus .YrId =TermMst .Yrid AND Syllabus.tid=TermMst.tid AND Syllabus.YrId=" & YrID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabus = ds
    End Function

    Public Function GetSyllabusOld(ByVal YrID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT Class.Class_Name +'-'+ Class.Section as Class, Syllabus.*,ROW_NUMBER() OVER (ORDER BY Syllabus.ClassId ) AS rowNo FROM Class INNER JOIN Syllabus ON Class.CLassID = Syllabus.ClassId where Syllabus.YrId=" & YrID
        '  selectCmd = "SELECT SubjectsMain.SubjectName AS SubjectName , Class.Class_Name +'-'+ Class.Section as Class, Syllabus.*, ROW_NUMBER() OVER (ORDER BY Class.class_Std ) AS rowNo FROM Syllabus INNER JOIN SubjectsMain ON Syllabus.SubjectID = SubjectsMain.MnSubtId INNER JOIN Class ON Syllabus.YrId = Class.YrId AND Syllabus.ClassId = Class.CLassID AND Syllabus.YrId=" & YrID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabusOld = ds
    End Function

    'Public Function GetSyllabus(ByVal YrID As Integer) As Data.DataSet
    '    Dim cmd As SqlCommand
    '    Dim selectCmd As String
    '    Dim Adapter As New SqlDataAdapter
    '    Dim ds As New DataSet
    '    selectCmd = "SELECT Subjects.SubjectName AS SubjectName , Class.Class_Name +'-'+ Class.Section as Class, Syllabus.*, ROW_NUMBER() OVER (ORDER BY Syllabus.ClassId ) AS rowNo FROM Syllabus INNER JOIN Subjects ON Syllabus.SubjectID = Subjects.SubjectId INNER JOIN Class ON Syllabus.YrId = Class.YrId AND Syllabus.ClassId = Class.CLassID AND Syllabus.YrId=" & YrID
    '    cmd = New SqlCommand(selectCmd, Con)
    '    Adapter.SelectCommand = cmd
    '    Adapter.Fill(ds)
    '    GetSyllabus = ds
    'End Function
    Public Function GetSyllabusByTeacher(ByVal YrID As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,ROW_NUMBER() OVER (ORDER BY Class ) AS rowNo from ViewSyllabus where YrID=" & YrID & " and Sid=" & TeacherID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabusByTeacher = ds
    End Function
    Public Function GetActivitisMst(ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * , ROW_NUMBER() OVER (ORDER BY MstId ) AS rowNo FROM ActivityMst where YrId=" & YrId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetActivitisMst = ds
    End Function
    Public Function GetActivitisStudentAndParent(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM view_Activity  where MSTID in(Select Mstid from  RelateClass_activity where classId=" & ClassId & " and YrID=" & Yrid & ") order by date"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetActivitisStudentAndParent = ds
    End Function
    Public Function GetActivitisFromAll(ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM view_Activity  where MSTID in(Select Mstid from  RelateClass_activity where  YrID=" & Yrid & ") order by date"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetActivitisFromAll = ds
    End Function
    Public Function GetActivitis(ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM view_Activity where YrId=" & YrId & " order by MstId ,date"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetActivitis = ds
    End Function
    Public Function GetMessageLog(ByVal SQLString As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = SQLString
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessageLog = ds
    End Function
    Public Function GetAttendence(ByVal YrId As Integer, ByVal StudentId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM Attendence where YrId=" & YrId & " and StId=" & StudentId & " order by date"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAttendence = ds
    End Function

    Public Function GetAttendence_Months(ByVal YrId As Integer, ByVal Month_ As String, ByVal StudentId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM Attendence where YrId=" & YrId & "and DATENAME(month, Date)='" & Month_ & "' and  StId=" & StudentId & " order by date"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAttendence_Months = ds
    End Function
    'Public Function GetSyllabus(ByVal YrId As Integer, ByVal CLASSid As Integer) As Data.DataSet
    '    Dim cmd As SqlCommand
    '    Dim selectCmd As String
    '    Dim Adapter As New SqlDataAdapter
    '    Dim ds As New DataSet
    '    GetSyllabus()
    '    selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM Activity where YrId=" & YrId & " order by date"
    '    cmd = New SqlCommand(selectCmd, Con)
    '    Adapter.SelectCommand = cmd
    '    Adapter.Fill(ds)
    '    GetSyllabus = ds
    'End Function
    Public Function GetActivity_Months(ByVal YrId As Integer, ByVal Month_ As String, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM Activity where  DATENAME(month, Date)='" & Month_ & "' and MSTID in(Select Mstid from  RelateClass_activity where classId=" & ClassId & " and YrID=" & YrId & ") order by date"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetActivity_Months = ds
    End Function
    Public Function GetActivity_Months_FromAll(ByVal YrId As Integer, ByVal Month_ As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT *,CONVERT(VARCHAR(11), date, 106) AS date1,datename(dw,date) as day ,ROW_NUMBER() OVER (ORDER BY Date ) AS rowNo,DATENAME(month, Date) as Month FROM Activity where  DATENAME(month, Date)='" & Month_ & "' and MSTID in(Select Mstid from  RelateClass_activity where  YrID=" & YrId & ") order by date"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetActivity_Months_FromAll = ds
    End Function
    Public Function BuildPager(ByVal TotalCount As Integer, ByVal curPage As Integer, ByVal PageCounterLimit As Integer, ByVal NumberfRowsInpage As Integer) As String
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
                tmpString = tmpString & "<span class='PagerCurPage btn btn-primary'>" & i.ToString & "</span>"
            Else
                tmpString = tmpString & "<span class='PagerPageLink btn btn-primary'><a href='" & curQueryString & "Page=" & i.ToString & "'>" & i.ToString & "</a></span>"
            End If
            '  Counter = Counter + 1

        Next



        If curPage > 1 Then

            tmpString = "<span class='PagerPrevious btn btn-primary'><a href='" & curQueryString & "Page=" & (curPage - 1).ToString & "'>Previous</a></span>" & tmpString
            tmpString = "<span class='Pagerfirst btn btn-primary'><a href='" & curQueryString & "Page=1'>First</a></span>" & tmpString
        Else


            tmpString = "<span class='PagerPreviousDisabled btn btn-primary'>Previous</span>" & tmpString
            tmpString = "<span class='PagerPreviousDisabled btn btn-primary'>First</span>" & tmpString
        End If



        If Not curPage = lastpage Then
            tmpString = tmpString & "<span class='PagerNext btn btn-primary'><a href='" & curQueryString & "Page=" & (curPage + 1).ToString & "'>Next</a></span>"
            tmpString = tmpString & "<span class='PagerNext btn btn-primary'><a href='" & curQueryString & "Page=" & lastpage & "'>Last</a></span>"
        Else

            tmpString = tmpString & "<span class='PagerNextDisabled btn btn-primary'>Next</span>"
            tmpString = tmpString & "<span class='PagerNextDisabled btn btn-primary'>Last</span>"
        End If

        If TotalCount = 0 Then
            tmpString = "<span class='PagerPreviousDisabled btn btn-primary'>Previous</span>"
            tmpString = tmpString & "<span class='PagerPreviousDisabled btn btn-primary'>First</span>"
            tmpString = tmpString & "<span class='PagerNextDisabled btn btn-primary'>Next</span>"
            tmpString = tmpString & "<span class='PagerNextDisabled btn btn-primary'>Last</span>"
        End If


        Return tmpString

    End Function
    Public Function BuildPager_short(ByVal TotalCount As Integer, ByVal curPage As Integer, ByVal PageCounterLimit As Integer, ByVal NumberfRowsInpage As Integer) As String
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
                tmpString = tmpString & "<span class='PagerCurPage'>" & i.ToString & "</span>"
            Else
                tmpString = tmpString & "<span class='PagerPageLink'><a href='" & curQueryString & "Page=" & i.ToString & "'>" & i.ToString & "</a></span>"
            End If
            '  Counter = Counter + 1

        Next



        'If curPage > 1 Then

        '    tmpString = "<span class='PagerPrevious'><a href='" & curQueryString & "Page=" & (curPage - 1).ToString & "'>Previous</a></span>" & tmpString
        '    tmpString = "<span class='Pagerfirst'><a href='" & curQueryString & "Page=1'>First</a></span>" & tmpString
        'Else


        '    tmpString = "<span class='PagerPreviousDisabled'>Previous</span>" & tmpString
        '    tmpString = "<span class='PagerPreviousDisabled'>First</span>" & tmpString
        'End If



        'If Not curPage = lastpage Then
        '    tmpString = tmpString & "<span class='PagerNext'><a href='" & curQueryString & "Page=" & (curPage + 1).ToString & "'>Next</a></span>"
        '    tmpString = tmpString & "<span class='PagerNext'><a href='" & curQueryString & "Page=" & lastpage & "'>Last</a></span>"
        'Else

        '    tmpString = tmpString & "<span class='PagerNextDisabled'>Next</span>"
        '    tmpString = tmpString & "<span class='PagerNextDisabled'>Last</span>"
        'End If


        Return tmpString

    End Function
    Public Function GetStudentID(ByVal STLoginId As String) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT  stid FROm StudentDetails  where STLoginId='" & STLoginId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudentID = ds.Tables(0).Rows(0)("stid")
    End Function

    Public Function IsIamOnline(ByVal LoginId As String) As Boolean
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = "SELECT  DATEDIFF(minute, LastLoginDate, GETDATE()) as DiffInMinutes  FROm Users_Roles_and_Passwords  where UserName ='" & LoginId & "'"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            If IsDBNull(ds.Tables(0).Rows(0)(0).ToString) = False Then
                If Val(ds.Tables(0).Rows(0)(0).ToString) >= 0 And Val(ds.Tables(0).Rows(0)(0).ToString) <= 10 Then
                    IsIamOnline = True
                Else
                    IsIamOnline = False
                End If

            Else
                IsIamOnline = False
            End If
        Else
            IsIamOnline = False
        End If

    End Function

    Public Function GetOnlineUserList() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT  * , ROW_NUMBER() OVER (ORDER BY LastLoginDate desc) AS rowNo,DATEDIFF(minute, LastLoginDate, GETDATE()) as DT FROm Users_Roles_and_Passwords  WHERE     DATEDIFF(minute, LastLoginDate, GETDATE()) >= 0 AND DATEDIFF(minute, LastLoginDate, GETDATE()) <= 10"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetOnlineUserList = ds
    End Function


    Public Sub CreateMyTeacherList(ByVal classid As Integer, ByRef lbl As Label, ByVal YrID As Integer, ByVal TeacherType As Integer)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim Adapter2 As New SqlDataAdapter
        Dim ds As New DataSet
        Dim ds2 As New DataSet
        Dim dv, dvopen As Integer
        Dim ClassTeacherID As Integer = 0
        Dim i As Integer

        If TeacherType = 1 Then
            selectCmd = "SELECT TeacherId FROM ClassTeachers WHERE (ClassId = " & classid & ")"
            cmd = New SqlCommand(selectCmd, Con)
            Adapter2.SelectCommand = cmd
            Adapter2.Fill(ds2)
            If ds2.Tables(0).Rows.Count <> 0 Then
                If IsDBNull(ds2.Tables(0).Rows(0)("TeacherId")) = False Then
                    ClassTeacherID = ds2.Tables(0).Rows(0)("TeacherId")
                End If
            End If
            selectCmd = "SELECT DISTINCT TeacherId FROM TimeTable WHERE ClassId = " & classid & " and TeacherId <>" & ClassTeacherID & " and YrID=" & YrID
        Else
            selectCmd = "SELECT sid as TeacherId FROM Teachers where Active=1 order by Slno"

        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1

            If dv = 1 Then
                lbl.Text += "<div style='  float:left; height:auto;border: dotted 0px gray;  margin-left:12px;'>"
                dvopen = 1
            End If
            If i = 0 And ClassTeacherID <> 0 Then


                lbl.Text += "<div>"


                lbl.Text += GetClassTeacherIamgeAndName(ClassTeacherID, classid, YrID) & "<center></center>"
                lbl.Text += "</div>"
                dv = dv + 1
            End If
            If IsDBNull(ds.Tables(0).Rows(i)("TeacherId")) = False Then

                ' If Membership.GetUser(GetTeacherUserNameByTeacherId(ds.Tables(0).Rows(i)("TeacherId").ToString())).IsOnline = True Then
                'lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray; margin:5px; background-color:#CCD024;padding-top:5px;'>"
                'Else
                lbl.Text += "<div class='classteachers'  >"
                'End If
                lbl.Text += GetTeacherIamgeAndName(ds.Tables(0).Rows(i)("TeacherId"), classid, YrID)
                lbl.Text += "</div>"

            End If

            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If

        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If
        If i = 0 Then
            lbl.Text = "<div class='btn btn-default dropdown-toggle'>"
            lbl.Text += GetClassTeacherIamgeAndName(ClassTeacherID, classid, YrID) & ""
            lbl.Text += "</div>"

        End If

    End Sub


    Public Sub CreateTeacherList(ByRef lbl As Label)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = "SELECT *  FROM Teachers"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            lbl.Text += "<div style='float:left; width:75px;  height:auto;border: dotted 1px gray; margin:5px;'>"

            lbl.Text += "<a href='SendMessage.aspx?TID=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(i)("Name").ToString() & "</center></a>"

            lbl.Text += "</div>"
        Next i
    End Sub
    Public Sub CreateTeacherList_ForManagers(ByRef lbl As Label, ByVal myid As String)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        selectCmd = "SELECT *  FROM Teachers where loginid <> '" & myid & "' and active=1 order by slno"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = ""
        dv = 1
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;   height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px; margin-bottom:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div style='float:left; width:75px;  height:auto;border: dotted 0px gray; margin:5px;background-color:#DEDEDE;padding-top:5px;'>"

            lbl.Text += "<a href='/PrincipalDetails/TeacherDetails/Default.aspx?LoginId=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(i)("FirstName").ToString() & "</center></a>"

            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If
        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If
    End Sub
    Public Sub CreateTeacherList_ForManagement(ByRef lbl As Label, ByVal myid As String)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        selectCmd = "SELECT *  FROM Teachers where loginid <> '" & myid & "' and active=1 order by slno"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = ""
        dv = 1
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px; margin-bottom:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray; margin:5px;background-color:#DEDEDE;padding-top:5px;'>"

            lbl.Text += "<a href='/ManagerDetails/TeacherDetails/Default.aspx?LoginId=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(i)("FirstName").ToString() & "</center></a>"

            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If
        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If
    End Sub

    Public Sub CreateTeacherList_ForTeachers(ByRef lbl As Label, ByVal myid As String)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        selectCmd = "select Teachers.*,Users_Roles_and_Passwords.RoleName FROM Teachers LEFT OUTER JOIN  Users_Roles_and_Passwords ON Teachers.LoginID = Users_Roles_and_Passwords.UserName where Teachers.Active = 1 and loginid <> '" & myid & "' and Users_Roles_and_Passwords.RoleName<>'Management' order by Slno"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = ""
        dv = 1
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto; border: dotted 0px gray; margin-top:7px; margin-left:7px; '>"
                dvopen = 1

            End If
            lbl.Text += "<div class='classteachers'  style='margin-left:10px;  float:left;'>"

            lbl.Text += "<a href='Teachers-Details.aspx?Id=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(i)("FirstName").ToString() & "</center></a>"

            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If
        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If
    End Sub
    Public Sub CreateStudentlist_forManagers(ByRef lbl As Label, ByVal YrID As Integer, ByVal ClassID As Integer)


        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer

        selectCmd = "SELECT * FROM ViewStudentMstClass WHERE StClass =" & ClassID & "  AND (Yrid = " & YrID & ") order by StClass,StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray;background-color:#DEDEDE;padding-top:5px;  margin:5px;'>"

            lbl.Text += " <a href='/Principal/Student/Default.aspx?LoginId=" & ds.Tables(0).Rows(i)("stLoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(ds.Tables(0).Rows(i)("StName").ToString(), 1, 10) & "<br/>" & Mid(ds.Tables(0).Rows(i)("cLASS").ToString(), 1, 10) & "</center></a>"
            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If

        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub


    Public Sub CreateStudentlist_forPrincipal(ByRef lbl As Label, ByVal YrID As Integer, ByVal ClassID As Integer)


        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer

        selectCmd = "SELECT * FROM ViewStudentMstClass WHERE StClass =" & ClassID & "  AND (Yrid = " & YrID & ") order by StClass,StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray;background-color:#DEDEDE;padding-top:5px;  margin:5px;'>"

            lbl.Text += " <a href='/PrincipalDetails/Student/default.aspx?LoginId=" & ds.Tables(0).Rows(i)("stLoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(ds.Tables(0).Rows(i)("StName").ToString(), 1, 10) & "<br/>" & Mid(ds.Tables(0).Rows(i)("cLASS").ToString(), 1, 10) & "</center></a>"
            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If

        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub
    Public Sub CreateStudentlist_forManagement(ByRef lbl As Label, ByVal YrID As Integer, ByVal ClassID As Integer)


        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer

        selectCmd = "SELECT * FROM ViewStudentMstClass WHERE StClass =" & ClassID & "  AND (Yrid = " & YrID & ") order by StClass,StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray;background-color:#DEDEDE;padding-top:5px;  margin:5px;'>"

            lbl.Text += " <a href='/ManagerDetails/Student/default.aspx?LoginId=" & ds.Tables(0).Rows(i)("stLoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(ds.Tables(0).Rows(i)("StName").ToString(), 1, 10) & "<br/>" & Mid(ds.Tables(0).Rows(i)("cLASS").ToString(), 1, 10) & "</center></a>"
            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If

        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub

    Public Sub CreateTeacherList_ForFacilitator(ByRef lbl As Label, ByVal myid As String)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        selectCmd = "SELECT *  FROM Facilitator "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = ""
        dv = 1
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px; margin-bottom:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div class='classteachers'  style='margin-left:10px;  float:left;'>"

            lbl.Text += "<a href='IT-Executive-Details.aspx?Id=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(i)("FirstName").ToString() & "</center></a>"

            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If
        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If
    End Sub

    Public Sub CreateCLassMateList(ByVal classid As Integer, ByRef lbl As Label, ByVal YrID As Integer, ByVal loginid As String)


        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        selectCmd = "SELECT * FROM StudentDetails WHERE (StClass = " & classid & ") AND (Yrid = " & YrID & ") and STLoginId <>'" & loginid & "' and active=1 order by StClass,StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style='  float:left; height:auto;border: dotted 0px gray;  margin-left:12px;'>"
                dvopen = 1

            End If
            If IsIamOnline(ds.Tables(0).Rows(i)("stLoginID").ToString()) = True Then
                lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray; margin:5px;background-color:#CCD024;padding-top:5px;'>"
            Else
                lbl.Text += "<div class='classteachers'  >"
            End If


            lbl.Text += " <center><a href='StudentsDetails.aspx?Id=" & ds.Tables(0).Rows(i)("stLoginID").ToString() & "' style='text-decoration:none;'><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='0' style='text-decoration:none;border:1px solid #fff;' /> <br/>" & Mid(ds.Tables(0).Rows(i)("StName").ToString(), 1, 10) & "</a></center>"

            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If
        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub


    Public Sub CreateStudentlist_forTeacher(ByVal TeacherId As String, ByRef lbl As Label, ByVal YrID As Integer, ByVal ClassID As Integer)


        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        If ClassID = 0 Then
            selectCmd = "SELECT * FROM ViewStudentMstClass WHERE StClass in( Select ClassId FROM TimeTable where  TeacherID=" & TeacherId & ") AND (Yrid = " & YrID & ") order by StClass,StName"
        Else
            selectCmd = "SELECT * FROM ViewStudentMstClass WHERE StClass =" & ClassID & "  AND (Yrid = " & YrID & ") order by StClass,StName"

        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div class='classteachers'  style='margin-left:10px;  float:left;'>"

            lbl.Text += " <a href='Student-Details.aspx?Id=" & ds.Tables(0).Rows(i)("stLoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(ds.Tables(0).Rows(i)("StName").ToString(), 1, 10) & "<br/>" & Mid(ds.Tables(0).Rows(i)("cLASS").ToString(), 1, 10) & "</center></a>"
            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If

        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub

    Public Sub CreateStudentlist_forFacilitator(ByRef lbl As Label, ByVal YrID As Integer, ByVal ClassID As Integer)


        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer

        selectCmd = "SELECT * FROM ViewStudentMstClass WHERE StClass =" & ClassID & "  AND (Yrid = " & YrID & ") order by StClass,StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px;'>"
                dvopen = 1

            End If
            lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray;background-color:#DEDEDE;padding-top:5px;  margin:5px;'>"

            lbl.Text += " <a href='Student-Details.aspx?Id=" & ds.Tables(0).Rows(i)("stLoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(ds.Tables(0).Rows(i)("StName").ToString(), 1, 10) & "<br/>" & Mid(ds.Tables(0).Rows(i)("cLASS").ToString(), 1, 10) & "</center></a>"
            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If

        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub


    Public Sub CreateStudentlist_ToVarify(ByRef lbl As Label, ByVal YrID As Integer, ByVal ClassID As Integer)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        selectCmd = "SELECT * FROM ViewStudentMstClass WHERE StClass =" & ClassID & "  AND (Yrid = " & YrID & ") and active=1 order by StClass,stid"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        dv = 1
        lbl.Text = ""
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style='  margin:0px auto; padding:2px; float:left; height:auto; border:dotted 0px red; margin-top:4px; margin-left:2px;'>"
                dvopen = 1
            End If
            lbl.Text += "<div style='float:left; width:100px; height:auto;border: dotted 0px gray;background-color:#DEDEDE;padding-top:5px;  margin:2px;font-size:12px; font-family:Arial;'>"
            'lbl.Text += "<center> <img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & Mid(ds.Tables(0).Rows(i)("StName").ToString(), 1, 10) & "</center>"
            lbl.Text += "<center> <img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(i)("stname").ToString() & "</center>"
            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 9 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If
        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub


    Public Function GetTeacherIamgeAndName(ByVal teacherID As Integer, ByVal classid As Integer, ByVal YrID As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim subject As String
        selectCmd = "SELECT  FirstName,Photo,LoginID FROm Teachers  where SId=" & teacherID & ""
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        subject = GetSubjectTeacherTeaches(teacherID, classid, YrID)
        If ds.Tables(0).Rows.Count > 0 Then
            GetTeacherIamgeAndName = "<a href='TeachersDetails.aspx?Id=" & ds.Tables(0).Rows(0)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(0)("Photo").ToString() & "' ' /> <br/>" & ds.Tables(0).Rows(0)("FirstName").ToString() & "</center></a>"

            '   GetTeacherIamgeAndName = "<a href='TeachersDetails.aspx?Id=" & ds.Tables(0).Rows(0)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(0)("Photo").ToString() & "' alt='Teaching : " & subject & "'  Title='Teaching : " & subject & "'  border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(0)("FirstName").ToString() & "</center></a>"
        Else
            GetTeacherIamgeAndName = ""
        End If
        Adapter = Nothing
    End Function

    Public Function GetTeacherUserNameByTeacherId(ByVal teacherID As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim subject As String
        selectCmd = "SELECT  LoginID FROm Teachers  where SId=" & teacherID & ""
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetTeacherUserNameByTeacherId = ds.Tables(0).Rows(0)("LoginID").ToString()
        Else
            GetTeacherUserNameByTeacherId = "NA"
        End If
        Adapter = Nothing
    End Function

    Public Function GetClassTeacherIamgeAndName(ByVal teacherID As Integer, ByVal classid As Integer, ByVal YrID As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim subject As String
        selectCmd = "SELECT  FirstName,Photo,LoginID FROm Teachers  where SId=" & teacherID & ""
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        subject = GetSubjectTeacherTeaches(teacherID, classid, YrID)
        Try
            GetClassTeacherIamgeAndName = "<a href='TeachersDetails.aspx?Id=" & ds.Tables(0).Rows(0)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(0)("Photo").ToString() & "'  /> <br/>" & ds.Tables(0).Rows(0)("FirstName").ToString() & "</center></a>"

            'GetClassTeacherIamgeAndName = "<a href='TeachersDetails.aspx?Id=" & ds.Tables(0).Rows(0)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(0)("Photo").ToString() & "' alt='Class Teacher, Teaching : " & subject & "'  Title='Class Teacher, Teaching : " & subject & "'  border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(0)("FirstName").ToString() & "</center></a>"

        Catch ex As Exception
            GetClassTeacherIamgeAndName = ""
        End Try

        Adapter = Nothing
    End Function
    Public Function GetSubjectTeacherTeaches(ByVal teacherID As Integer, ByVal ClassId As String, ByVal YrID As Integer) As String

        Dim Dreader As System.Data.SqlClient.SqlDataReader
        Dim obj As New clsCommon()
        Dreader = obj.FatchDataFromTable("SELECT  distinct SubjectName FROm View_TimeTable  where ClassId=" & ClassId & " and TeacherId=" & teacherID & " and YrId=" & YrID)
        Dim subject As String = ""
        While Dreader.Read()
            subject += Dreader("SubjectName") & ","
        End While
        If subject.Length > 1 Then
            subject = Mid(subject, 1, subject.Length - 1)
        Else
            subject = subject
        End If
        Dreader.Close()
        obj.CloseConnection()
        obj = Nothing
        Dreader = Nothing
        GetSubjectTeacherTeaches = subject
    End Function
    Public Sub GetThoughtRandom(ByRef lbl As Label)
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  ThoughtTxt,Entered_by FROm thought  where active=1"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count >= 1 Then
            thought = rnd.Next(0, ds.Tables(0).Rows.Count)
            lbl.Text = ds.Tables(0).Rows(thought)("ThoughtTxt") & "... submitted by:   " & ds.Tables(0).Rows(thought)("Entered_by") & ""
        Else
            lbl.Text = ""
        End If
        Adapter = Nothing

    End Sub
    Public Function GetTeachersOfclass(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        ' selectCmd = " SELECT Teachers.*, ROW_NUMBER() OVER(order by Name) AS rowNo  FROM Teachers" & _
        ' " WHERE (SId IN (SELECT DISTINCT TeacherId FrOM Subject_Class_Teacher_Relation WHERE (ClassId = " & ClassId & ") AND (Yrid = " & Yrid & ")))"

        selectCmd = " SELECT Teachers.*, ROW_NUMBER() OVER(order by Name) AS rowNo  FROM Teachers" & _
                   " WHERE active=1"


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetTeachersOfclass = ds

    End Function
    Public Function GetMessages_for_Admin(ByVal condition As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT * FROM MessageMst" & _
                   " WHERE (forStudents=1 Or forStudents=0 )" & condition


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessages_for_Admin = ds

    End Function
    Public Function GetContact_for_All(ByVal Username As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Username = "" Then
            selectCmd = " SELECT ContactName,Mobile FROM MyContacts" & _
                       " order by ContactName"
        Else
            selectCmd = " SELECT ContactName,Mobile FROM MyContacts" & _
                        " where OwnerLogin='" & Username & "'" & _
                     " order by ContactName"
        End If

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetContact_for_All = ds

    End Function
    Public Function GetMessages_for_students(ByVal condition As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT * FROM MessageMst" & _
                   " WHERE forStudents=1" & condition


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessages_for_students = ds

    End Function
    Public Function GetMessages_for_Parents(ByVal condition As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT * FROM MessageMst" & _
                   " WHERE Parents=1" & condition


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessages_for_Parents = ds

    End Function
    Public Function GetMessages_for_Teacher(ByVal condition As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT * FROM MessageMst" & _
                   " WHERE ForTeachers=1" & condition


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessages_for_Teacher = ds

    End Function
    Public Function GetMessages_ForStudents(ByVal Toid As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,CONVERT(VARCHAR(11), CreatedOn, 106) AS date1 from Mailbox where ToID ='" & Toid & "' and IsDeleted=0 ORDER BY CreatedOn DESC"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessages_ForStudents = ds
    End Function
    Public Function GetMessages_ForStudents_sent(ByVal Toid As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,CONVERT(VARCHAR(11), CreatedOn, 106) AS date1,CONVERT(VARCHAR(11), ReadOn, 106) AS rdate1 from Mailbox where FromId ='" & Toid & "' and IsDeleted=0 ORDER BY CreatedOn DESC"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMessages_ForStudents_sent = ds
    End Function
    Public Function GetMsg_alert(ByVal UserID As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  *  FROm Mailbox  where ToID='" & UserID & "' and Isread=0 and isdeleted=0"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            ' GetMsg_alert = "<td><a href='Inbox.aspx' style='text-decoration:none;'><img src='\images\images\message.gif' border=0 /> </a></td><td><a href='Inbox.aspx' style='text-decoration:none;'><b> You Have " & ds.Tables(0).Rows.Count & " New Message </b>  </a></td>"
            GetMsg_alert = "<td><a href='InboxDetails.aspx' style='text-decoration:none;color:#fff;'><b>  " & ds.Tables(0).Rows.Count & "</b>  </a></td>"
        Else
            ' GetMsg_alert = "<td><img src='\images\images\messageread.gif' border=0 /> </td><td>No New Message </td>"
            GetMsg_alert = "<td><a href='InboxDetails.aspx' style='text-decoration:none; color:#fff;'><b>0</b>  </a></td>"
        End If
        Adapter = Nothing

    End Function

    Public Function GetCicular(ByVal YrID As String, ByVal ForSPT As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        If ForSPT = 1 Then 'Student
            selectCmd = "SELECT  *  FROm Circulars  where YrId='" & YrID & "' and Isnew=1 and forStudents=1 and Active=1"
        ElseIf ForSPT = 2 Then
            selectCmd = "SELECT  *  FROm Circulars  where YrId='" & YrID & "' and Isnew=1 and Parents=1 and Active=1"
        ElseIf ForSPT = 3 Then
            selectCmd = "SELECT  *  FROm Circulars  where YrId='" & YrID & "' and Isnew=1 and ForTeachers=1 and Active=1"

        End If

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            ' GetCicular = "<td><a href='Circuler-Display.aspx' style='text-decoration:none;'><img src='\images\images\Circular.jpg' border=0 /></a></td><td><a href='Circuler-Display.aspx' style='text-decoration:none;'><b> You Have " & ds.Tables(0).Rows.Count & " Current Circular </b></a></td>"
            GetCicular = "<td><a href='Circuler-Display.aspx' style='text-decoration:none; color:#fff;'><b> " & ds.Tables(0).Rows.Count & "  </b></a></td>"
        Else
            GetCicular = "<td> 0</td>"
        End If
        Adapter = Nothing

    End Function
    Public Function GetAssignment(ByVal CLassid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  *  FROm AssignmentMST   where Isnew=1 and classId=" & CLassid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetAssignment = "<td><a href='\TeacherDiary\Assignment.aspx' style='text-decoration:none;'><img src='\images\images\assignment.jpg' border=0 /></a></td><td><a href='TeacherDiary\Assignment.aspx' style='text-decoration:none;'> <b> You Have " & ds.Tables(0).Rows.Count & " Current Assignment  </b></a></td>"
        Else
            GetAssignment = "<td><img src='\images\images\assignment.jpg' border=0 /></td><td>No Current Assignment  </td>"
        End If
        Adapter = Nothing

    End Function


    Public Function GetUpcomingActivities(ByVal Yrid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim MyData As String = ""
        Dim rnd As New Random
        Dim I As Integer
        selectCmd = "SELECT  *,CONVERT(VARCHAR(11), date, 106) AS date1  FROm Activity where Date>='" & Date.Today & "' and Date <='" & Date.Today.AddDays(60) & "' and YRID=" & Yrid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        MyData = "<table width='100%' cellpadding='2' cellspacing='0'  border='1' style='border: 1px solid #C0C0C0;" & _
                  " border-collapse: collapse;' ><tr bgcolor='Gainsboro'><td  width='50%'>Event Name" & "</td><td width='50%'>Date</td></tr>"
        For I = 0 To ds.Tables(0).Rows.Count - 1
            MyData += "<tr><td>"
            MyData += ds.Tables(0).Rows(I)("Event").ToString & "</td>"
            MyData += "<td>" & ds.Tables(0).Rows(I)("date1").ToString & "</td>"
            MyData += "</tr>"
        Next
        MyData += "</table>"
        GetUpcomingActivities = MyData
        Adapter = Nothing
    End Function

    Public Function GetUpcomingActivitiesStudents(ByVal Yrid As Integer, ByVal ClassId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim MyData As String = ""
        Dim rnd As New Random
        Dim I As Integer
        selectCmd = "SELECT  *,CONVERT(VARCHAR(11), date, 106) AS date1  FROm Activity where Date>='" & Date.Today & "' and Date <='" & Date.Today.AddDays(60) & "' and MSTID in(Select Mstid from  RelateClass_activity where classId=" & ClassId & " and Yrid=" & Yrid & ") order by date"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        MyData = "<table width='100%' cellpadding='4' cellspacing='2'  border='0' style='border: 0px solid #C0C0C0;" & _
                  " ' ><tr bgcolor='#ECECEC'><td  width='50%'>" & "</td><td width='50%'></td></tr>"
        For I = 0 To ds.Tables(0).Rows.Count - 1
            MyData += "<tr><td>"
            MyData += ds.Tables(0).Rows(I)("Event").ToString & "</td>"
            MyData += "<td>" & ds.Tables(0).Rows(I)("date1").ToString & "</td>"
            MyData += "</tr>"
        Next
        MyData += "</table>"
        GetUpcomingActivitiesStudents = MyData
        Adapter = Nothing
    End Function

    Public Function GetUpcomingActivitiesFromAll(ByVal Yrid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim MyData As String = ""
        Dim rnd As New Random
        Dim I As Integer
        selectCmd = "SELECT  *,CONVERT(VARCHAR(11), date, 106) AS date1  FROm Activity where (Date >= GETDATE()) AND (Date <= DATEADD(dd, 40, GETDATE())) and MSTID in(Select Mstid from  RelateClass_activity where  Yrid=" & Yrid & ") order by date"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        MyData = "<table width='100%' cellpadding='3' cellspacing='3'  border='0' style='border: 0px solid #C0C0C0;" & _
                  "  ' ><tr bgcolor='#ECECEC'><th width='80%'>Event Name" & "</th><th width='20%'>Date</th></tr>"
        For I = 0 To ds.Tables(0).Rows.Count - 1
            MyData += "<tr style='background-color:#fff;'><td>"
            MyData += ds.Tables(0).Rows(I)("Event").ToString & "</td>"
            MyData += "<td>" & ds.Tables(0).Rows(I)("date1").ToString & "</td>"
            MyData += "</tr>"
        Next
        MyData += "</table>"
        GetUpcomingActivitiesFromAll = MyData
        Adapter = Nothing
    End Function


    Public Function GetActiveAcadmicYear() As Integer
        Try

            Dim cmd As SqlCommand
            Dim selectCmd As String
            Dim Adapter As New SqlDataAdapter
            Dim ds As New DataSet
            Dim thought As Integer
            Dim rnd As New Random
            selectCmd = "SELECT  *  FROm AcadmicYear where IsCur=1"
            cmd = New SqlCommand(selectCmd, Con)
            Adapter.SelectCommand = cmd
            Adapter.Fill(ds)
            GetActiveAcadmicYear = ds.Tables(0).Rows(0)("YrID").ToString
            Adapter = Nothing

        Catch ex As Exception

        End Try
    End Function

    Public Function GetStudentField_ofStudent(ByVal FieldName As String, ByVal loginName As String, ByVal AcadYr As Integer) As String
        Try

            Dim cmd As SqlCommand
            Dim selectCmd As String
            Dim Adapter As New SqlDataAdapter
            Dim ds As New DataSet
            Dim thought As Integer
            Dim rnd As New Random
            selectCmd = "SELECT  " & FieldName & "  FROm ViewStudentMstClass where STLoginId='" & loginName & "' and YrId=" & AcadYr
            cmd = New SqlCommand(selectCmd, Con)
            Adapter.SelectCommand = cmd
            Adapter.Fill(ds)
            GetStudentField_ofStudent = ds.Tables(0).Rows(0)(0).ToString
            Adapter = Nothing

        Catch ex As Exception

        End Try
    End Function

    Public Function GetStudentFieldByID(ByVal FieldName As String, ByVal Stid As String, ByVal AcadYr As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROm ViewStudentMstClass where StID='" & Stid & "' and YrId=" & AcadYr
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudentFieldByID = ds.Tables(0).Rows(0)(0).ToString
        Adapter = Nothing
    End Function
    Public Function GetClass_Wing(ByVal Wing As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Wing = 0 Then

            selectCmd = "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & Yrid & " Order by Slno"
        Else
            selectCmd = "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & Yrid & " and WingId=" & Wing & " Order by Slno"

        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetClass_Wing = ds

    End Function

    Public Function GetClassUnique(ByVal Wing As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT DISTINCT Class_Std, Class_Name FROM Class WHERE YrId = " & Yrid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetClassUnique = ds

    End Function
    Public Function GetClass_From_Std(ByVal Std As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = "Select Class_Name + ' ' + Section AS ClassName,CLassID,YrId from Class  where YrId=" & Yrid & " and Class_Std=" & Std & " Order by Slno"


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetClass_From_Std = ds

    End Function

    Public Function GetClass_Teacher(ByVal Wing As Integer, ByVal Yrid As Integer, ByVal TeacherId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        ' If Wing = 0 Then

        selectCmd = "Select DISTINCT class, ClassId FROM TeacherClass where yrid=" & Yrid & " and TeacherId=" & TeacherId
        ' Else

        ' End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetClass_Teacher = ds

    End Function

    Public Function GetParents(ByVal ClassIds As String, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,FatherName as UserName,ParentPassword AS Password, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
                   " WHERE YrId=" & Yrid & " and StClass in(" & ClassIds & ") and active=1"


        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetParents = ds

    End Function
    Public Function GetStudent_(ByVal ClassIds As String, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT ViewStudentMstClass.*,STLoginId as LoginId,StName as UserName,StPassword AS Password,Photo as Image, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
                   " WHERE YrId=" & Yrid & " and StClass in(" & ClassIds & ") and active=1"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudent_ = ds
    End Function

    Public Function GetMissingOrInvalidContacts(ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = "SELECT Class, StName, FatherName, ContactPerson, ContactMob,ROW_NUMBER() OVER(order by Slno,StName) AS rowNo FROM         ViewStudentMstClass WHERE     (ContactPerson = '') OR    (LEN(ContactMob) < 10) OR" & _
                    " (LEN(ContactMob) > 10) OR  (ContactMob = '') OR   (FatherName = '')"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMissingOrInvalidContacts = ds
    End Function




    Public Function GetStudent_PAL(ByVal MyDate As Date, ByVal PAL As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT AttandenceView.*,ParentUser as LoginId,ContactPerson as UserName,ParentPassword as Password, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM AttandenceView " & _
        " WHERE DATE='" & MyDate & "' and Attandence =" & PAL & ""

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudent_PAL = ds

    End Function

    Public Function GetStudent_Routewise(ByVal RouteCd As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT RouteView.*,ParentUser as LoginId,ContactPerson as UserName,ParentPassword as Password, ROW_NUMBER() OVER(order by class_Std,RollNo,StName) AS rowNo  FROM RouteView " & _
        " WHERE BusrouteID=" & RouteCd & ""
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudent_Routewise = ds
    End Function
    Public Function GetStudent_Religionwise(ByVal Relegion As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName,ParentPassword as Password, ROW_NUMBER() OVER(order by class_Std,StName) AS rowNo  FROM ViewStudentMstClass " & _
        " WHERE Relegion =('" & Relegion & "')"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudent_Religionwise = ds
    End Function
    Public Function GetStudent_BirthDay(ByVal BirthDate As Date, ByVal Birth_OF_M_F_S As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Birth_OF_M_F_S = 1 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by class_Std,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(Motherdob)= day('" & BirthDate & "') and month(Motherdob)= month('" & BirthDate & "')  and active=1"
        ElseIf Birth_OF_M_F_S = 2 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by class_Std,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(FatherDob)= day('" & BirthDate & "') and month(FatherDob)= month('" & BirthDate & "')  and active=1"
        ElseIf Birth_OF_M_F_S = 3 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by class_Std,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(StDOB)= day('" & BirthDate & "') and month(StDOB)= month('" & BirthDate & "')  and active=1"

        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudent_BirthDay = ds

    End Function


    Public Function GetTeachers_(ByVal WingId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If WingId = 0 Then
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName,Photo as Image, ROW_NUMBER() OVER(order by firstname) AS rowNo  FROM Teachers" & _
                  " WHERE Active=1"
        Else
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName,Photo as Image, ROW_NUMBER() OVER(order by firstname) AS rowNo  FROM Teachers" & _
                  " WHERE WingId=" & WingId & " and Active=1"
        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetTeachers_ = ds

    End Function
    Public Function GetTeachers_NotMe(ByVal WingId As Integer, ByVal MyLogin As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If WingId = 0 Then
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName,Photo as Image, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
                  " WHERE Active=1 and LoginID <>'" & MyLogin & "'"
        Else
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName,Photo as Image, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
                  " WHERE WingId=" & WingId & " and Active=1  and LoginID <>'" & MyLogin & "'"
        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetTeachers_NotMe = ds

    End Function
    Public Function GetTeachers_Birthday(ByVal BirthDate As Date) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
              " WHERE Active=1  and day(DOB)= day('" & BirthDate & "') and month(DOB)= month('" & BirthDate & "') "



        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetTeachers_Birthday = ds

    End Function
    Public Function GetTeachers_Aniversary(ByVal BirthDate As Date) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
              " WHERE Active=1  and day(DoAnniversary)= day('" & BirthDate & "') and month(DoAnniversary)= month('" & BirthDate & "') "



        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetTeachers_Aniversary = ds

    End Function
    Public Function GetParent_Aniversary(ByVal BirthDate As Date) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT StudentDetails.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM StudentDetails" & _
              " WHERE Active=1  and day(DateOfanniversary)= day('" & BirthDate & "') and month(DateOfanniversary)= month('" & BirthDate & "') "

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetParent_Aniversary = ds

    End Function
    Public Function GetStudentField_ofStudent_FromParent(ByVal FieldName As String, ByVal loginName As String, ByVal AcadYr As Integer) As String
        Try

            Dim cmd As SqlCommand
            Dim selectCmd As String
            Dim Adapter As New SqlDataAdapter
            Dim ds As New DataSet
            Dim thought As Integer
            Dim rnd As New Random
            selectCmd = "SELECT  " & FieldName & "  FROm ViewStudentMstClass where ParentUser='" & loginName & "' and YrId=" & AcadYr
            cmd = New SqlCommand(selectCmd, Con)
            Adapter.SelectCommand = cmd
            Adapter.Fill(ds)
            If IsDBNull(ds.Tables(0).Rows(0)(0).ToString) = False Then
                GetStudentField_ofStudent_FromParent = ds.Tables(0).Rows(0)(0).ToString
            Else
                GetStudentField_ofStudent_FromParent = " "
            End If
            Adapter = Nothing

        Catch ex As Exception

        End Try
    End Function


    Public Function GetTeachersField(ByVal FieldName As String, ByVal loginName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROm Teachers where LoginID='" & loginName & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If IsDBNull(ds.Tables(0).Rows(0)(0).ToString) = False Then
            GetTeachersField = ds.Tables(0).Rows(0)(0).ToString
        Else
            GetTeachersField = " "
        End If
        Adapter = Nothing
    End Function

    Public Function GetFacilitatorField(ByVal FieldName As String, ByVal loginName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROm Facilitator where LoginID='" & loginName & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If IsDBNull(ds.Tables(0).Rows(0)(0).ToString) = False Then
            GetFacilitatorField = ds.Tables(0).Rows(0)(0).ToString
        Else
            GetFacilitatorField = " "
        End If
        Adapter = Nothing
    End Function
    Public Function GetTeachersFieldFromID(ByVal FieldName As String, ByVal TeacherId As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROm Teachers where sid='" & TeacherId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If IsDBNull(ds.Tables(0).Rows(0)(0).ToString) = False Then
            GetTeachersFieldFromID = ds.Tables(0).Rows(0)(0).ToString
        Else
            GetTeachersFieldFromID = ""
        End If
        Adapter = Nothing
    End Function
    Public Function GetFacilitorFieldFromID(ByVal FieldName As String, ByVal TeacherId As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROm Facilitator where sid='" & TeacherId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If IsDBNull(ds.Tables(0).Rows(0)(0).ToString) = False Then
            GetFacilitorFieldFromID = ds.Tables(0).Rows(0)(0).ToString
        Else
            GetFacilitorFieldFromID = ""
        End If
        Adapter = Nothing
    End Function
    Public Function GetTeachersFieldFromLoginId(ByVal FieldName As String, ByVal TeacherLoginId As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROm Teachers where loginid='" & TeacherLoginId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If IsDBNull(ds.Tables(0).Rows(0)(0).ToString) = False Then
            GetTeachersFieldFromLoginId = ds.Tables(0).Rows(0)(0).ToString
        Else
            GetTeachersFieldFromLoginId = ""
        End If
        Adapter = Nothing
    End Function
    Public Function GetSyllabus_of_Class(ByVal YrID As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        ' selectCmd = "SELECT Class.Class_Name +'-'+ Class.Section as Class, Syllabus.*,ROW_NUMBER() OVER (ORDER BY Syllabus.ClassId ) AS rowNo FROM Class INNER JOIN Syllabus ON Class.CLassID = Syllabus.ClassId where Syllabus.YrId=" & YrID
        selectCmd = "SELECT SubjectsMain.SubjectName AS SubjectName , Class.Class_Name +'-'+ Class.Section as Class, Syllabus.*, ROW_NUMBER() OVER (ORDER BY SubjectsMain.SLNO ) AS rowNo FROM Syllabus INNER JOIN SubjectsMain ON Syllabus.SubjectID = SubjectsMain.MnSubtId INNER JOIN Class ON Syllabus.YrId = Class.YrId AND Syllabus.ClassId = Class.CLassID AND Syllabus.YrId=" & YrID & " and Syllabus.ClassId=" & ClassId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabus_of_Class = ds
    End Function


    Public Sub CreateDeliAttendenceReport(ByRef lbl As Label, ByVal YrId As Integer, ByVal Fordate As Date)
        Dim I, J As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim TP, TA, TL, T As Integer

        selectCmd = "SELECT (Class_Name + '-' + Section) as Class ,CLassID   FROm class where YRID=" & YrId & " order by slno"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = "<table cellpadding='3' cellspacing='0' width='100%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        lbl.Text += "<headertemplate><TR bgcolor='Gainsboro' ><th>Class</th><th>Total (Present)</th><th>Total (Absent)</th><th>Total (Leave)</th><th>Total</th></tr></headertemplate>"

        For I = 0 To ds.Tables(0).Rows.Count - 1
            TP = Get_Total_Att(ds.Tables(0).Rows(I)("CLassID").ToString, Fordate, YrId, 1)
            TA = Get_Total_Att(ds.Tables(0).Rows(I)("CLassID").ToString, Fordate, YrId, 2)
            TL = Get_Total_Att(ds.Tables(0).Rows(I)("CLassID").ToString, Fordate, YrId, 3)
            T = TP + TA + TL
            If T <> 0 Then
                lbl.Text += "<TR><td>" & ds.Tables(0).Rows(I)("Class").ToString & "</td><td>" & TP & "</td><td>" & TA & "</td><td>" & TL & "</td><td>" & T & "</td></tr>"
            Else
                lbl.Text += "<TR><td>" & ds.Tables(0).Rows(I)("Class").ToString & "</td><td>" & TP & "</td><td>" & TA & "</td><td>" & TL & "</td><td>" & T & "</td></tr>"
            End If

        Next
        lbl.Text += " </table>"
    End Sub
    Public Function Get_Total_Att(ByVal classid As Integer, ByVal ForDate As Date, ByVal Yrid As Integer, ByVal APL As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT count(*) as total " & _
                    " FROM Attendence where " & _
                    " YrId=" & Yrid & " and ClassID =" & classid & " and Date='" & ForDate & "' and Attandence=" & APL
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Try
            If IsDBNull(ds.Tables(0).Rows(0)("total").ToString()) = False Then
                Get_Total_Att = ds.Tables(0).Rows(0)("total").ToString()
            Else
                Get_Total_Att = "0"
            End If
        Catch ex As Exception
            Get_Total_Att = "0"
        End Try

    End Function


    Public Function GetFieldFromTable(ByVal SelectQuery As String, ByVal FieldName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = SelectQuery
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If IsDBNull(ds.Tables(0).Rows(0)(FieldName).ToString) = False Then
            GetFieldFromTable = ds.Tables(0).Rows(0)(FieldName).ToString
        Else
            GetFieldFromTable = "NoFound"
        End If
        Adapter = Nothing
    End Function
    Public Function IsValidUser(ByVal LoginId As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "Select * from Users_Roles_and_Passwords Where UserName='" & LoginId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            IsValidUser = ds.Tables(0).Rows(0)("RoleName").ToString
        Else
            IsValidUser = "-"
        End If

        Adapter = Nothing
    End Function
    Public Function GetPassword(ByVal LoginId As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "Select * from Users_Roles_and_Passwords Where UserName='" & LoginId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetPassword = ds.Tables(0).Rows(0)("Password").ToString
        Else
            GetPassword = "-"
        End If

        Adapter = Nothing
    End Function

    Public Function GetStartingTimeTable(ByVal ClassId As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from TimeTable where classid=" & ClassId & " and Yrid=" & Yrid & " order by  Day  , Peroid "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStartingTimeTable = ds
    End Function
    Public Function GetMsg_BirthdayAlert(ByVal BirthDate As Date, ByVal Birth_OF_M_F_S As Integer, ByVal Yrid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Birth_OF_M_F_S = 1 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(Motherdob)= day('" & BirthDate & "') and month(Motherdob)= month('" & BirthDate & "') "
        ElseIf Birth_OF_M_F_S = 2 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(FatherDob)= day('" & BirthDate & "') and month(FatherDob)= month('" & BirthDate & "') "
        ElseIf Birth_OF_M_F_S = 3 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(StDOB)= day('" & BirthDate & "') and month(StDOB)= month('" & BirthDate & "') "
        ElseIf Birth_OF_M_F_S = 4 Then
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
              " WHERE Active=1  and day(DOB)= day('" & BirthDate & "') and month(DOB)= month('" & BirthDate & "') "


        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If Birth_OF_M_F_S = 1 Then
            GetMsg_BirthdayAlert = "<span style='float:Left; width:94%;'> Mother's Birthdays are <span> <span style='float:right; width:6%;  font-weight:bold;'> (" & ds.Tables(0).Rows.Count & ")</span>"
        ElseIf Birth_OF_M_F_S = 2 Then
            GetMsg_BirthdayAlert = "<span style='float:Left; width:94%;'> Father's Birthdays are <span> <span style='float:right; width:6%;  font-weight:bold;'> (" & ds.Tables(0).Rows.Count & ")</span>"
        ElseIf Birth_OF_M_F_S = 3 Then
            GetMsg_BirthdayAlert = "<span style='float:Left; width:94%;'> Student's Birthdays are <span> <span style='float:right; width:6%;  font-weight:bold;'> (" & ds.Tables(0).Rows.Count & ")</span>"
        ElseIf Birth_OF_M_F_S = 4 Then
            GetMsg_BirthdayAlert = "<span style='float:Left; width:94%;'> Teacher Birthdays are <span> <span style='float:right; width:6%;  font-weight:bold;'> (" & ds.Tables(0).Rows.Count & ")</span>"

        End If
    End Function


    Public Function GetMsg_AnniversaryAlert(ByVal Anniversary_Date As Date, ByVal Anniversary_OF_T_P As Integer, ByVal Yrid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Anniversary_OF_T_P = 1 Then 'Parent
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(DateOfanniversary)= day('" & Anniversary_Date & "') and month(DateOfanniversary)= month('" & Anniversary_Date & "') "
        ElseIf Anniversary_OF_T_P = 2 Then 'For Teacher
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
                        " WHERE Active=1  and day(DoAnniversary)= day('" & Anniversary_Date & "') and month(DoAnniversary)= month('" & Anniversary_Date & "') "

        End If

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If Anniversary_OF_T_P = 1 Then
            GetMsg_AnniversaryAlert = "<span style='float:Left; width:94%;'> Parents Anniversary are <span> <span style='float:right; width:6%;  font-weight:bold;'> (" & ds.Tables(0).Rows.Count & ")</span>"
        ElseIf Anniversary_OF_T_P = 2 Then
            GetMsg_AnniversaryAlert = "<span style='float:Left; width:94%;'> Teacher Anniversary are <span> <span style='float:right; width:6%;  font-weight:bold;'> (" & ds.Tables(0).Rows.Count & ")</span>"

        End If
    End Function
    Public Function GetAttandence_dates(ByVal Yrid As Integer, ByVal ClassID As String, ByVal FromDate As String, ByVal ToDate As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If FromDate = "" Then
            selectCmd = "SELECT distinct date,YrId  from Attendence where YrId=" & Yrid & " and CLassId=" & ClassID & "  order by date"
        Else
            selectCmd = "SELECT distinct date,YrId  from Attendence where YrId=" & Yrid & " and CLassId=" & ClassID & "  and date>='" & CDate(FromDate) & "' and date<='" & CDate(ToDate) & "'  order by date"

        End If

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAttandence_dates = ds
    End Function
    Public Function GetAttandence_Students(ByVal Yrid As Integer, ByVal ClassID As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT StID,RollNo, StName from StudentDetails where YrId=" & Yrid & " and StClass=" & ClassID & "  order by RollNo, StName"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAttandence_Students = ds
    End Function
    Public Function GetAttendance_(ByVal DT As Date, ByVal studentId As Integer, ByVal YrId As Integer) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "Select * from Attendence Where StId=" & studentId & " and Date='" & DT & "' and YrId=" & YrId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            'If Val(ds.Tables(0).Rows(0)("Attandence").ToString) = 1 Then
            '    GetAttendance_ = "P"
            'ElseIf Val(ds.Tables(0).Rows(0)("Attandence").ToString) = 2 Then
            '    GetAttendance_ = "A"
            'ElseIf Val(ds.Tables(0).Rows(0)("Attandence").ToString) = 3 Then
            '    GetAttendance_ = "L"
            'ElseIf Val(ds.Tables(0).Rows(0)("Attandence").ToString) = 1 Then
            '    GetAttendance_ = "NA"
            'End If
            GetAttendance_ = Val(ds.Tables(0).Rows(0)("Attandence").ToString)
        Else
            GetAttendance_ = "0"
        End If

        Adapter = Nothing
    End Function

    Public Function GetAllExams(ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM ExamView where Yrid =" & Yrid & " order by Class,SubjectName,GroupNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllExams = ds
    End Function

    Public Function GetStudentsToModify(ByVal answer As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT  StudentDetailsTemp.* "
        selectCmd += "FROM StudentDetailsTemp where  Answered=" & answer & " order by tktNo"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudentsToModify = ds
    End Function
    Public Function GetchangeRequest() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT  StudentDetailsTemp.* "
        selectCmd += "FROM StudentDetailsTemp where  Answered=0"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetchangeRequest = ds.Tables(0).Rows.Count

    End Function
    Public Function GetNewThoughtCount() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT  * "
        selectCmd += "FROM thought where  Active=0"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetNewThoughtCount = ds.Tables(0).Rows.Count

    End Function
    Public Function GetNewQuestionsCount() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT  * "
        selectCmd += "FROM QuestionnaireMst where  Varified=0"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetNewQuestionsCount = ds.Tables(0).Rows.Count

    End Function
    Public Function GetNewLapplicationsCount() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = " SELECT  * "
        selectCmd += "FROM LeaveApplication where  IsAnswered=0"

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetNewLapplicationsCount = ds.Tables(0).Rows.Count

    End Function
    Public Function GetAllContacts() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY OwnerLogin,ContactName) AS rowNo from MyContacts"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllContacts = ds
    End Function
    Public Function GetAllMyContacts(ByVal Login As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY OwnerLogin,ContactName) AS rowNo from MyContacts where OwnerLogin='" & Login & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllMyContacts = ds
    End Function
    Public Function GetAllGrades() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY Gid) AS rowNo from Grades"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllGrades = ds
    End Function
    Public Function GetGradesImp() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,ROW_NUMBER() OVER (ORDER BY Gid) AS rowNo from GenImpressionMst"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetGradesImp = ds
    End Function


    Public Function GetAssignedSubjectsToStudent(ByVal ClassId As Integer, ByVal Yrid As Integer, ByVal STid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * from ViewStudentandsubject where Yrid =" & Yrid & " and stid =" & STid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignedSubjectsToStudent = ds
    End Function
    Public Function GetStudentsAndMarks(ByVal ExamID As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT * from ViewMarks where ExamId=" & ExamID & " and StClass=" & ClassId & " order by RollNo,StName "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudentsAndMarks = ds
    End Function
    Public Function GetExamActiveUnactive(ByVal ExamID As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = " SELECT active from exam where ExamId=" & ExamID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        'If ds.Tables(0).Rows.Count > 0 Then
        GetExamActiveUnactive = ds.Tables(0).Rows(0)("active").ToString
        'Else
        '    GetExamActiveUnactive = 0
        'End If
    End Function
    Public Function GetIndianDateTime() As DateTime
        Dim timeUtc As DateTime = System.DateTime.UtcNow
        Dim cstZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
        Dim cstTime As DateTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, cstZone)
        GetIndianDateTime = cstTime
    End Function
    Public Function GetAllCLassTeachers() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from ViewClassTeacher order by ClassId"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllCLassTeachers = ds
    End Function
    'Public Function GetOnlineUsers() As Data.DataSet
    '    Dim cmd As SqlCommand
    '    Dim selectCmd As String
    '    Dim Adapter As New SqlDataAdapter
    '    Dim ds As New DataSet
    '    selectCmd = "Select  count(*) from  Users_Roles_and_Passwords Where LastLoginDate"
    '    cmd = New SqlCommand(selectCmd, Con)
    '    Adapter.SelectCommand = cmd
    '    Adapter.Fill(ds)
    '    GetOnlineUsers = ds
    'End Function


    Public Function GetLoginReport(ByVal Status As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Status = 1 Then
            selectCmd = "SELECT * ,ROW_NUMBER() OVER (ORDER BY LTID ) AS rowNo  FROM LoginTestPK where Status=1"
        Else
            selectCmd = "SELECT * ,ROW_NUMBER() OVER (ORDER BY LTID ) AS rowNo  FROM LoginTestPK where Status=0"
        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetLoginReport = ds
    End Function
    Public Function GetMissingImagesReport(ByVal Status As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Status = 1 Then
            selectCmd = "SELECT * ,ROW_NUMBER() OVER (ORDER BY ITID ) AS rowNo  FROM TestImages where big='Found' "
        Else
            selectCmd = "SELECT * ,ROW_NUMBER() OVER (ORDER BY ITID ) AS rowNo  FROM TestImages where big='Missing'"
        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMissingImagesReport = ds
    End Function

    Public Function GetMsg_alert_Count(ByVal UserID As String) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  *  FROm Mailbox  where ToID='" & UserID & "' and Isread=0 and IsDeleted=0"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMsg_alert_Count = ds.Tables(0).Rows.Count
        Adapter = Nothing

    End Function
    Public Function GetAssignedActivities(ByVal MstId As Integer, ByVal Yrid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        'selectCmd = "SELECT Subjects.SLNO, Subjects.SubjectName,SubjectRelateClass.Yrid,SubjectRelateClass.SubjectId,SubjectRelateClass.ClassId FROM SubjectRelateClass INNER JOIN Subjects ON SubjectRelateClass.SubjectId = Subjects.SubjectId where SubjectRelateClass.ClassId=" & ClassId & " and SubjectRelateClass.Yrid =" & Yrid
        selectCmd = "SELECT     ActivityMst.ActivityTitle, RelateClass_activity.Rid,ActivityMst.MstId, Class.Class_Name + ' ' + Class.Section AS CLassName FROM    RelateClass_activity INNER JOIN ActivityMst ON RelateClass_activity.MstId = ActivityMst.MstId INNER JOIN Class ON RelateClass_activity.ClassId = Class.CLassID AND RelateClass_activity.YrID = Class.YrId and RelateClass_activity.YrID=" & Yrid & " and  ActivityMst.MstId =" & MstId & " order by Class.slno"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignedActivities = ds
    End Function

    Public Function GetAllMessages(ByVal Gn As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        ' If RoleName = "Any" Then
        selectCmd = "Select  *,CONVERT(VARCHAR(11), CreatedOn, 106) AS date1 from ViewMailbox where groupno=" & Gn & " ORDER BY CreatedOn DESC"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllMessages = ds
    End Function
    Public Function GetAllMessagesForIncharge(ByVal Gn As String, ByVal Incharge As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *,CONVERT(VARCHAR(11), CreatedOn, 106) AS date1 from ViewMailbox where groupno=" & Gn & "  and  toid in (select distinct(LoginId) from InchargeTimeTableView where classid in (SELECT distinct (ClassId) FROM InchargeClassView where  TeacherID=" & Incharge & "))ORDER BY CreatedOn DESC"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllMessagesForIncharge = ds
    End Function
    Public Function GetAllGroupNoForIncharge(ByVal dt As String, ByVal Incharge As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If dt = "" Then
            selectCmd = "Select  distinct (GroupNo) from ViewMailbox where toid in (select distinct(LoginId) from InchargeTimeTableView where classid in (SELECT distinct (ClassId) FROM InchargeClassView where  TeacherID=" & Incharge & "))ORDER BY GroupNo desc"
        Else

            selectCmd = "Select  distinct (GroupNo) from ViewMailbox where toid in (select distinct(LoginId) from InchargeTimeTableView where classid in (SELECT distinct (ClassId) FROM InchargeClassView where  TeacherID=" & Incharge & ")) and CONVERT(VARCHAR(10), CreatedOn, 101)  = CONVERT(VARCHAR(10), '" & dt & "', 101) ORDER BY GroupNo desc"
        End If

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllGroupNoForIncharge = ds
    End Function
    Public Function GetAllGroupNo(ByVal dt As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If dt = "" Then
            selectCmd = "Select  distinct (GroupNo) from ViewMailbox ORDER BY GroupNo desc"
        Else
            selectCmd = "Select  distinct (GroupNo) from ViewMailbox where CONVERT(VARCHAR(10), CreatedOn, 101)  = CONVERT(VARCHAR(10), '" & dt & "', 101) ORDER BY GroupNo desc"
        End If

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllGroupNo = ds
    End Function

    Public Function GetRoleName(ByVal UserID As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT  RoleName  FROm Users_Roles_and_Passwords  where Username='" & UserID & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetRoleName = ds.Tables(0).Rows(0)(0).ToString
        Else
            GetRoleName = "-"
        End If
        Adapter = Nothing

    End Function
    Public Function GetImageNameOfUser(ByVal UserID As String, ByVal RoleName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        If RoleName <> "-" Then
            If UCase(RoleName) = UCase("Teacher") Or UCase(RoleName) = UCase("Principal") Then
                selectCmd = "SELECT  Photo  FROm Teachers  where LoginID='" & UserID & "'"
            ElseIf UCase(RoleName) = UCase("Parent") Then
                selectCmd = "SELECT  Photo  FROm StudentDetails  where ParentUser='" & UserID & "'"
            ElseIf UCase(RoleName) = UCase("Student") Then

                selectCmd = "SELECT  Photo  FROm StudentDetails  where STLoginId='" & UserID & "'"
            ElseIf UCase(RoleName) = UCase("Facilitator") Then
                selectCmd = "SELECT  Photo  FROm Facilitator  where LoginID='" & UserID & "'"
            Else
                GetImageNameOfUser = "Noimage.jpg"
                Exit Function
            End If
            cmd = New SqlCommand(selectCmd, Con)
            Adapter.SelectCommand = cmd
            Adapter.Fill(ds)
            If ds.Tables(0).Rows.Count > 0 Then
                GetImageNameOfUser = ds.Tables(0).Rows(0)(0).ToString
            End If
            Adapter = Nothing
        Else
            GetImageNameOfUser = "Noimage.jpg"
        End If
    End Function

    Public Function GetNameOfUser(ByVal UserID As String, ByVal RoleName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        If RoleName <> "-" Then
            If UCase(RoleName) = UCase("Teacher") Then
                selectCmd = "SELECT  Name  FROm Teachers  where LoginID='" & UserID & "'"
            ElseIf UCase(RoleName) = UCase("Parent") Then
                selectCmd = "SELECT  ContactPerson  FROm StudentDetails  where ParentUser='" & UserID & "'"
            ElseIf UCase(RoleName) = UCase("Student") Then
                selectCmd = "SELECT  StName  FROm StudentDetails  where STLoginId='" & UserID & "'"
            ElseIf UCase(RoleName) = UCase("Facilitator") Then
                selectCmd = "SELECT  Name  FROm Facilitator  where LoginID='" & UserID & "'"
            Else
                GetNameOfUser = "NA"
                Exit Function
            End If
            cmd = New SqlCommand(selectCmd, Con)
            Adapter.SelectCommand = cmd
            Adapter.Fill(ds)
            If ds.Tables(0).Rows.Count > 0 Then
                GetNameOfUser = ds.Tables(0).Rows(0)(0).ToString
            End If
            Adapter = Nothing
        Else
            GetNameOfUser = "NA"
        End If
    End Function

    Public Function GetAllVisitors() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * , ROW_NUMBER() OVER (ORDER BY Id desc) AS rowNo FROM VisitingUserDetails"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllVisitors = ds
    End Function
    Public Function GetSearchResult(ByVal SqlQuery As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = SqlQuery
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSearchResult = ds
    End Function
    Public Function GetTotalUser() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select COUNT(DISTINCT Username) AS Expr1 from VisitingUserDetails "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetTotalUser = Val(ds.Tables(0).Rows(0)("Expr1").ToString())
        End If
    End Function

    Public Function GetMyTests(ByVal Stid As Integer, ByVal YrID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY ExamDt desc) AS rowNo,CONVERT(VARCHAR(11), ExamDt, 106) AS ExamDate from TestsView where Stid=" & Stid & " and show=1 and Yrid=" & YrID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetMyTests = ds
    End Function
    Public Function GetTeacherName(ByVal ClassID As Integer, ByVal SubjectId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  Name from View_TimeTable where ClassId=" & ClassID & " and SubjectID=" & SubjectId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            If IsDBNull(ds.Tables(0).Rows(0)("Name").ToString) = False Then
                GetTeacherName = ds.Tables(0).Rows(0)("Name").ToString
            Else
                GetTeacherName = "NA"
            End If
        Else
            GetTeacherName = "NA"
        End If
    End Function
    Public Function GetLeaveApplications(ByVal Type As Integer) As DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  *  FROm LeaveApplicationView where IsAnswered=" & Type & " order by AplicationID"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetLeaveApplications = ds
        Adapter = Nothing
    End Function

    Public Function GetLeaveApplicationsToprint(ByVal Query As String) As DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = Query
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetLeaveApplicationsToprint = ds
        Adapter = Nothing
    End Function

    Public Function GetClassTeacherName(ByVal classid As Integer) As String
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim Adapter2 As New SqlDataAdapter
        Dim ds As New DataSet
        Dim ds2 As New DataSet
        Dim dv, dvopen As Integer
        Dim ClassTeacherID As Integer = 0
        Dim i As Integer
        selectCmd = "SELECT TeacherId FROM ClassTeachers WHERE (ClassId = " & classid & ")"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter2.SelectCommand = cmd
        Adapter2.Fill(ds2)
        If ds2.Tables(0).Rows.Count <> 0 Then
            If IsDBNull(ds2.Tables(0).Rows(0)("TeacherId")) = False Then
                ClassTeacherID = ds2.Tables(0).Rows(0)("TeacherId")
            End If
        End If
        If Val(ClassTeacherID) <> 0 Then
            selectCmd = "SELECT * FROM Teachers WHERE sid = " & ClassTeacherID
            cmd = New SqlCommand(selectCmd, Con)
            Adapter.SelectCommand = cmd
            Adapter.Fill(ds)
            If ds.Tables(0).Rows.Count <> 0 Then
                If IsDBNull(ds.Tables(0).Rows(0)("name")) = False Then
                    GetClassTeacherName = ds.Tables(0).Rows(0)("name").ToString
                Else
                    GetClassTeacherName = "NA"
                End If
            Else
                GetClassTeacherName = "NA"
            End If
        Else
            GetClassTeacherName = "NA"
        End If
    End Function



    Public Function GetSchoolField(ByVal Field As String) As String

        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from SchoolDetails"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSchoolField = ds.Tables(0).Rows(0)(Field).ToString()
    End Function


    Public Function GetAttandenceOfStudentInADate(ByVal Stid As Integer, ByVal Yrid As Integer, ByVal Dt As Date) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select * From Attendence where StId=" & Stid & " and Date='" & Dt & "' and YrId=" & Yrid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            If IsDBNull(ds.Tables(0).Rows(0)("Attandence").ToString) = False Then
                GetAttandenceOfStudentInADate = ds.Tables(0).Rows(0)("Attandence").ToString
            Else
                GetAttandenceOfStudentInADate = 4
            End If
        Else
            GetAttandenceOfStudentInADate = 4
        End If
    End Function


    Public Function GetAllQuestions(ByVal act As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY QId desc) AS rowNo from QuestionnaireMst where Varified=" & act
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllQuestions = ds
    End Function
    Public Function GetAllMyQuestions(ByVal act As Integer, ByVal UserId As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY QId desc) AS rowNo from QuestionnaireMst where Varified=" & act & " and Userid='" & UserId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllMyQuestions = ds
    End Function
    Public Function GetAllAnswers(ByVal Qid As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  *, ROW_NUMBER() OVER (ORDER BY AnsDate asc) AS rowNo from QuestionnaireDtl where Qid=" & Qid
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllAnswers = ds
    End Function
    Public Function GetLatestQuestion() As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim MyData As String = ""
        Dim rnd As New Random
        Dim I As Integer
        selectCmd = "SELECT TOP (1) Yrid, Qid, Question, QDate, Userid, Role, AskedTo, Varified FROM  QuestionnaireMst WHERE (Varified = 1) ORDER BY Qid DESC"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count <> 0 Then
            MyData = "<div style='float: left; width: 100%; border: solid 0px green;'> " & _
                        "<div style='float: left; width: 92px; height: 120px;border: solid 0px red; background-image:url(/images/images/says_foto_bg.gif); " & _
                        " margin-right: 7px;'>" & _
                        "<div style='float: left; width: 75px; margin-left: 7px; *margin-left: 3px; margin-top: 10px;height: auto; border: dotted 0px gray;'> " & _
                        "<center><img src='/StdImages/Thumb/" & GetImageNameOfUser(ds.Tables(0).Rows(I)("UserId").ToString, ds.Tables(0).Rows(I)("Role").ToString) & "' border='1' /></center>" & _
                        "</div> </div>" & _
                        "On " & ds.Tables(0).Rows(I)("QDate").ToString & "<br> <b>" & GetNameOfUser(ds.Tables(0).Rows(I)("UserId").ToString, ds.Tables(0).Rows(I)("Role").ToString) & "</b> asks <br>" & _
                        ds.Tables(0).Rows(I)("Question").ToString & _
                        "</div>"
        End If

        GetLatestQuestion = MyData
        Adapter = Nothing

    End Function

    Public Function GetParentUserID_fromMobile(ByVal MobileNO As String, ByVal YrId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Usernm As String = ""
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select ParentUser From StudentDetails where ContactMob='" & MobileNO & "' and YrId=" & YrId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If IsDBNull(ds.Tables(0).Rows(i)("ParentUser").ToString) = False Then
                Usernm += ds.Tables(0).Rows(i)("ParentUser").ToString & ","
            Else
                Usernm += "0,"
            End If
        Next
        Try
            If Len(Usernm) > 0 Then
                Usernm = Mid(Usernm, 1, Len(Usernm) - 1)
            End If
        Catch ex As Exception

        End Try
        GetParentUserID_fromMobile = Usernm

    End Function
    Public Function GetParentUserName_fromMobile(ByVal MobileNO As String, ByVal YrId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Usernm As String = ""
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select ContactPerson From StudentDetails where ContactMob='" & MobileNO & "' and YrId=" & YrId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            If IsDBNull(ds.Tables(0).Rows(0)("ContactPerson").ToString) = False Then
                Usernm += ds.Tables(0).Rows(0)("ContactPerson").ToString & ","
            Else
                Usernm += "0,"
            End If
        Else
            Usernm += "0,"
        End If
        Try
            If Len(Usernm) > 0 Then
                Usernm = Mid(Usernm, 1, Len(Usernm) - 1)
            End If
        Catch ex As Exception

        End Try
        GetParentUserName_fromMobile = Usernm

    End Function

    Public Function GetTeachersUserID_fromMobile(ByVal MobileNO As String, ByVal YrId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Usernm As String = ""
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select LoginID From Teachers where Mobile='" & MobileNO & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If IsDBNull(ds.Tables(0).Rows(i)("LoginID").ToString) = False Then
                Usernm += ds.Tables(0).Rows(i)("LoginID").ToString & ","
            Else
                Usernm += "0,"
            End If
        Next
        Try
            If Len(Usernm) > 0 Then
                Usernm = Mid(Usernm, 1, Len(Usernm) - 1)
            End If
        Catch ex As Exception

        End Try
        GetTeachersUserID_fromMobile = Usernm

    End Function
    Public Function GetTeacharUsername_fromMobile(ByVal MobileNO As String, ByVal YrId As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Usernm As String = ""
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select Name From Teachers where Mobile='" & MobileNO & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            If IsDBNull(ds.Tables(0).Rows(0)("Name").ToString) = False Then
                Usernm += ds.Tables(0).Rows(0)("Name").ToString & ","
            Else
                Usernm += "0,"
            End If
        Else
            Usernm += "0,"
        End If
        Try
            If Len(Usernm) > 0 Then
                Usernm = Mid(Usernm, 1, Len(Usernm) - 1)
            End If
        Catch ex As Exception

        End Try
        GetTeacharUsername_fromMobile = Usernm

    End Function

    Public Function CopyBulkData(ByVal Dt As DataTable, ByVal TabName As String) As Boolean
        Dim bulkCopy As SqlBulkCopy = New SqlBulkCopy(Con)
        bulkCopy.DestinationTableName = TabName
        bulkCopy.BulkCopyTimeout = 600
        Try
            bulkCopy.WriteToServer(Dt)
            Dt = Nothing
            bulkCopy.Close()
            Return True
        Catch ex As Exception
            Return False
            Console.WriteLine(ex.Message)
        Finally
            Dt = Nothing
            bulkCopy.Close()
        End Try
    End Function
    Public Sub CreateTeacherList_ForIncharge(ByRef lbl As Label, ByVal myid As String, ByVal Incharge As Integer, ByVal TeacherType As Integer)
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim dv, dvopen As Integer
        If TeacherType = 1 Then
            selectCmd = "SELECT   distinct (TeacherId), firstName,LoginID,Photo  from InchargeTimeTableView where loginid <> '" & myid & "' and  classid in (SELECT distinct (ClassId) FROM InchargeClassView where  TeacherID= " & Incharge & ")"
        Else
            selectCmd = "SELECT *   FROM Teachers where Active=1 order by Slno"
        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = ""
        dv = 1
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If dv = 1 Then
                lbl.Text += "<div style=' padding:3px;float:left;  height:auto;border: dotted 0px gray; margin-top:7px; margin-left:7px; margin-bottom:7px;'>"
                dvopen = 1
            End If
            lbl.Text += "<div style='float:left; width:75px; height:auto;border: dotted 0px gray; margin:5px;background-color:#DEDEDE;padding-top:5px;'>"
            lbl.Text += "<a href='PreviewTeacher.aspx?Id=" & ds.Tables(0).Rows(i)("LoginID").ToString() & "' style='text-decoration:none;'> <center><img src='/StdImages/Thumb/" & ds.Tables(0).Rows(i)("Photo").ToString() & "' border='1' style='text-decoration:none;border:1px solid gray;' /> <br/>" & ds.Tables(0).Rows(i)("FirstName").ToString() & "</center></a>"
            lbl.Text += "</div>"
            dv = dv + 1
            If dv = 4 Then
                lbl.Text += "</div>"
                dv = 1
                dvopen = 0
            End If
        Next i
        If dvopen = 1 Then
            lbl.Text += "</div>"
        End If

    End Sub
    
    Public Sub CreateDeliAttendenceReportForIncharge(ByRef lbl As Label, ByVal YrId As Integer, ByVal Fordate As Date, ByVal Incharge As Integer)
        Dim I, J As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim TP, TA, TL, T As Integer

        selectCmd = "SELECT distinct (ClassId), Class FROM InchargeClassView where  TeacherID=" & Incharge & " AND (Yrid = " & YrId & ") order by ClassId"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        lbl.Text = "<table cellpadding='0' cellspacing='0' width='98%' border='1' style='border: 1px solid #C0C0C0;border-collapse: collapse;'>"
        lbl.Text += "<headertemplate><TR bgcolor='Gainsboro' ><th>Class</th><th>Total (Present)</th><th>Total (Absent)</th><th>Total (Leave)</th><th>Total</th></tr></headertemplate>"

        For I = 0 To ds.Tables(0).Rows.Count - 1
            TP = Get_Total_Att(ds.Tables(0).Rows(I)("CLassID").ToString, Fordate, YrId, 1)
            TA = Get_Total_Att(ds.Tables(0).Rows(I)("CLassID").ToString, Fordate, YrId, 2)
            TL = Get_Total_Att(ds.Tables(0).Rows(I)("CLassID").ToString, Fordate, YrId, 3)
            T = TP + TA + TL
            If T <> 0 Then
                lbl.Text += "<TR><td>" & ds.Tables(0).Rows(I)("Class").ToString & "</td><td>" & TP & "</td><td>" & TA & "</td><td>" & TL & "</td><td>" & T & "</td></tr>"
            Else
                lbl.Text += "<TR style='background-color: #FF8282;'><td>" & ds.Tables(0).Rows(I)("Class").ToString & "</td><td>" & TP & "</td><td>" & TA & "</td><td>" & TL & "</td><td>" & T & "</td></tr>"
            End If

        Next
        lbl.Text += " </table>"
    End Sub
    Public Function GetLeaveApplicationsForIncharge(ByVal Type As Integer, ByVal Incharge As Integer, ByVal YrId As Integer) As DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  *  FROm LeaveApplicationView where IsAnswered=" & Type & "  and ClassID in (SELECT (ClassId) FROM InchargeClassView where  TeacherID=" & Incharge & " AND Yrid = " & YrId & ") order by AplicationID"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetLeaveApplicationsForIncharge = ds
        Adapter = Nothing
    End Function
    Public Function GetEntryStatuse(ByVal Stause As Integer) As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random

        selectCmd = "Select * from Ecare_SchoolDetails"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count >= 0 Then
            Stause = 0
        Else
            Stause = 1
        End If
        Adapter = Nothing
    End Function
    Public Function GetLastbookTransactiondate() As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "select top 1 uploadeddate from LibIssueAndReturn order by uploadeddate desc"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetLastbookTransactiondate = ds.Tables(0).Rows(0)("uploadeddate").ToString
        Else
            GetLastbookTransactiondate = "N/A"
        End If

        Adapter = Nothing
    End Function
    Public Function GetLastFeeTransactiondate() As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "select top 1 Date_Time from ReceiptMaster order by Date_Time desc"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GetLastFeeTransactiondate = ds.Tables(0).Rows(0)("Date_Time").ToString
        Else
            GetLastFeeTransactiondate = "N/A"
        End If

        Adapter = Nothing
    End Function
    Public Function GetFormatDate(ByVal strdate As String) As System.String
        Try
            If IsNothing(strdate) = True Then
                Return ""
            Else
                Return Convert.ToDateTime(strdate).ToString("dd, MMM yyyy")

            End If
        Catch ex As Exception
            Return ex.Message.ToString()
        End Try
    End Function
    Public Function GetFormatTime(ByVal strdate As String) As System.String
        Try
            If IsNothing(strdate) = True Then
                Return ""
            Else
                Return Convert.ToDateTime(strdate).ToShortTimeString()

            End If
        Catch ex As Exception
            Return ex.Message.ToString()
        End Try
    End Function
    Public Function GetPNumberByClassId(ByVal ClasId As Integer, ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "select StContact,fathername from student_view where stclass='" & ClasId & "' and YrId='" & YrId & "' And Active=1"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetPNumberByClassId = ds
    End Function
    Public Function GetAbsentStudents(ByVal Yrid As Integer, ByVal ClassId As Integer, ByVal todaydate As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If ClassId > 0 Then
            selectCmd = "select * from StudentDetails INNER JOIN  Attendence ON StudentDetails.YrId = Attendence.YrId AND StudentDetails.StClass = Attendence.CLassID and StudentDetails.YrId=" & Yrid & " and StudentDetails.Active=1 and Attendence.Date ='" & todaydate & "' and Attendence.Attandence=2  and StudentDetails.StClass=" & ClassId
        Else
            selectCmd = "select * from StudentDetails INNER JOIN  Attendence ON StudentDetails.YrId = Attendence.YrId AND StudentDetails.StClass = Attendence.CLassID and StudentDetails.YrId=" & Yrid & " and StudentDetails.Active=1 and Attendence.Date ='" & todaydate & "' and Attendence.Attandence=2  and StudentDetails.StClass=" & ClassId


        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAbsentStudents = ds
    End Function
    Public Function GetStudentsMailId(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "select ContactEmail  from StudentDetails  where YrId=" & Yrid & " and Active=1  and StClass=" & ClassId
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStudentsMailId = ds
    End Function
    Public Function GetBirthdayAlert(ByVal BirthDate As Date, ByVal Birth_OF_M_F_S As Integer, ByVal Yrid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Birth_OF_M_F_S = 1 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(Motherdob)= day('" & BirthDate & "') and month(Motherdob)= month('" & BirthDate & "') "
        ElseIf Birth_OF_M_F_S = 2 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(FatherDob)= day('" & BirthDate & "') and month(FatherDob)= month('" & BirthDate & "') "
        ElseIf Birth_OF_M_F_S = 3 Then
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(StDOB)= day('" & BirthDate & "') and month(StDOB)= month('" & BirthDate & "') "
        ElseIf Birth_OF_M_F_S = 4 Then
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
              " WHERE Active=1  and day(DOB)= day('" & BirthDate & "') and month(DOB)= month('" & BirthDate & "') "


        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If Birth_OF_M_F_S = 1 Then
            GetBirthdayAlert = "<span style='float:right; width:6%;  font-weight:bold;'> " & ds.Tables(0).Rows.Count & "</span>"
        ElseIf Birth_OF_M_F_S = 2 Then
            GetBirthdayAlert = "<span style='float:right; width:6%;  font-weight:bold;'> " & ds.Tables(0).Rows.Count & "</span>"
        ElseIf Birth_OF_M_F_S = 3 Then
            GetBirthdayAlert = "<span style='float:right; width:6%;  font-weight:bold;'> " & ds.Tables(0).Rows.Count & "</span>"
        ElseIf Birth_OF_M_F_S = 4 Then
            GetBirthdayAlert = "<span style='float:right; width:6%;  font-weight:bold;'> " & ds.Tables(0).Rows.Count & "</span>"

        End If
    End Function
    Public Function GetAnniversaryAlert(ByVal Anniversary_Date As Date, ByVal Anniversary_OF_T_P As Integer, ByVal Yrid As Integer) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If Anniversary_OF_T_P = 1 Then 'Parent
            selectCmd = " SELECT ViewStudentMstClass.*,ParentUser as LoginId,ContactPerson as UserName, ROW_NUMBER() OVER(order by StClass,RollNo,StName) AS rowNo  FROM ViewStudentMstClass" & _
              " WHERE YrId=" & Yrid & " and day(DateOfanniversary)= day('" & Anniversary_Date & "') and month(DateOfanniversary)= month('" & Anniversary_Date & "') "
        ElseIf Anniversary_OF_T_P = 2 Then 'For Teacher
            selectCmd = " SELECT Teachers.*,LoginID as LoginId,Name as UserName, ROW_NUMBER() OVER(order by Slno) AS rowNo  FROM Teachers" & _
                        " WHERE Active=1  and day(DoAnniversary)= day('" & Anniversary_Date & "') and month(DoAnniversary)= month('" & Anniversary_Date & "') "

        End If

        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        If Anniversary_OF_T_P = 1 Then
            GetAnniversaryAlert = "" & ds.Tables(0).Rows.Count & ""
        ElseIf Anniversary_OF_T_P = 2 Then
            GetAnniversaryAlert = "" & ds.Tables(0).Rows.Count & ""

        End If
    End Function
    Public Function GetTerm(ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT * FROM TermMst where YrId=" & YrId & " order by tid"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetTerm = ds
    End Function
    Public Function GetAllAbsentStudents(ByVal Yrid As Integer, ByVal ClassId As Integer, ByVal todaydate As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        If ClassId > 0 Then
            selectCmd = "SELECT * FROM  dbo.ViewStudentMstClass INNER JOIN dbo.Attendence ON dbo.ViewStudentMstClass.YrId = dbo.Attendence.YrId AND dbo.ViewStudentMstClass.StID = dbo.Attendence.StId AND ViewStudentMstClass.StClass = Attendence.ClassID where ViewStudentMstClass.StClass =" & ClassId & " and ViewStudentMstClass.Active =1 and Attendence.Date ='" & todaydate & "' and Attendence.Attandence=2 and ViewStudentMstClass.YrId=" & Yrid & ""
        Else
            selectCmd = "SELECT * FROM  dbo.ViewStudentMstClass INNER JOIN dbo.Attendence ON dbo.ViewStudentMstClass.YrId = dbo.Attendence.YrId AND dbo.ViewStudentMstClass.StID = dbo.Attendence.StId AND ViewStudentMstClass.StClass = Attendence.ClassID where ViewStudentMstClass.StClass =" & ClassId & " and ViewStudentMstClass.Active =1 and Attendence.Date ='" & todaydate & "' and Attendence.Attandence=2 and ViewStudentMstClass.YrId=" & Yrid & ""


        End If
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllAbsentStudents = ds
    End Function
End Class
