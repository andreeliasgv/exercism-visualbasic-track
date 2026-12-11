Public Module NucleotideCount
   Public Function Count(ByVal sequence As String) As IDictionary(Of Char, Integer)
      Dim result As New Dictionary(Of Char, Integer) From {
         {"A"c, 0},
         {"C"c, 0},
         {"G"c, 0},
         {"T"c, 0}
      }

      For Each character As Char In sequence.ToUpper()

         If Not result.Keys.Contains(character) Then
            Throw New ArgumentException("Invalid nucleotides sequence")
         End If

         result(character) += 1
      Next

      Return result
   End Function
End Module