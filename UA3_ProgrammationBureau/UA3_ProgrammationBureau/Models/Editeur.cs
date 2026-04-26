using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UA3_ProgrammationBureau.Models
{
    [Table("Editeurs")]
    public class Editeur
    {
        [Key]
        public int EditeurId { get; set; }

        [Required]
        [StringLength(150)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Adresse { get; set; } = string.Empty;

        public virtual ICollection<Livre> Livres { get; set; } = new List<Livre>();
    }
}