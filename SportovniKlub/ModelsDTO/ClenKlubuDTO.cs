namespace SportovniKlub.ModelsDTO
{
    public class ClenKlubuDTO
    {
        public int Id { get; set; }
        public DateTime DatumRegistrace { get; set; }
        public int? TymId { get; set; }
        public string TymName { get; set; } 
        public int Body { get; set; }

        public OsobaDTO Osoba { get; set; }
    }
}
