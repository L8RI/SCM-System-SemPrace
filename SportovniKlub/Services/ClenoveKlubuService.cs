using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    internal class ClenoveKlubuService : IClenoveKlubuService
    {
        private readonly IUnitOfWork _uow;
        private readonly IClenoveKlubuMapper _mapper;
        private readonly ClenoveKlubuRepository _repo;
        private readonly OsobyRepository _osobyRepo;
        private readonly SportovniDisciplinyRepository _disciplinaRepo;
        private readonly TymyRepository _tymyRepo;

        public ClenoveKlubuService(
            IUnitOfWork uow,
            IClenoveKlubuMapper mapper,
            ClenoveKlubuRepository repo,
            OsobyRepository osobyRepo,
            SportovniDisciplinyRepository disciplinaRepo,
            TymyRepository tymyRepository)
        {
            _uow = uow;
            _mapper = mapper;
            _repo = repo;
            _osobyRepo = osobyRepo;
            _disciplinaRepo = disciplinaRepo;
            _tymyRepo = tymyRepository;
        }

        public async Task AddClena(ClenKlubuDTO dto)
        {
            await _uow.Execute(async () =>
            {
                var clen = _mapper.ToEntity(dto);
                await _repo.AddClen(clen);
            });
        }

        public async Task UpdateClena(ClenKlubuDTO dto)
        {
            await _uow.Execute(async () =>
            {
                var osoba = _mapper.ToOsoba(dto);
                var clen = _mapper.ToEntity(dto);

                await _osobyRepo.Update(osoba);
                await _repo.UpdateClen(clen);
            });
        }

        public async Task DeleteClena(int id)
        {
            await _uow.Execute(async () =>
            {
                await _repo.DeleteClen(id);
            });
        }

        public async Task<List<ClenKlubuDTO>> GetAllClenove()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var clenove = await _repo.GetAllClenove();

                var discipliny = (await _disciplinaRepo.GetAllDisciplineAsync())
                    .ToDictionary(d => d.SportovniDisciplinaId);

                var tymy = (await _tymyRepo.ShowTymy())
                    .ToDictionary(t => t.TymID);

                foreach (var c in clenove)
                {
                    if (discipliny.TryGetValue(c.SportovniDisciplinaId, out var d))
                        c.SportovniDisciplina = d;
                    else
                        c.SportovniDisciplina = null;

                    if (c.TymId.HasValue && tymy.TryGetValue(c.TymId.Value, out var t))
                        c.Tym = t;
                    else
                        c.Tym = null;
                }

                return clenove.Select(c => _mapper.ToDTO(c)).ToList();
            });
        }

        public async Task<List<ClenKlubuDTO>> GetClenoveProTrenink(int treninkId)
        {
            Debug.WriteLine("[ClenoveKlubuService] GetClenoveProTrenink() Executed");
            return await _uow.ExecuteQuery(async () =>
            {
                var clenove = await _repo.GetClenoveProTrenink(treninkId);

                var discipliny = (await _disciplinaRepo.GetAllDisciplineAsync())
                    .ToDictionary(d => d.SportovniDisciplinaId);

                var tymy = (await _tymyRepo.ShowTymy())
                    .ToDictionary(t => t.TymID);

                foreach (var c in clenove)
                {
                    if (discipliny.TryGetValue(c.SportovniDisciplinaId, out var d))
                        c.SportovniDisciplina = d;
                    else
                        c.SportovniDisciplina = null;

                    if (c.TymId.HasValue && tymy.TryGetValue(c.TymId.Value, out var t))
                        c.Tym = t;
                    else
                        c.Tym = null;
                }

                return clenove.Select(c => _mapper.ToDTO(c)).ToList();
            });
        }

        public async Task<List<ClenKlubuDTO>> GetClenoveZTymu(int tymId)
        {
            Debug.WriteLine("[ClenoveKlubuService] GetClenoveZTymu() Executed");
            return await _uow.ExecuteQuery(async () =>
            {
                var clenove = await _repo.GetClenoveZTymu(tymId);

                var discipliny = (await _disciplinaRepo.GetAllDisciplineAsync())
                    .ToDictionary(d => d.SportovniDisciplinaId);

                var tymy = (await _tymyRepo.ShowTymy())
                    .ToDictionary(t => t.TymID);

                foreach (var c in clenove)
                {
                    if (discipliny.TryGetValue(c.SportovniDisciplinaId, out var d))
                        c.SportovniDisciplina = d;
                    else
                        c.SportovniDisciplina = null;

                    if (c.TymId.HasValue && tymy.TryGetValue(c.TymId.Value, out var t))
                        c.Tym = t;
                    else
                        c.Tym = null;
                }

                return clenove.Select(c => _mapper.ToDTO(c)).ToList();
            });
        }
    }
}
