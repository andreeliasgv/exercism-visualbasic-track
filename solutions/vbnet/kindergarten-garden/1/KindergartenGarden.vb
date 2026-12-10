Public Enum Plant
   Clover
   Grass
   Radishes
   Violets
End Enum

Public Class KindergartenGarden
   Private ReadOnly Property StudentsPositions As New Dictionary(Of String, Integer())
   Private ReadOnly Property Diagram As String()

   Public Sub New(ByVal diagram As String)
      Me.Diagram = diagram.Split(vbLf)

      Me.StudentsPositions.Add("Alice", {0, 1})
      Me.StudentsPositions.Add("Bob", {2, 3})
      Me.StudentsPositions.Add("Charlie", {4, 5})
      Me.StudentsPositions.Add("David", {6, 7})
      Me.StudentsPositions.Add("Eve", {8, 9})
      Me.StudentsPositions.Add("Fred", {10, 11})
      Me.StudentsPositions.Add("Ginny", {12, 13})
      Me.StudentsPositions.Add("Harriet", {14, 15})
      Me.StudentsPositions.Add("Ileana", {16, 17})
      Me.StudentsPositions.Add("Joseph", {18, 19})
      Me.StudentsPositions.Add("Kincaid", {20, 21})
      Me.StudentsPositions.Add("Larry", {22, 23})
   End Sub

   Private Function CharToEnum(character As Char) As Plant
      Select Case character
         Case "C"c
            Return Plant.Clover
         Case "G"c
            Return Plant.Grass
         Case "R"c
            Return Plant.Radishes
         Case "V"c
            Return Plant.Violets
         Case Else
            Throw New ArgumentException()
      End Select
   End Function

   Public Function Plants(ByVal student As String) As IEnumerable(Of Plant)
      Dim studentDiagram As New Text.StringBuilder
      Dim plantsList As New List(Of Plant)

      studentDiagram.Append(Diagram(0)(StudentsPositions(student)(0)))
      studentDiagram.Append(Diagram(0)(StudentsPositions(student)(1)))
      studentDiagram.Append(Diagram(1)(StudentsPositions(student)(0)))
      studentDiagram.Append(Diagram(1)(StudentsPositions(student)(1)))

      For Each character As Char In studentDiagram.ToString()
         plantsList.Add(CharToEnum(character))
      Next

      Return plantsList
   End Function
End Class