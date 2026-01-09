using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class VysledkyZapasuService : IVysledkyZapasuService
    {
        private readonly IUnitOfWork _uow;
        private readonly VysledkyZapasuRepository _repository;

        public VysledkyZapasuService(
            IUnitOfWork uow,
            VysledkyZapasuRepository repository)
        {
            _uow = uow;
            _repository = repository;
        }

        public async Task<List<VysledekZapasu>> GetAllVysledkyZapasu()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repository.GetAllVysledkyZapasu();
            });
        }

        public async Task<VysledekZapasu> GetVysledekZapasu(int id)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repository.GetVysledekZapasu(id);
            });
        }

        public async Task AddVysledek(VysledekZapasu vysledek)
        {
            await _uow.Execute(async () =>
                await _repository.Add(vysledek));
        }

        public async Task UpdateVysledek(VysledekZapasu vysledek)
        {
            await _uow.Execute(async () =>
                await _repository.Update(vysledek));
        }

        public async Task DeleteVysledek(int zapasId)
        {
            await _uow.Execute(async () =>
                await _repository.Delete(zapasId));
        }
    }
}
