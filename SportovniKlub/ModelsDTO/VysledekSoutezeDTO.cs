using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ModelsDTO
{
    public class VysledekSoutezeDTO
    {
        public int SoutezId { get; set; }
        public int TymId { get; set; }
        public int Misto { get; set; }


        public string NazevTymu { get; set; }
    }

}
