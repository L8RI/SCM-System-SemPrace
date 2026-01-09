using System;

namespace SportovniKlub.Models
{
    public class HistorieZmen
    {
        public int Id { get; }
        public string Tabulka { get; }
        public string Operace { get; }
        public DateTime? Datum { get; }
        public string Uzivatel { get; }
        public string StareHodnoty { get; }
        public string NoveHodnoty { get; }

        public HistorieZmen(
            int id,
            string tabulka,
            string operace,
            DateTime? datum,
            string uzivatel,
            string stareHodnoty,
            string noveHodnoty)
        {
            Id = id;
            Tabulka = tabulka;
            Operace = operace;
            Datum = datum;
            Uzivatel = uzivatel;
            StareHodnoty = stareHodnoty;
            NoveHodnoty = noveHodnoty;
        }
    }
}
