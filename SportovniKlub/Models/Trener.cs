using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/* 
TRENER_ID NOT NULL NUMBER(38) 
ZKUSENOST NOT NULL NUMBER(38) 
*/

namespace SportovniKlub.Models
{
    public class Trener
    {
        public int TrenerId { get; set; }
        public int Zkusenost { get; set; }

        public Osoba Osoba { get; set; }

        public Trener(Osoba osoba, int zkusenost)
        {
            Osoba = osoba;
            TrenerId = osoba.OsobaId;
            Zkusenost = zkusenost;
        }
    }
}
