Public Enum Classification
   Perfect
   Abundant
   Deficient
End Enum

Public Module PerfectNumbers
   Public Function Classify(ByVal number As Integer) As Classification
      If number <= 0 Then
         Throw New ArgumentOutOfRangeException("Number must be greater than zero.")
      End If

      Dim divisors As New List(Of Integer)

      For actualNumber As Integer = 1 To number - 1
         If number Mod actualNumber = 0 Then
            divisors.Add(actualNumber)
         End If
      Next

      Select Case divisors.Sum()
         Case number
            Return Classification.Perfect
         Case > number
            Return Classification.Abundant
         Case < number
            Return Classification.Deficient
         Case Else
            Throw New Exception
      End Select
   End Function
End Module