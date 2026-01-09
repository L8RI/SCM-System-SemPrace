using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ModelsDTO
{
    public class TymDTO
    {
        public int TymID { get; set; }
        public string NazevTymu { get; set; }
        public int PocetHracu { get; set; }
        public decimal Plat { get; set; }
        public int PocetTrofeju { get; set; }
        public decimal VyseOdmen { get; set; }
        public string SportovniDisciplinaNazev { get; set; }
        public int SportovniDisciplinaId { get; set; }
        public string? SponzorNazev { get; set; }
        public int? SponzorId { get; set; }
        public string TrenerPrijmeni { get; set; }
        public int TrenerId { get; set; } 
    }
}
