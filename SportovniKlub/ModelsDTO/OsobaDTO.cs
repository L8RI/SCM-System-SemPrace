using System;

namespace SportovniKlub.ModelsDTO
{
    public class OsobaDTO
    {
        public int OsobaId { get; set; }
        public string Jmeno { get; set; }
        public string Prijmeni { get; set; }
        public DateTime DatumNarozeni { get; set; }
        public string Mail { get; set; }
        public char TypOsoby { get; set; }
        public string SportovniDisciplinaNazev { get; set; }
        public int SportovniDisciplinaId { get; set; }
    }
}
