using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UA3_ProgrammationBureau.Models
{
    [Table("Categories")]
    public class Categorie
    {
        [Key]
        public int CategorieId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        // Relation N-M : Une catégorie est liée à plusieurs entrées de la table de jointure
        public virtual ICollection<LivreCategorie> LivreCategories { get; set; } = new List<LivreCategorie>();
    }
}