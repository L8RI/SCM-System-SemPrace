using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class VysledkySouteziService : IVysledkySouteziService
    {
        private readonly IUnitOfWork _uow;
        private readonly VysledkySouteziRepository _repository;
        private readonly TymyRepository _tymyRepo;

        public VysledkySouteziService(
            IUnitOfWork uow,
            VysledkySouteziRepository repository, TymyRepository tymyRepository)
        {
            _uow = uow;
            _repository = repository;
            _tymyRepo = tymyRepository;
        }

        public async Task<List<VysledekSouteze>> GetAllVysledkySoutezi()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repository.GetAll();
            });
        }

        public async Task<List<VysledekSoutezeDTO>> GetVysledky(int soutezId)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var vysledky = await _repository.GetVysledkySouteze(soutezId);
                var tymy = (await _tymyRepo.ShowTymy())
                    .ToDictionary(t => t.TymID);

                var result = new List<VysledekSoutezeDTO>();

                foreach (var v in vysledky)
                {
                    result.Add(new VysledekSoutezeDTO
                    {
                        SoutezId = v.SoutezId,
                        TymId = v.TymId,
                        Misto = v.Misto,
                        NazevTymu = tymy.TryGetValue(v.TymId, out var tym)
                            ? tym.NazevTymu
                            : "Neznámý tým"
                    });
                }

                return result;
            });
        }

        public async Task AddVysledek(VysledekSouteze vysledek)
        {
            await _uow.Execute(async () =>
                await _repository.Add(vysledek));
        }

        public async Task UpdateVysledek(VysledekSouteze vysledek)
        {
            await _uow.Execute(async () =>
                await _repository.Update(vysledek));
        }

        public async Task DeleteVysledek(int soutezId, int tymId)
        {
            await _uow.Execute(async () =>
                await _repository.Delete(soutezId, tymId));
        }
    }
}
