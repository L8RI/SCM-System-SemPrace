using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ModelsDTO
{
    public class TreninkDTO
    {
        public int TreninkID { get; set; }
        public string TrenerPrijmeni { get; set; }
        public int TrenerId { get; set; }
        public DateTime Datum { get; set; }
        public string Disciplina { get; set; }     
        public int DisciplinaId { get; set; }
        public string TypTreninkuNazev { get; set; }
        public int TypTreninkuId { get; set; }
    }
}
