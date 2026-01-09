using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IZapasyService
    {
        Task<List<ZapasDTO>> GetAllZapasy();
        Task<List<ZapasDTO>> GetZapasyTymu(int tymId);
        Task<List<ZapasDTO>> GetSoutezniZapasy(int tymId);
        Task AddZapas(ZapasDTO dto);
        Task UpdateZapas(ZapasDTO dto);
        Task DeleteZapas(int id);
    }
}
