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
    public class OsobyService : IOsobyService
    {
        private readonly IUnitOfWork _uow;
        private readonly OsobyRepository _repo;
        private readonly SportovniDisciplinyRepository _disciplinyRepo;
        private readonly IOsobyMapper _mapper;

        public OsobyService(IUnitOfWork uow, OsobyRepository repo, SportovniDisciplinyRepository disciplinyRepository, IOsobyMapper mapper)
        {
            _uow = uow;
            _repo = repo;
            _disciplinyRepo = disciplinyRepository;
            _mapper = mapper;
        }

        public async Task Add(OsobaDTO dto)
        {
            await _uow.Execute(async () =>
            {
                var osoba = _mapper.ToEntity(dto);
                await _repo.Add(osoba);
            });
        }

        public async Task Update(OsobaDTO dto)
        {
            await _uow.Execute(async () =>
            {
                var osoba = _mapper.ToEntity(dto);
                await _repo.Update(osoba);
            });
        }

        public async Task Delete(int osobaId)
        {
            await _uow.Execute(async () =>
            {
                await _repo.Delete(osobaId);
            });
        }

        public async Task<List<OsobaDTO>> GetAllOsoby()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var osoby = await _repo.GetAll();
                var discipliny = (await _disciplinyRepo.GetAllDisciplineAsync()).ToDictionary(d => d.SportovniDisciplinaId);

                foreach (var osoba in osoby)
                {
                    if (discipliny.TryGetValue(osoba.SportovniDisciplinaId, out var d))
                    {
                        osoba.SportovniDisciplina = d;
                    }
                }

                return osoby.Select(o => _mapper.ToDTO(o)).ToList();
            });
        }
    }
}
