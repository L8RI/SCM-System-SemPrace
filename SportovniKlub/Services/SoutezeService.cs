using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class SoutezeService : ISoutezeService
    {
        private readonly IUnitOfWork _uow;
        private readonly SoutezeRepository _repo;
        private readonly SportovniDisciplinyRepository _sportovniDisciplinyRepo;
        private readonly CenyRepository _cenyRepo;
        private readonly ISoutezeMapper _mapper;

        public SoutezeService(
            IUnitOfWork uow,
            SoutezeRepository repo,
            SportovniDisciplinyRepository sportovniDisciplinyRepo,
            CenyRepository cenyRepo,
            ISoutezeMapper mapper)
        {
            _uow = uow;
            _repo = repo;
            _sportovniDisciplinyRepo = sportovniDisciplinyRepo;
            _cenyRepo = cenyRepo;
            _mapper = mapper;
        }

        public async Task<List<SoutezDTO>> GetAllSouteze()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var souteze = await _repo.GetAllSouteze();
                var discipliny = (await _sportovniDisciplinyRepo
                    .GetAllDisciplineAsync())
                    .ToDictionary(d => d.SportovniDisciplinaId);
                var ceny = (await _cenyRepo.GetAllCeny()).ToDictionary(c => c.Id);

                foreach (var soutez in souteze)
                {
                    if (discipliny.TryGetValue(
                        soutez.SportovniDisciplinaId,
                        out var disciplina))
                    {
                        soutez.SportovniDisciplina = disciplina;
                    }

                    if (ceny.TryGetValue(
                        soutez.CenaId,
                        out var cena))
                    {
                        soutez.Cena = cena;
                    }
                }

                return souteze.Select(s => _mapper.ToDTO(s)).ToList();
            });
        }

        public async Task AddSoutez(SoutezDTO dto)
        {
            var entity = _mapper.ToEntity(dto);

            await _uow.Execute(async () =>
            {
                await _repo.Add(entity);
            });
        }

        public async Task UpdateSouteze(SoutezDTO dto)
        {
            var entity = _mapper.ToEntity(dto);

            await _uow.Execute(async () =>
            {
                await _repo.Update(entity);
            });
        }

        public async Task DeleteSouteze(int id)
        {
            await _uow.Execute(async () =>
            {
                await _repo.Delete(id);
            });
        }
    }
}
