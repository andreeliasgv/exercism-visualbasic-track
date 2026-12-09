Public Module Hamming
   Public Function Distance(ByVal firstStrand As String, ByVal secondStrand As String) As Integer

      If firstStrand.Length <> secondStrand.Length Then
         Throw New ArgumentException("Strands must be the same size.")
      End If

      Dim differencesCount As Integer = 0

      If firstStrand & secondStrand = "" Then
         Return differencesCount
      End If

      For characterPos As Integer = 0 To firstStrand.Length - 1
         If firstStrand(characterPos) <> secondStrand(characterPos) Then
            differencesCount += 1
         End If
      Next
      Return differencesCount
   End Function
End Module