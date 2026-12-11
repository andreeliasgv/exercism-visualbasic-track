Public Module ProteinTranslation
   Public Function Proteins(ByVal strand As String) As String()
      strand = strand.ToUpper()

      Dim codons As New Dictionary(Of String, String())
      codons.Add("Methionine", {"AUG"})
      codons.Add("Phenylalanine", {"UUU", "UUC"})
      codons.Add("Leucine", {"UUA", "UUG"})
      codons.Add("Serine", {"UCU", "UCC", "UCA", "UCG"})
      codons.Add("Tyrosine", {"UAU", "UAC"})
      codons.Add("Cysteine", {"UGU", "UGC"})
      codons.Add("Tryptophan", {"UGG"})
      codons.Add("STOP", {"UAA", "UAG", "UGA"})

      Dim codonList As New List(Of String)
      Dim aminoAcids As New List(Of String)

      While strand.Length > 0 AndAlso Not codons("STOP").Contains(Left(strand, 3))
         codonList.Add(Left(strand, 3))
         strand = strand.Remove(0, 3)
      End While

      For Each codon As String In codonList
         For Each aminoAcid In codons
            If aminoAcid.Value.Contains(codon) Then
               aminoAcids.Add(aminoAcid.Key)
            End If
         Next
      Next

      Return aminoAcids.ToArray()
   End Function
End Module