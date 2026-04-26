using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UA3_ProgrammationBureau.ViewModels
{
    public class FicheDetailView
    {
        public int Id { get; set; }

        public int LivreId { get; set; }   // 🔥 clé étrangère

        public string TitreLivre { get; set; }

        public string ISBN { get; set; }

        public int NombrePages { get; set; }

        public DateTime DatePublication { get; set; }

        public string Resume { get; set; }

        public string DatePublicationFormatee => DatePublication.ToString("dd/MM/yyyy");
    }

}
