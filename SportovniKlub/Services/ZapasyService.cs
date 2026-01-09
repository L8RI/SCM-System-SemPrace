using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System.Linq;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class ZapasyService : IZapasyService
    {
        private readonly IUnitOfWork _uow;
        private readonly ZapasyRepository _repo;
        private readonly TymyRepository _tymyRepo;
        private readonly SoutezeRepository _soutezeRepo;
        private readonly IZapasyMapper _mapper;

        public ZapasyService(
            IUnitOfWork uow,
            ZapasyRepository repo,
            TymyRepository tymyRepo,
            SoutezeRepository soutezeRepo,
            IZapasyMapper mapper)
        {
            _uow = uow;
            _repo = repo;
            _tymyRepo = tymyRepo;
            _soutezeRepo = soutezeRepo;
            _mapper = mapper;
        }

        public async Task<List<ZapasDTO>> GetAllZapasy()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var zapasy = await _repo.GetAllZapasy();
                var tymy = (await _tymyRepo.ShowTymy()).ToDictionary(t => t.TymID);
                var souteze = (await _soutezeRepo.GetAllSouteze()).ToDictionary(s => s.Id);

                foreach (var z in zapasy)
                {
                    if (tymy.TryGetValue(z.TymId, out var t))
                        z.Tym = t;

                    if (souteze.TryGetValue(z.SoutezId, out var s))
                        z.Soutez = s;
                }

                return zapasy.Select(z => _mapper.ToDTO(z)).ToList();
            });
        }

        public async Task<List<ZapasDTO>> GetZapasyTymu(int tymId)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var zapasy = await _repo.GetZapasyTymu(tymId);
                var tymy = (await _tymyRepo.ShowTymy()).ToDictionary(t => t.TymID);
                var souteze = (await _soutezeRepo.GetAllSouteze()).ToDictionary(s => s.Id);

                foreach (var z in zapasy)
                {
                    if (tymy.TryGetValue(z.TymId, out var t))
                        z.Tym = t;

                    if (souteze.TryGetValue(z.SoutezId, out var s))
                        z.Soutez = s;
                }

                return zapasy.Select(z => _mapper.ToDTO(z)).ToList();
            });
        }

        public async Task<List<ZapasDTO>> GetSoutezniZapasy(int tymId)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var zapasy = await _repo.GetSoutezniZapasy(tymId);
                var tymy = (await _tymyRepo.ShowTymy()).ToDictionary(t => t.TymID);
                var souteze = (await _soutezeRepo.GetAllSouteze()).ToDictionary(s => s.Id);

                foreach (var z in zapasy)
                {
                    if (tymy.TryGetValue(z.TymId, out var t))
                        z.Tym = t;

                    if (souteze.TryGetValue(z.SoutezId, out var s))
                        z.Soutez = s;
                }

                return zapasy.Select(z => _mapper.ToDTO(z)).ToList();
            });
        }

        public async Task AddZapas(ZapasDTO dto)
        {
            var entity = _mapper.ToEntity(dto);
            await _uow.Execute(async () =>
            {
                await _repo.Add(entity);
            });
        }

        public async Task UpdateZapas(ZapasDTO dto)
        {
            var entity = _mapper.ToEntity(dto);
            await _uow.Execute(async () =>
            {
                await _repo.Update(entity);
            });
        }

        public async Task DeleteZapas(int id)
        {
            await _uow.Execute(async () =>
            {
                await _repo.Delete(id);
            });
        }
    }
}
