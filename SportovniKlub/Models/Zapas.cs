using System;

namespace SportovniKlub.Models
{
    public class Zapas
    {
        public int ZapasId { get; set; }
        public string Souper { get; set; }
        public DateTime Datum { get; set; }

        public int TymId { get; set; }
        public Tym Tym { get; set; }

        public int SoutezId { get; set; }
        public Soutez Soutez { get; set; }

        public Zapas(int zapasId, string souper, DateTime datum, int tymId, int soutezId)
        {
            ZapasId = zapasId;
            Souper = souper;
            Datum = datum;
            TymId = tymId;
            SoutezId = soutezId;
        }
    }
}
