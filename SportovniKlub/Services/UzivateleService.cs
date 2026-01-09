using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using SportovniKlub.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class UzivateleService : IUzivateleService
    {
        private readonly IUnitOfWork _uow;
        private readonly UzivateleRepository _repo;

        public UzivateleService(IUnitOfWork unitOfWork, UzivateleRepository repo)
        {
            _uow = unitOfWork;
            _repo = repo;
        }
 
        public async Task<string> GetHeslo(int id)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repo.GetHeslo(id);
            });
        }

        public async Task<int> GetIdByLogin(string login)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repo.GetIdByLogin(login);
            });
        }

        public async Task<string> GetLogin(int id)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repo.GetLogin(id);
            });
        }

        public async Task<Uzivatel> GetUzivatelByLogin(string login)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repo.GetUzivatelByLogin(login);
            });
        }

        public async Task CreateUzivatele(string login, string password)
        {
            var (hash, salt) = PasswordHasher.CreateHash(password);

            await _uow.Execute(async () =>
            {
                await _repo.CreateUzivatele(login, hash, salt);
            });
        }

        public async Task CreateUzivatele(string login, string password, string role, int osobaId)
        {
            var (hash, salt) = PasswordHasher.CreateHash(password);

            await _uow.Execute(async () =>
            {
                await _repo.CreateUzivatele(login, hash, salt, role, osobaId);
            });
        }

        public async Task<bool> VerifyLogin(string login, string enteredPassword)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var passwordData = await _repo.GetPasswordDataByLogin(login);

                if (passwordData == null)
                    return false;

                return PasswordHasher.Verify(
                    enteredPassword,
                    passwordData.Hash,
                    passwordData.Salt
                );
            });
        }

        public async Task<List<Uzivatel>> GetAllUzivatele()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repo.GetAll();
            });
        }

        public async Task AddUzivatele(Uzivatel uzivatel)
        {
            await _uow.Execute(async () =>
            {
                await _repo.AddUzivatele(uzivatel);
            });
        }

        public async Task UpdateUzivatele(Uzivatel uzivatel)
        {
            await _uow.Execute(async () =>
            {
                await _repo.UpdateUzivatele(uzivatel);
            });
        }

        public async Task DeleteUzivatele(int id)
        {
            await _uow.Execute(async () =>
            {
                await _repo.DeleteUzivatele(id);
            });
        }
    }
}
