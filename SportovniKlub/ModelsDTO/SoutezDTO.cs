namespace SportovniKlub.ModelsDTO
{
    public class SoutezDTO
    {
        public int Id { get; set; }

        public string Nazev { get; set; }

        public decimal CenaCastka { get; set; }
        public bool TrofejFlag { get; set; }

        public string SportovniDisciplinaNazev { get; set; }

        public int CenaId { get; set; }
        public int SportovniDisciplinaId { get; set; }
    }
}
