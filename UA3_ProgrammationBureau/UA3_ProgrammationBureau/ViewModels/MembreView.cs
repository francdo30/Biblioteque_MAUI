using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UA3_ProgrammationBureau.ViewModels
{
    public class MembreView
    {
        public int ID { get; set; }
        public string NomComplet { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateInscription { get; set; }
    }

}
