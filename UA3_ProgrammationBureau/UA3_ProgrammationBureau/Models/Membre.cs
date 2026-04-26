using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UA3_ProgrammationBureau.Models
{
    [Table("Membres")]
    public class Membre
    {
        [Key]
        public int MembreId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string MotDePasseHash { get; set; } = string.Empty;

        // Par défaut, SQL Server mettra la date du jour si vous ne la précisez pas,
        // mais il est plus sûr de l'initialiser en C#
        public DateTime DateInscription { get; set; } = DateTime.Now;

        public string NomComplet => Nom + " " + Prenom;


        // Navigation vers les emprunts
        public virtual ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
    }
}