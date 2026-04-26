using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UA3_ProgrammationBureau.Models
{
    [Table("Auteurs")]
    public class Auteur
    {
        [Key]
        public int AuteursId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Pays { get; set; } = string.Empty;

        public DateTime? DateNaissance { get; set; }

        public virtual ICollection<Livre> Livres { get; set; } = new List<Livre>();
        //public string Prenom { get; internal set; }
    }
}