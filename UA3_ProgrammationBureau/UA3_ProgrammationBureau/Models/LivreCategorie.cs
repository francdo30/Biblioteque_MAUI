using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UA3_ProgrammationBureau.Models
{
    [Table("LivreCategories")]
    public class LivreCategorie
    {
        // Première partie de la clé composée
        public int LivreId { get; set; }

        [ForeignKey("LivresId")]
        public virtual Livre Livre { get; set; } = null!;

        // Deuxième partie de la clé composée
        public int CategorieId { get; set; }

        [ForeignKey("CategorieId")]
        public virtual Categorie Categorie { get; set; } = null!;
    }
}