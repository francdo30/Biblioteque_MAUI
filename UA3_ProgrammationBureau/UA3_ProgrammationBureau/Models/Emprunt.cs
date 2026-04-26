using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UA3_ProgrammationBureau.Models;

[Table("Emprunts")]
public class Emprunt
{
    [Key]
    [Column("Id")]
    public int EmpruntId { get; set; }

    public DateTime DateEmprunt { get; set; }

    public DateTime DateRetourPrevue { get; set; }

    public DateTime? DateRetourEffective { get; set; }

    [Column("LivreId")]
    public int LivreId { get; set; }

    public int MembreId { get; set; }

    [ForeignKey("LivreId")]
    public virtual Livre Livre { get; set; } = null!;

    [ForeignKey("MembreId")]
    public virtual Membre Membre { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PrixTotal { get; set; }

    public string NomMembre =>
        Membre == null ? "" : $"{Membre.Nom} {Membre.Prenom}";
}