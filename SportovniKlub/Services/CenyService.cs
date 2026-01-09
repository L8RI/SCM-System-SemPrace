using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class CenyService : ICenyService
    {
        private readonly IUnitOfWork _uow;
        private readonly CenyRepository _cenyRepository;

        public CenyService(IUnitOfWork uow, CenyRepository cenyRepository) 
        {
            _uow = uow;
            _cenyRepository = cenyRepository;
        }

        public async Task AddCena(Cena cena)
        {
            await _uow.Execute(async () =>
            {
                await _cenyRepository.Add(cena);
            });
        }

        public async Task DeleteCena(int id)
        {
            await _uow.Execute(async () =>
            {
                await _cenyRepository.Delete(id);
            });
        }

        public async Task<List<Cena>> GetAllCeny()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _cenyRepository.GetAllCeny();
            });
        }

        public async Task UpdateCena(Cena cena)
        {
            await _uow.Execute(async () =>
            {
                await _cenyRepository.Update(cena);
            });
        }
    }
}
