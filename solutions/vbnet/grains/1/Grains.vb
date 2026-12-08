Public Module Grains
   Public Function Square(ByVal n As Integer) As ULong
      If n <= 0 OrElse n > 64 Then
         Throw New ArgumentOutOfRangeException
      End If
      Return Math.Pow(2, n - 1)
   End Function

   Public Function Total() As ULong
      Dim amount As ULong = 0

      For i As Integer = 1 To 64
         amount += Square(i)
      Next

      Return amount
   End Function
End Module