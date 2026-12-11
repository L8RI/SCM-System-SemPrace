using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class AnalytikaService : IAnalytikaService
    {
        private readonly IUnitOfWork _uow;
        private readonly AnalytikaRepository _repo;

        public AnalytikaService(IUnitOfWork uow, AnalytikaRepository repo)
        {
            _uow = uow;
            _repo = repo;
        }

        public Task<List<ZebrekClenuDTO>> GetZebrekClenuAsync()
            => _uow.ExecuteQuery(() => _repo.GetZebrekClenuAsync());

        public Task<decimal> GetUspesnostTymuAsync(int tymId)
            => _uow.ExecuteQuery(() => _repo.GetUspesnostTymuAsync(tymId));

        public Task<string> GetSouhrnAktivityClenaAsync(int clenId)
            => _uow.ExecuteQuery(() => _repo.GetSouhrnAktivityClenaAsync(clenId));

        public Task<List<DoporucenyTreninkDTO>> GetDoporuceneTreninkyAsync(int clenId)
            => _uow.ExecuteQuery(() => _repo.GetDoporuceneTreninkyAsync(clenId));

        public async Task<int> PrepocetBonusuZaObdobiAsync(DateTime datumOd, DateTime datumDo, int minTreninku)
        {
            int count = 0;
            await _uow.Execute(async () =>
            {
                count = await _repo.PrepocetBonusuZaObdobiAsync(datumOd, datumDo, minTreninku);
            });
            return count;
        }

        public async Task<string> PrestupHraceAsync(int clenId, int novyTymId)
        {
            string msg = string.Empty;
            await _uow.Execute(async () =>
            {
                msg = await _repo.PrestupHraceAsync(clenId, novyTymId);
            });
            return msg;
        }

        public async Task<int> HromadnaRegistraceNaTreninkAsync(int treninkId, int tymId, int vychoziBody)
        {
            int count = 0;
            await _uow.Execute(async () =>
            {
                count = await _repo.HromadnaRegistraceNaTreninkAsync(treninkId, tymId, vychoziBody);
            });
            return count;
        }

        public async Task<int> GenerovatRozpisZapasuAsync(int soutezId, DateTime prvniDatum, int intervalDny)
        {
            int count = 0;
            await _uow.Execute(async () =>
            {
                count = await _repo.GenerovatRozpisZapasuAsync(soutezId, prvniDatum, intervalDny);
            });
            return count;
        }

        public Task<List<UserObjectDTO>> GetUserObjectsAsync()
            => _uow.ExecuteQuery(() => _repo.GetUserObjectsAsync());
    }
}
