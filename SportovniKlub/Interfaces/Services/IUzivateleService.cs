using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IUzivateleService
    {
        Task<List<Uzivatel>> GetAllUzivatele();
        Task AddUzivatele(Uzivatel uzivatel);
        Task UpdateUzivatele(Uzivatel uzivatel);
        Task DeleteUzivatele(int id);
        Task<string> GetLogin(int id);
        Task<string> GetHeslo(int id);
        Task<int> GetIdByLogin(string login);
        Task CreateUzivatele(string login, string password);
        Task CreateUzivatele(string login, string password, string role, int osobaId);
        Task<bool> VerifyLogin(string login, string password);
        Task<Uzivatel> GetUzivatelByLogin(string login);
    }
}
