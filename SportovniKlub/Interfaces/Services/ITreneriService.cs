using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ITreneriService
    {
        Task<List<TrenerDTO>> GetAllTreneri();
        Task AddTrenera(TrenerDTO dto);
        Task UpdateTrenera(TrenerDTO dto);
        Task DeleteTrenera(int id);
        //Task<Trener> GetById(int trenerId);
    }
}
