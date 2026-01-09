using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ITymyService
    {
        Task<List<TymDTO>> GetTymy(int? id);
        Task AddTym(TymDTO dto);

        Task UpdateTym(TymDTO dto);

        Task DeleteTym(int id);
    }
}
