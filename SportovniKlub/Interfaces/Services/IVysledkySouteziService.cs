using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IVysledkySouteziService
    {
        Task<List<VysledekSouteze>> GetAllVysledkySoutezi();
        Task<List<VysledekSoutezeDTO>> GetVysledky(int soutezId);
        Task AddVysledek(VysledekSouteze vysledek);
        Task UpdateVysledek(VysledekSouteze vysledek);
        Task DeleteVysledek(int soutezId, int tymId);
    }
}
