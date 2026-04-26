using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UA3_ProgrammationBureau.Models
{
    [Table("Livres")]
    public class Livre
    {
        [Key]
        [Column("LivresId")] // Force le nom exact de la colonne PK
        public int LivreId { get; set; }

        [Required]
        [StringLength(200)]
        public string Titre { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal PrixLocation { get; set; }

        public bool Disponible { get; set; }

        // --- Clés étrangères ---
        public int AuteursId { get; set; }
        [ForeignKey("AuteursId")]
        public virtual Auteur Auteur { get; set; } = null!;

        public int EditeurId { get; set; }
        [ForeignKey("EditeurId")]
        public virtual Editeur Editeur { get; set; } = null!;

        public int FicheDetailId { get; set; }
        [ForeignKey("FicheDetailId")]
        public virtual FicheDetail FicheDetail { get; set; } = null!;

        // --- Propriétés de navigation ---
        public virtual ICollection<LivreCategorie> LivreCategories { get; set; } = new List<LivreCategorie>();
        public virtual ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
    }
}