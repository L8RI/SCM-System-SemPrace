using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class DisciplinyService : ISportovniDisciplinaService
    {
        private readonly IUnitOfWork _uow;
        private readonly ISportovniDisciplinyMapper _sportovniDisciplinyMapper;
        private readonly SportovniDisciplinyRepository _repo;

        public DisciplinyService(IUnitOfWork uow, ISportovniDisciplinyMapper sportovniDisciplinyMapper, SportovniDisciplinyRepository repo)
        {
            _repo = repo;
            _uow = uow;
            _sportovniDisciplinyMapper = sportovniDisciplinyMapper;
        }

        public async Task AddDisciplina(SportovniDisciplinaDTO sportovniDisciplina)
        {
            await _uow.Execute(async () =>
            {
                var entity = _sportovniDisciplinyMapper.ToEntity(sportovniDisciplina);
                await _repo.AddAsync(entity);
            });
        }

        public async Task DeleteDisciplina(int id)
        {
            await _uow.Execute(() => _repo.DeleteAsync(id));
        }

        public async Task<List<SportovniDisciplinaDTO>> GetAllDiscipliny()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var entities = await _repo.GetAllDisciplineAsync();
                return entities.Select(s => _sportovniDisciplinyMapper.ToDTO(s)).ToList();
            });
        }

        public async Task UpdateDisciplina(SportovniDisciplinaDTO sportovniDisciplina)
        {
            await _uow.Execute(async () =>
            {
                var entity = _sportovniDisciplinyMapper.ToEntity(sportovniDisciplina);
                await _repo.UpdateAsync(entity);
            });
        }
    }
}
