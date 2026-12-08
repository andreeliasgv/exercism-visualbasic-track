Imports System.Runtime.InteropServices

Public Module ErrorHandling
   Public Sub HandleErrorByThrowingException()
      Throw New Exception("All exceptions in this function should be handled.")
   End Sub

   Public Function HandleErrorByReturningNullableType(ByVal input As String) As Integer?
      Dim result As Integer = 0

      If Not Integer.TryParse(input, result) Then
         Return Nothing
      End If

      Return result
   End Function

   Public Function HandleErrorWithOutParam(ByVal input As String, <Out> ByRef result As Integer) As Boolean
      Return Integer.TryParse(input, result)
   End Function

   Public Sub DisposableResourcesAreDisposedWhenExceptionIsThrown(ByVal disposableObject As IDisposable)
      Try
         Throw New Exception
      Finally
         disposableObject.Dispose()
      End Try
   End Sub
End Module