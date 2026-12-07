Public Class DndCharacter
   Public ReadOnly Property Strength As Integer
   Public ReadOnly Property Dexterity As Integer
   Public ReadOnly Property Constitution As Integer
   Public ReadOnly Property Intelligence As Integer
   Public ReadOnly Property Wisdom As Integer
   Public ReadOnly Property Charisma As Integer
   Public ReadOnly Property Hitpoints As Integer

   Sub New()
      Me.Strength = Ability()
      Me.Dexterity = Ability()
      Me.Constitution = Ability()
      Me.Intelligence = Ability()
      Me.Wisdom = Ability()
      Me.Charisma = Ability()
      Me.Hitpoints = 10 + Modifier(Me.Constitution)
   End Sub

   Public Shared Function Modifier(ByVal score As Integer) As Integer
      Return Math.Floor((score - 10) / 2)
   End Function

   Public Shared Function Ability() As Integer
      Dim random As New Random()

      Dim dados(3) As Integer

      For i = 0 To dados.Length - 1
         dados(i) = random.Next(1, 7)
      Next

      Array.Sort(dados)

      Return dados(1) + dados(2) + dados(3)
   End Function

   Public Shared Function Generate() As DndCharacter
      Return New DndCharacter()
   End Function
End Class