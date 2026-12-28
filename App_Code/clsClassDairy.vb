Imports Microsoft.VisualBasic
Imports System.Data.OleDb
Imports System.Data
Imports System.Data.SqlClient

Public Class clsClassDairy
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
                    " TimeTable.ClassId=" & classid & " and TimeTable.Peroid=" & Period & " and TimeTable.Day=" & day & " and YrId=" & YrId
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
                Str += "<span style='color:#61A4CF;'><b>" & ds.Tables(0).Rows(I)("SubjectName").ToString() & "<b></span><br><span style='color:#F8C335;'><b>" & ds.Tables(0).Rows(I)("Class").ToString() & "</b></span><br>"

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
                dellnk = dellnk & " / " & "<a href='TimeTablenew.aspx?DT=" & ds.Tables(0).Rows(i)("tid").ToString() & "' onclick=return confirm('Are you sure you want to delete this record?')> Delete </a>"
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
                GetSubjectImage = "<img src='/StudentImages/" & ds.Tables(0).Rows(0)("SubPhoto").ToString() & "' />"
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
                GetTeacherImage = "<img src='/StudentImages/" & ds.Tables(0).Rows(0)("Photo").ToString() & "' />"
            Else
                GetTeacherImage = " "
            End If

        Catch ex As Exception
            GetTeacherImage = ""
        End Try

    End Function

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
                tmpString = tmpString & "<span class='PagerCurPage'>" & i.ToString & "</span>"
            Else
                tmpString = tmpString & "<span class='PagerPageLink'><a href='" & curQueryString & "Page=" & i.ToString & "'>" & i.ToString & "</a></span>"
            End If
            '  Counter = Counter + 1

        Next



        If curPage > 1 Then

            tmpString = "<span class='PagerPrevious'><a href='" & curQueryString & "Page=" & (curPage - 1).ToString & "'>Previous</a></span>" & tmpString
            tmpString = "<span class='Pagerfirst'><a href='" & curQueryString & "Page=1'>First</a></span>" & tmpString
        Else


            tmpString = "<span class='PagerPreviousDisabled'>Previous</span>" & tmpString
            tmpString = "<span class='PagerPreviousDisabled'>First</span>" & tmpString
        End If



        If Not curPage = lastpage Then
            tmpString = tmpString & "<span class='PagerNext'><a href='" & curQueryString & "Page=" & (curPage + 1).ToString & "'>Next</a></span>"
            tmpString = tmpString & "<span class='PagerNext'><a href='" & curQueryString & "Page=" & lastpage & "'>Last</a></span>"
        Else

            tmpString = tmpString & "<span class='PagerNextDisabled'>Next</span>"
            tmpString = tmpString & "<span class='PagerNextDisabled'>Last</span>"
        End If

        If TotalCount = 0 Then
            tmpString = "<span class='PagerPreviousDisabled'>Previous</span>"
            tmpString = tmpString & "<span class='PagerPreviousDisabled'>First</span>"
            tmpString = tmpString & "<span class='PagerNextDisabled'>Next</span>"
            tmpString = tmpString & "<span class='PagerNextDisabled'>Last</span>"
        End If


        Return tmpString

    End Function
    Public Function BuildPager_short(ByVal TotalCount As Integer, ByVal curPage As Integer, ByVal PageCounterLimit As Integer, ByVal NumberfRowsInpage As Integer) As String
        Dim start, endn As Integer
        Dim Counter As Integer = 1
        Dim lastpage As Integer
        If (TotalCount \ NumberfRowsInpage) = (TotalCount / NumberfRowsInpage) Then
            lastpage = TotalCount \ NumberfRowsInpage
        Else
            lastpage = (TotalCount \ NumberfRowsInpage) + 1
        End If


        If curPage + PageCounterLimit >= lastpage Then
            If lastpage <= PageCounterLimit Then
                start = 1
                endn = lastpage
            Else
                start = lastpage - PageCounterLimit
                endn = lastpage
            End If
        Else

            '------------ for shifting sloat wize demine the start of a sloat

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
        Next
        Return tmpString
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
    Public Function GetAll_ActivitybyTeacher(ByVal TeacherID As Integer, ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select * From Ecare_ActivityByTeacher where TeacherID=" & TeacherID & " and YrID=" & YrId & "  order by SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Return ds
    End Function
    Public Function GetAll_ActivitybyTeacherForIncharge(ByVal Incharge As Integer, ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select *, ROW_NUMBER() OVER (ORDER BY Id Desc) AS rowNo from EcareActivityByTeacherView where TeacherId in (select distinct(TeacherId) from InchargeTimeTableView where classid in (SELECT distinct (ClassId) FROM InchargeClassView where  TeacherID=" & Incharge & "))"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Return ds
    End Function
    Public Function GetAll_ActivitybyTeacherForPrinciple(ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select *, ROW_NUMBER() OVER (ORDER BY Id Desc) AS rowNo from EcareActivityByTeacherView "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Return ds
    End Function
    Public Function GetAll_ActivitybyTeacherForStu(ByVal ClassId As String, ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select *, ROW_NUMBER() OVER (ORDER BY Date) AS rowNo From Ecare_ActivityByTeacher where ClassId like ('%," & ClassId & ",%') and YrId=  " & YrId & "  order by SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Return ds
    End Function
    Public Function GetAll_ResponsibilityOfTeacher(ByVal TeacherID As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select * From Ecare_AdditionalResponsibility where TeacherID='" & TeacherID & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Return ds
    End Function
    Public Function GetAll_ReferencebookByTeacher(ByVal TeacherID As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select * From Ecare_ReferenceBook where TeacherID='" & TeacherID & "' order by SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Return ds
    End Function
    Public Function GetAll_ReferencebookByTeacherForStu(ByVal ClassId As String, ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select *, ROW_NUMBER() OVER (ORDER BY ID) AS rowNo From Ecare_ReferenceBook where ClassId like ('%," & ClassId & ",%') and YrId=  " & YrId & " "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        Return ds
    End Function
    Public Function GetActiveAcadmicYear() As Integer
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "SELECT  *  FROm AcadmicYear where IsCur=1"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetActiveAcadmicYear = ds.Tables(0).Rows(0)("YrID").ToString
        Adapter = Nothing
    End Function
    Public Sub GetThought_ForTeacher(ByRef lbl As Label, ByVal teacherID As String)
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "Select TOP 1 * from Ecare_ThoughtbyTeacher where TeacherID='" & teacherID & "' ORDER BY thoughtId desc"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)

        If ds.Tables(0).Rows.Count >= 1 Then
            thought = rnd.Next(0, ds.Tables(0).Rows.Count)
            lbl.Text = ds.Tables(0).Rows(thought)("ThoughtTxt")
        Else
            lbl.Text = "Thought is not available"
        End If
        Adapter = Nothing
    End Sub

    Public Function GetThoughts(ByVal TeacherID As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select TOP 1 * from Ecare_ThoughtbyTeacher where TeacherID='" & TeacherID & "' ORDER BY thoughtId desc"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetThoughts = ds
    End Function
    Public Function GetIndianDateTime() As DateTime
        Dim timeUtc As DateTime = System.DateTime.UtcNow
        Dim cstZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
        Dim cstTime As DateTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, cstZone)
        GetIndianDateTime = cstTime
    End Function
    Public Function GetQuestionBy_Teacher(ByVal YrId As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Ecare_RecommendedQue_View where YrId='" & YrId & "' and TeacherID='" & TeacherID & "' ORDER BY SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetQuestionBy_Teacher = ds
    End Function
    Public Function GetQuestionBy_Class(ByVal YrId As Integer, ByVal ClassID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Ecare_RecommendedQue_View where YrId='" & YrId & "' and ClassId='" & ClassID & "' ORDER BY SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetQuestionBy_Class = ds
    End Function
    Public Function GetQuestionBy_ClassForStu(ByVal ClassId As Integer, ByVal YrId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select *, ROW_NUMBER() OVER (ORDER BY SlNo ) AS rowNo from Ecare_RecommendedQue_View where ClassId =  " & ClassId & " and YrId= " & YrId & ""
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetQuestionBy_ClassForStu = ds
    End Function
    Public Function GetPTMRecordBy_Teacher(ByVal YrId As Integer, ByVal TeacherID As Integer, ByVal ClassID As Integer, ByVal PTMId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from EcarePTMRecordPreView where YrId='" & YrId & "' and TeacherID='" & TeacherID & "' and ClassID='" & ClassID & "'  and PTMID='" & PTMId & "'  ORDER BY StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetPTMRecordBy_Teacher = ds
    End Function
    Public Function GetPTMRecordFor_Admin(ByVal YrId As Integer, ByVal ClassID As Integer, ByVal PTMId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from EcarePTMRecordPreView where YrId='" & YrId & "'  and ClassID='" & ClassID & "'  and PTMID='" & PTMId & "'  ORDER BY StName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetPTMRecordFor_Admin = ds
    End Function
    Public Function GetSyllabusBy_Teacher(ByVal YrId As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Ecare_SyllabusByTeacherView where YrId=" & YrId & " and TeacherID=" & TeacherID
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabusBy_Teacher = ds
    End Function
    Public Function GetWeeklyPlanBy_Teacher(ByVal YrId As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Ecare_WeeklyTeachingPlanView where YrId=" & YrId & " and TeacherID= '" & TeacherID & "' order by SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetWeeklyPlanBy_Teacher = ds
    End Function
    Public Function GetWeeklyPlanBy_Class(ByVal YrId As Integer, ByVal ClassID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Ecare_WeeklyTeachingPlanView where YrId=" & YrId & " and ClassId= '" & ClassID & "' order by SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetWeeklyPlanBy_Class = ds
    End Function
    Public Function GetAssignmentMST_Teacher(ByVal YrId As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from AssignmentMST_View where YrId=" & YrId & " and TeacherID=" & TeacherID & "  order by SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignmentMST_Teacher = ds
    End Function
    Public Function GetAssignmentMST_ForStu(ByVal YrId As Integer, ByVal ClassID As Integer, ByVal SubId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet

        selectCmd = "Select* ,ROW_NUMBER() OVER (order by SlNo) AS rowNo from AssignmentMST_View  where YrId=" & YrId & " and ClassID=" & ClassID & " and subjectID=" & SubId & " "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignmentMST_ForStu = ds
    End Function
    Public Function GetSyllabus(ByVal YrID As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabus = ds
    End Function
    Public Function GetSyllabusForAdmin(ByVal YrID As Integer, ByVal ClassID As Integer, ByVal SubjectId As Integer, ByVal Term As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        'selectCmd = "Select  * from Syllabus where YrId=" & YrID & " and ClassID=" & ClassID & "  and SubjectId=" & SubjectId & " and tid = '" & Term & "' "
        selectCmd = "SELECT SubjectName,Class_Name +'-'+Section as Class,term as Term,View_Syllabus_new.* FROM View_Syllabus_new where YrId=" & YrID & " and ClassID=" & ClassID & "  and SubjectId=" & SubjectId & " and tid = '" & Term & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabusForAdmin = ds
    End Function
    Public Function GetSyllabusForAdminSub(ByVal YrID As Integer, ByVal ClassID As Integer, ByVal SubjectId As Integer, ByVal Term As String, ByVal STearm As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "SELECT SubjectName,Class_Name +'-'+Section as Class,term as Term FROM View_Syllabus_new where YrId=" & YrID & " and ClassID=" & ClassID & "  and SubjectId=" & SubjectId & " and Tearm = '" & Term & "' and SubTearm='" & STearm & "' "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSyllabusForAdminSub = ds
    End Function
    Public Function GetSubjectofClassForAdmin(ByVal YrID As Integer, ByVal ClassID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from TeacherClass where YrId=" & YrID & " and ClassID=" & ClassID & ""
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSubjectofClassForAdmin = ds
    End Function
    Public Function GetSubjectForAdminSub(ByVal YrID As Integer, ByVal ClassID As Integer, ByVal Subject As String) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  distinct Tearm from Ecare_SyllabusByTeacherView where YrId=" & YrID & " and ClassID=" & ClassID & " and SubjectName='" & Subject & "' "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetSubjectForAdminSub = ds
    End Function
    Public Function GetPTM() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select   * from Ecare_PTMRecordMST  ORDER BY SlNo"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetPTM = ds
    End Function
    Public Function GetPTMToClass() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "select *  from Ecare_PTMRecordDTLView"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetPTMToClass = ds
    End Function
    Public Function GetAssignmentRpt(ByVal YrId As Integer, ByVal ClassId As Integer, ByVal SubjectId As Integer, ByVal AsgID As Integer, ByVal TeacherID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from Ecare_AssignmentView where YrId='" & YrId & "' and TeacherID='" & TeacherID & "' and  SubID='" & SubjectId & "' and AsID='" & AsgID & "' and ClassID='" & ClassId & "' Order By StName "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignmentRpt = ds
    End Function
    Public Function GetAssignmentRptForAdmin(ByVal YrId As Integer, ByVal ClassId As Integer, ByVal SubjectId As Integer, ByVal AsgID As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from AssignmentReportView where YrId='" & YrId & "'  and  SubID='" & SubjectId & "' and AssignID='" & AsgID & "' and ClassID='" & ClassId & "' Order By StName "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignmentRptForAdmin = ds
    End Function
    Public Function GetAssignmentRptForStu(ByVal YrId As Integer, ByVal ClassId As Integer, ByVal SubjectId As Integer, ByVal AsgID As Integer, ByVal StuId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * from AssignmentReportView where YrId='" & YrId & "'  and  SubID='" & SubjectId & "' and AssignID='" & AsgID & "' and ClassID='" & ClassId & "' and StID=" & StuId & " Order By StName "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAssignmentRptForStu = ds
    End Function
    Public Function GetStudentsOfclassForPTM(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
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
            selectCmd += "Class.Class_Name + ' ' + Class.Section AS Class "
            selectCmd += "FROM StudentDetails INNER JOIN "
            selectCmd += " Class ON StudentDetails.YrId = Class.YrId AND StudentDetails.StClass = Class.CLassID and StudentDetails.YrId=" & Yrid & " and StudentDetails.Active=1 and StudentDetails.StClass=" & ClassId & ""
            selectCmd += "order by StudentDetails.StName "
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
        GetStudentsOfclassForPTM = ds
    End Function
    Public Function GetStudentsOfclassForAssignment(ByVal Yrid As Integer, ByVal ClassId As Integer) As Data.DataSet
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
            selectCmd += "Class.Class_Name + ' ' + Class.Section AS Class "
            selectCmd += "FROM StudentDetails INNER JOIN "
            selectCmd += " Class ON StudentDetails.YrId = Class.YrId AND StudentDetails.StClass = Class.CLassID and StudentDetails.YrId=" & Yrid & " and StudentDetails.Active=1 and StudentDetails.StClass=" & ClassId & ""
            selectCmd += "order by StudentDetails.StName "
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
        GetStudentsOfclassForAssignment = ds
    End Function
    Public Function GetTeacherNameByID(ByVal FieldName As String, ByVal SecondField As String, ByVal TeacherID As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        'Dim thought As Integer
        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & " " & SecondField & "  FROM Teachers where SId='" & TeacherID & "' "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetTeacherNameByID = ds.Tables(0).Rows(0)(0).ToString
        Adapter = Nothing

    End Function
    Public Function GetStID_ofStudent(ByVal FieldName As String, ByVal loginName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROM ViewStudentMstClass where STLoginID='" & loginName & "' "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStID_ofStudent = ds.Tables(0).Rows(0)(0).ToString
        Adapter = Nothing
    End Function
    Public Function GetStID_ofStuForParent(ByVal FieldName As String, ByVal loginName As String) As String
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "SELECT  " & FieldName & "  FROM ViewStudentMstClass where ParentUser='" & loginName & "' "
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStID_ofStuForParent = ds.Tables(0).Rows(0)(0).ToString
        Adapter = Nothing
    End Function
    Public Function GetStID_ofStuForParentNew(ByVal YrId As Integer, ByVal ClassId As Integer) As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        Dim rnd As New Random
        selectCmd = "SELECT * FROM  ViewStudentMstClass where YrId='" & YrId & "' and  StClass='" & ClassId & "'"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetStID_ofStuForParentNew = ds

    End Function

    Public Function GetAllIncharge() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select  * ,ROW_NUMBER() OVER (order by InchargeID) AS rowNo from Incharge"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllIncharge = ds

    End Function
    Public Function GetAllteacher() As Data.DataSet
        Dim cmd As SqlCommand
        Dim selectCmd As String
        Dim Adapter As New SqlDataAdapter
        Dim ds As New DataSet
        selectCmd = "Select Name, SId FROM Teachers    order by FirstName"
        cmd = New SqlCommand(selectCmd, Con)
        Adapter.SelectCommand = cmd
        Adapter.Fill(ds)
        GetAllteacher = ds

    End Function
End Class
