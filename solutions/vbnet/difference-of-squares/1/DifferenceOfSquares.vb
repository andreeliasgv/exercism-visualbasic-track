Public Module DifferenceOfSquares
    Public Function CalculateSquareOfSum(ByVal max As Integer) As Integer
      Dim sum As Integer = 0

      For i = 1 To max
         sum += i
      Next

      Return sum * sum
   End Function

   Public Function CalculateSumOfSquares(ByVal max As Integer) As Integer
      Dim sum As Integer = 0

      For i = 1 To max
         sum += i * i
      Next

      Return sum
   End Function

   Public Function CalculateDifferenceOfSquares(ByVal max As Integer) As Integer
      Return CalculateSquareOfSum(max) - CalculateSumOfSquares(max)
   End Function
End Module
