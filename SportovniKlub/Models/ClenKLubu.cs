namespace SportovniKlub.Models
{
    public class ClenKlubu : Osoba
    {
        public int ClenKlubuId { get; set; }
        public DateTime DatumRegistrace { get; set; }
        public int? TymId { get; set; }
        public Tym Tym { get; set; }
        public int Body { get; set; }

        public ClenKlubu()
        {
            TypOsoby = 'C';
        }

        public ClenKlubu(int clenKlubuId, DateTime datumRegistrace, int? tymId, int body)
        {
            ClenKlubuId = clenKlubuId;
            DatumRegistrace = datumRegistrace;
            TymId = tymId;
            Body = body;
            TypOsoby = 'C';
        }
    }
}
