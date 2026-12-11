Public Module LineUp
   Public Function Format(ByVal name As String, ByVal number As Integer) As String
      Dim numberString As String = number.ToString()
      Dim lastTwoDigits As Integer = If(numberString.Length >= 2, Right(numberString, 2), number)
      Dim ordinalSuffix As String

      Select Case numberString(numberString.Length - 1)
         Case "1"
            ordinalSuffix = If(lastTwoDigits <> 11, "st", "th")
         Case "2"
            ordinalSuffix = If(lastTwoDigits <> 12, "nd", "th")
         Case "3"
            ordinalSuffix = If(lastTwoDigits <> 13, "rd", "th")
         Case Else
            ordinalSuffix = "th"
      End Select

      Return $"{name}, you are the {number}{ordinalSuffix} customer we serve today. Thank you!"
   End Function
End Module