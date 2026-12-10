Public Module Isogram

   Public Function matchCount(character As Char, word As String) As Integer
      Dim matchesCount As Integer = 0

      For Each _character In word
         If _character = character Then
            matchesCount += 1
         End If
      Next

      Return matchesCount
   End Function
   Public Function IsIsogram(word As String) As Boolean
      Dim filteredWord As String = word.Replace("-", "").Replace(" ", "").ToLower()
      Dim distinctWordList As New List(Of Char)
      For Each character As Char In filteredWord
         If Not distinctWordList.Contains(character) Then
            distinctWordList.Add(character)
         End If
      Next

      For Each distinctWord As Char In distinctWordList
         If matchCount(distinctWord, filteredWord) > 1 Then
            Return False
         End If
      Next

      Return True
   End Function
End Module