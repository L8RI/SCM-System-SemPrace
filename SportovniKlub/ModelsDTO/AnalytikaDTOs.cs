namespace SportovniKlub.ModelsDTO
{
    public class ZebrekClenuDTO
    {
        public int ClenKlubuId { get; set; }
        public string CeleJmeno { get; set; } = string.Empty;
        public string NazevTymu { get; set; } = string.Empty;
        public string Disciplina { get; set; } = string.Empty;
        public int AktualniBody { get; set; }
        public int PocetTreninku { get; set; }
        public int Poradi { get; set; }
    }

    public class DoporucenyTreninkDTO
    {
        public int TreninkId { get; set; }
        public DateTime Datum { get; set; }
        public string TypTreninku { get; set; } = string.Empty;
        public string Disciplina { get; set; } = string.Empty;
        public string Trener { get; set; } = string.Empty;
        public int ZkusenostTrenera { get; set; }
    }

    public class UserObjectDTO
    {
        public string ObjectType { get; set; } = string.Empty;
        public string ObjectName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Created { get; set; }
    }
}
