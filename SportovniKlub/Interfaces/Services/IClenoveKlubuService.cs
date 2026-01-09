using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IClenoveKlubuService
    {
        Task AddClena(ClenKlubuDTO dto);
        Task UpdateClena(ClenKlubuDTO dto);
        Task DeleteClena(int id);
        Task<List<ClenKlubuDTO>> GetAllClenove();
        Task<List<ClenKlubuDTO>> GetClenoveProTrenink(int treninkId);
        Task<List<ClenKlubuDTO>> GetClenoveZTymu(int tymId);
    }
}
