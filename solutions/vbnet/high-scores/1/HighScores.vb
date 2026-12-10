Public Class HighScores
   Private ReadOnly Property ScoresProperty As New List(Of Integer)
   Public Sub New(ByVal scores As List(Of Integer))
      Me.ScoresProperty = scores
   End Sub

   Public Function Scores() As List(Of Integer)
      Return Me.ScoresProperty
   End Function

   Public Function Latest() As Integer
      Return Me.ScoresProperty.Last()
   End Function

   Public Function PersonalBest() As Integer
      Return Me.ScoresProperty.Max()
   End Function

   Public Function PersonalTopThree() As List(Of Integer)
      Dim reverseSortedArray As Array = ScoresProperty.ToArray()
      Array.Sort(reverseSortedArray)
      Array.Reverse(reverseSortedArray)

      Dim topThree As New List(Of Integer)

      If reverseSortedArray.Length <= 3 Then
         For Each score As Integer In reverseSortedArray
            topThree.Add(score)
         Next
      Else
         For i = 0 To 2
            topThree.Add(reverseSortedArray(i))
         Next
      End If

      Return topThree
   End Function
End Class