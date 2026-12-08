Public Class GradeSchool

   Private Property Students As New Dictionary(Of String, Integer)

   Public Function Add(ByVal student As String, ByVal grade As Integer) As Boolean
      Try
         Students.Add(student, grade)
         Return True
      Catch ex As Exception
         Return False
      End Try
   End Function

   Public Function Roster() As IEnumerable(Of String)
      Dim gradeList As New List(Of Integer)

      For Each grade As Integer In Students.Values
         If Not gradeList.Contains(grade) Then
            gradeList.Add(grade)
         End If
      Next

      gradeList.Sort()

      Dim studentsName As New List(Of String)

      For Each grade As Integer In gradeList
         For Each studentName As String In Me.Grade(grade)
            studentsName.Add(studentName)
         Next
      Next

      Return studentsName
   End Function

   Public Function Grade(ByVal pGrade As Integer) As IEnumerable(Of String)
      Dim students As New List(Of String)

      For Each name In Me.Students.Keys
         If Me.Students(name) = pGrade Then
            students.Add(name)
         End If
      Next

      students.Sort()

      Return students
   End Function
End Class