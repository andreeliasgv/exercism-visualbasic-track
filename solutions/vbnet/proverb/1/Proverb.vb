Public Module Proverb
   Public Function Recite(ByVal subjects As String()) As String()
      If subjects Is Array.Empty(Of String)() Then
         Return subjects
      End If

      Dim result As New List(Of String)

      If subjects.Count() > 1 Then
         For subjectPosition As Integer = 0 To subjects.Length - 2
            result.Add($"For want of a {subjects(subjectPosition)} the {subjects(subjectPosition + 1)} was lost.")
         Next
      End If

      result.Add($"And all for the want of a {subjects(0)}.")

      Return result.ToArray()
   End Function
End Module