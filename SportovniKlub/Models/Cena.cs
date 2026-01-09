using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Models
{
    public class Cena
    {
        public int Id { get; set; }
        public decimal Castka { get; set; }
        public Boolean TrofejFlag { get; set; }

        public Cena(int id, decimal castka, bool trofejFlag)
        {
            Id = id;
            Castka = castka;
            TrofejFlag = trofejFlag;
        }
    }
}
