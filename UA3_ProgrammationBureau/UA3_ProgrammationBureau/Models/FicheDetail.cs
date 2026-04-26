using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UA3_ProgrammationBureau.Models
{
    [Table("FicheDetails")]
    public class FicheDetail
    {
        [Key]
        public int? FicheDetailId { get; set; } // Le ? est indispensable pour accepter null

        [Required]
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;

        public int NombrePages { get; set; }

        public DateTime DatePublication { get; set; }

        [Required]
        public string Resume { get; set; } = string.Empty;

        // Propriété de navigation inverse pour la relation 1-1
        // C'est ce "Livre" qui est utilisé dans f.Livre
        public virtual Livre? Livre { get; set; }
    }
}