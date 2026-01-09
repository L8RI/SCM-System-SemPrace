namespace SportovniKlub.Models
{
    public class VysledekSouteze
    {
        public int SoutezId { get; }
        public int TymId { get; }
        public int Misto { get; }

        public VysledekSouteze(int soutezId, int tymId, int misto)
        {
            SoutezId = soutezId;
            TymId = tymId;
            Misto = misto;
        }
    }
}
