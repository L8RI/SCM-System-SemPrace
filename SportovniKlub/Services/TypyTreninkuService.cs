using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class TypyTreninkuService : ITypyTreninkuService
    {
        private readonly IUnitOfWork _uow;
        private readonly TypyTreninkuRepository _repository;

        public TypyTreninkuService(IUnitOfWork uow, TypyTreninkuRepository repository)
        {
            _uow = uow;
            _repository = repository;
        }

        public async Task<List<TypTreninku>> GetAllTypyTreninku()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repository.GetAll();
            });
        }

        public async Task AddTyp(TypTreninku typ)
        {
            await _uow.Execute(async () => await _repository.Add(typ));
        }

        public async Task UpdateTyp(TypTreninku typ)
        {
            await _uow.Execute(async () => await _repository.Update(typ));
        }

        public async Task DeleteTyp(int id)
        {
            await _uow.Execute(async () => await _repository.Delete(id));
        }
    }
}
