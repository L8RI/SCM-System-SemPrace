using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IAnalytikaService
    {
        Task<List<ZebrekClenuDTO>> GetZebrekClenuAsync();
        Task<decimal> GetUspesnostTymuAsync(int tymId);
        Task<string> GetSouhrnAktivityClenaAsync(int clenId);
        Task<List<DoporucenyTreninkDTO>> GetDoporuceneTreninkyAsync(int clenId);
        Task<int> PrepocetBonusuZaObdobiAsync(DateTime datumOd, DateTime datumDo, int minTreninku);
        Task<string> PrestupHraceAsync(int clenId, int novyTymId);
        Task<int> HromadnaRegistraceNaTreninkAsync(int treninkId, int tymId, int vychoziBody);
        Task<int> GenerovatRozpisZapasuAsync(int soutezId, DateTime prvniDatum, int intervalDny);
        Task<List<UserObjectDTO>> GetUserObjectsAsync();
    }
}
