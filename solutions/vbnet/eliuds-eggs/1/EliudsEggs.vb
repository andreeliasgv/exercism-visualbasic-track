Public Module EliudsEggs
   Public Function EggCount(ByVal number As Integer) As Integer
      Dim binaryString As String = Convert.ToString(number, 2)
      Dim eggsCount As Integer = 0

      For Each character As Char In binaryString
         If character = "1" Then
            eggsCount += 1
         End If
      Next

      Return eggsCount
   End Function
End Module