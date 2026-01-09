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
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    internal class TreneriService : ITreneriService
    {
        private readonly IUnitOfWork _uow;
        private readonly ITreneriMapper _treneriMapper;
        private readonly TreneriRepository _treneriRepository;
        private readonly OsobyRepository _osobyRepository;
        private readonly SportovniDisciplinyRepository _disciplinaRepo;

        public TreneriService(IUnitOfWork uow, ITreneriMapper treneriMapper, 
            TreneriRepository treneriRepository, OsobyRepository osobyRepository, 
            SportovniDisciplinyRepository sportovniDisciplina)
        {
            _uow = uow;
            _treneriMapper = treneriMapper;
            _treneriRepository = treneriRepository;
            _osobyRepository = osobyRepository;
            _disciplinaRepo = sportovniDisciplina;
        }

        public async Task AddTrenera(TrenerDTO dto)
        {
            await _uow.Execute(async () =>
            {
                var trener = _treneriMapper.ToEntity(dto);
                await _treneriRepository.AddTrener(trener);
            });
        }

        public async Task UpdateTrenera(TrenerDTO dto)
        {
            await _uow.Execute(async () =>
            {
                var osoba = _treneriMapper.ToOsoba(dto);
                var trener = _treneriMapper.ToEntity(dto);

                await _osobyRepository.Update(osoba);
                await _treneriRepository.UpdateTrener(trener);
            });
        }

        public async Task DeleteTrenera(int id)
        {
            await _uow.Execute(async () =>
            {
                await _treneriRepository.DeleteTrener(id);
            });
        }

        public async Task<List<TrenerDTO>> GetAllTreneri()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var treneri = await _treneriRepository.GetAllTreneri();
                var discipliny = (await _disciplinaRepo.GetAllDisciplineAsync()).ToDictionary(d => d.SportovniDisciplinaId);

                foreach (var t in treneri)
                {
                    if (discipliny.TryGetValue(t.Osoba.SportovniDisciplinaId, out var d))
                        t.Osoba.SportovniDisciplina = d;
                }

                return treneri.Select(t => _treneriMapper.ToDTO(t)).ToList();
            });
        }
    }
}
