using System;

namespace SportovniKlub.ModelsDTO
{
    public class ZapasDTO
    {
        public int ZapasId { get; set; }
        public string Souper { get; set; }
        public DateTime Datum { get; set; }

        public int TymId { get; set; }
        public string TymNazev { get; set; }

        public int SoutezId { get; set; }
        public string SoutezNazev { get; set; }
    }
}
