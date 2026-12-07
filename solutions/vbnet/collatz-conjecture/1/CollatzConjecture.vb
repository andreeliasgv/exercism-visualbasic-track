Public Module CollatzConjecture
    Public Function Steps(ByVal number As Integer) As Integer

      If number <= 0 Then
         Throw New ArgumentOutOfRangeException()
      End If

      Dim count As Integer = 0

      While number > 1
         If number Mod 2 = 0 Then
            number /= 2
         Else
            number = number * 3 + 1
         End If

         count += 1
      End While

      Return count
   End Function
End Module
