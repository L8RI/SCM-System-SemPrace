using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ModelsDTO
{
    public class TreninkClenaKlubuDTO
    {
        public int Id { get; set; }
        public int Body { get; set; }
        public DateTime Datum { get; set; }
        public string TrenerJmeno { get; set; }
        public string TrenerPrijmeni { get; set; }
        public DateTime DatumTreninku { get; set; }
        public string TypTreninku { get; set; }
    }
}
