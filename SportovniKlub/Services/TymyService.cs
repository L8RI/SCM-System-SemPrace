using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class TymyService : ITymyService
    {
        private readonly IUnitOfWork _uow;
        private readonly TymyRepository _repo;
        private readonly SportovniDisciplinyRepository _sportovniDisciplinyRepository;
        private readonly TreneriRepository _treneriRepo;
        private readonly SponzoriRepository _sponzoriRepo;
        private readonly ITymyMapper _tymyMapper;
        private readonly ISessionService _sessionsService;

        public TymyService(IUnitOfWork uow, TymyRepository repo, TreneriRepository treneriRepo,
            SponzoriRepository sponzoriRepo, SportovniDisciplinyRepository sportovniDiscipliny,
            ITymyMapper mapper, ISessionService sessionService)
        {
            _uow = uow;
            _repo = repo;
            _treneriRepo = treneriRepo;
            _sponzoriRepo = sponzoriRepo;
            _sportovniDisciplinyRepository = sportovniDiscipliny;
            _tymyMapper = mapper;
            _sessionsService = sessionService;
        }

        public async Task<List<TymDTO>> GetTymy(int? id)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var tymy = new List<Tym>();
                if (id == null)
                {
                    tymy = await _repo.ShowTymy();
                } else
                {
                    if (_sessionsService.CurrentUser.Role == Role.TRENER)
                    {
                        tymy = await _repo.ShowTymTrenera(id);
                    } else
                    {
                        tymy = await _repo.ShowTymClenaKlubu(id);
                    }
                }
                var discipliny = (await _sportovniDisciplinyRepository.GetAllDisciplineAsync()).ToDictionary(d => d.SportovniDisciplinaId);
                var treneri = (await _treneriRepo.GetAllTreneri()).ToDictionary(t => t.TrenerId);
                var sponzori = (await _sponzoriRepo.GetAllSponzori()).ToDictionary(s => s.SponzorId);

                foreach (var tym in tymy)
                {
                    if (discipliny.TryGetValue(tym.SportovniDisciplinaId, out var d))
                    {
                        tym.SportovniDisciplina = d;
                    }
                    if (treneri.TryGetValue(tym.TrenerId, out var t))
                    {
                        tym.Trener = t;
                    }
                    if (tym.SponzorId.HasValue && sponzori.TryGetValue(tym.SponzorId.Value, out var s))
                    {
                        tym.Sponzor = s;
                    }
                    else
                    {
                        tym.Sponzor = null;
                    }
                }

                return tymy.Select(t => _tymyMapper.ToDTO(t)).ToList();
            });
        }

        public async Task AddTym(TymDTO dto)
        {
            var tym = _tymyMapper.ToEntity(dto);

            await _uow.Execute(async () =>
            {
                await _repo.AddTym(tym);
            });
        }

        public async Task DeleteTym(int id)
        {
            await _uow.Execute(async () =>
            {
                await _repo.DeleteTym(id);
            });
        }

        public async Task UpdateTym(TymDTO dto)
        {
            var tym = _tymyMapper.ToEntity(dto);

            await _uow.Execute(async () =>
            {
                await _repo.UpdateTym(tym);
            });
        }
    }
}
