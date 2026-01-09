using SportovniKlub.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IVysledkyZapasuService
    {
        Task<List<VysledekZapasu>> GetAllVysledkyZapasu();
        Task<VysledekZapasu> GetVysledekZapasu(int id);
        Task AddVysledek(VysledekZapasu vysledek);
        Task UpdateVysledek(VysledekZapasu vysledek);
        Task DeleteVysledek(int zapasId);
    }
}
