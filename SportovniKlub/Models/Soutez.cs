namespace SportovniKlub.Models
{
    public class Soutez
    {
        public int Id { get; set; }
        public string Nazev { get; set; }

        public int CenaId { get; set; }
        public Cena Cena { get; set; }

        public int SportovniDisciplinaId { get; set; }
        public SportovniDisciplina SportovniDisciplina { get; set; }

        public Soutez(int id, string nazev, int cenaId, int sportovniDisciplinaId)
        {
            Id = id;
            Nazev = nazev;
            CenaId = cenaId;
            SportovniDisciplinaId = sportovniDisciplinaId;
        }

        public Soutez() { }
    }
}
