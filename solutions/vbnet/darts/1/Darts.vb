Public Module Darts
    Public Function Score(ByVal x As Double, ByVal y As Double) As Integer
      Dim externalCircleRadius As Double = 10
      Dim middleCircleRadius As Double = 5
      Dim internalCircleRadius As Double = 1

      Dim distanceFromCenter As Double = Math.Sqrt(x * x + y * y)

      Select Case distanceFromCenter
         Case <= internalCircleRadius
            Return 10
         Case <= middleCircleRadius
            Return 5
         Case <= externalCircleRadius
            Return 1
         Case Else
            Return 0
      End Select
   End Function
End Module
