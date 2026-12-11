Public Class PhoneNumber
   Public Shared Function Clean(ByVal phoneNumber As String) As String
      phoneNumber = Text.RegularExpressions.Regex.Replace(phoneNumber, "\D", "")

      If phoneNumber.Length < 10 OrElse phoneNumber.Length > 11 Then
         Throw New ArgumentException("Number must be between 10 and 11 digits")
      End If

      If phoneNumber.Length = 11 Then
         If phoneNumber(0) <> "1" Then
            Throw New ArgumentException("Invalid country code")
         End If
         phoneNumber = phoneNumber.Remove(0, 1)
      End If

      If Text.RegularExpressions.Regex.IsMatch(phoneNumber, "^[2-9][0-9]{2}[2-9][0-9]{6}$") Then
         Return phoneNumber
      Else
         Throw New ArgumentException("Invalid area or central code")
      End If
   End Function
End Class