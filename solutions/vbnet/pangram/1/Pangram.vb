Public Module Pangram
   Public Function IsPangram(ByVal input As String) As Boolean
      Dim normalizedInput = Text.RegularExpressions.Regex.Replace(input.ToUpper(), "[^A-Z]", "")
      Dim uniqueWordsCount As Integer = 0

      Dim evaluatedWords As New Text.StringBuilder

      For Each word As Char In normalizedInput
         If Not evaluatedWords.ToString().Contains(word) Then
            uniqueWordsCount += 1
            evaluatedWords.Append(word)
         End If
      Next

      Return uniqueWordsCount = 26
   End Function
End Module