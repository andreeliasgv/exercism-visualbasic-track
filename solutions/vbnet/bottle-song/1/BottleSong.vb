Public Module BottleSong
    Public Function Recite(ByVal startBottles As Integer, ByVal takeDown As Integer) As String

      Dim bottles As New Dictionary(Of Integer, String)

      bottles.Add(0, "no")
      bottles.Add(1, "One")
      bottles.Add(2, "Two")
      bottles.Add(3, "Three")
      bottles.Add(4, "Four")
      bottles.Add(5, "Five")
      bottles.Add(6, "Six")
      bottles.Add(7, "Seven")
      bottles.Add(8, "Eight")
      bottles.Add(9, "Nine")
      bottles.Add(10, "Ten")

      Dim text As String = ""
      Dim currentBottle As Integer = startBottles

      While takeDown > 0

         If currentBottle <= 0 Then
            Exit While
         End If

         text &= $"{bottles(currentBottle)} green bottle{If(currentBottle = 1, "", "s")} hanging on the wall,{vbLf}"
         text &= $"{bottles(currentBottle)} green bottle{If(currentBottle = 1, "", "s")} hanging on the wall,{vbLf}"
         text &= $"And if one green bottle should accidentally fall,{vbLf}"
         text &= $"There'll be {bottles(currentBottle - 1).ToLower()} green bottle{If(currentBottle - 1 = 1, "", "s")} hanging on the wall."

         currentBottle -= 1
         takeDown -= 1

         If takeDown > 0 Then
            text &= vbLf
            text &= vbLf
         End If
      End While

      Return text
   End Function
End Module
