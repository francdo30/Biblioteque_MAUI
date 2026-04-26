using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UA3_ProgrammationBureau.ViewModels
{
    public class LivreView2
    {
        public int ID { get; set; }
        public string Titre { get; set; } = "";
        public string Auteur { get; set; } = "";
        public bool Disponible { get; set; }
    }

}
