public class EmpruntView
{
    public int ID { get; set; }

    // 🔴 AJOUT IMPORTANT
    public int MembreId { get; set; }
    public int LivreId { get; set; }

    public string Membre { get; set; } = string.Empty;
    public string Livre { get; set; } = string.Empty;

    public DateTime? RetourPrevue { get; set; }
    public DateTime? RetourEffectif { get; set; } = null;

    public DateTime? DateReference => RetourEffectif ?? DateTime.Now;

    public decimal Penalty
    {
        get
        {
            if (!DateReference.HasValue || !RetourPrevue.HasValue)
                return 0;

            if (DateReference <= RetourPrevue)
                return 0;

            return (DateReference.Value - RetourPrevue.Value).Days * 1.5m;
        }
    }
}