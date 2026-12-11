Public Module ProteinTranslation
   Public Function Proteins(ByVal strand As String) As String()
      strand = strand.ToUpper()

      If strand.Length Mod 3 <> 0 Then
         Throw New ArgumentException("Strand length must be a multiple of 3")
      End If

      Dim codons As New Dictionary(Of String, String)
      codons.Add("AUG", "Methionine")
      codons.Add("UUU", "Phenylalanine")
      codons.Add("UUC", "Phenylalanine")
      codons.Add("UUA", "Leucine")
      codons.Add("UUG", "Leucine")
      codons.Add("UCU", "Serine")
      codons.Add("UCC", "Serine")
      codons.Add("UCA", "Serine")
      codons.Add("UCG", "Serine")
      codons.Add("UAU", "Tyrosine")
      codons.Add("UAC", "Tyrosine")
      codons.Add("UGU", "Cysteine")
      codons.Add("UGC", "Cysteine")
      codons.Add("UGG", "Tryptophan")
      codons.Add("UAA", "STOP")
      codons.Add("UAG", "STOP")
      codons.Add("UGA", "STOP")

      Dim aminoAcids As New List(Of String)

      While strand.Length > 0 AndAlso codons(Left(strand, 3)) <> "STOP"
         aminoAcids.Add(codons(Left(strand, 3)))
         strand = strand.Remove(0, 3)
      End While

      Return aminoAcids.ToArray()
   End Function
End Module