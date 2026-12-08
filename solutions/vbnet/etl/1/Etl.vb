Public Module Etl
    Public Function Transform(ByVal old As Dictionary(Of Integer, String())) As Dictionary(Of String, Integer)
      Dim actual As New Dictionary(Of String, Integer)

      For Each key As Integer In old.Keys
         For Each letter As String In old(key)
            actual.Add(letter.ToLower(), key)
         Next
      Next

      Return actual
   End Function
End Module
