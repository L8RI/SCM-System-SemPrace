using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ITreninkyClenaService
    {
        Task<List<TreninkClenaKlubuDTO>> GetRozvrhClenaAsync(int clenId);
        Task<List<TreninkClenaKlubuDTO>> GetRozvrhClenaKlubuViewAsync(int clenId);
        Task AddTreninkClenaAsync(TreninkClenaKlubu treninkClena);
        Task UpdateTreninkClenaAsync(TreninkClenaKlubu treninkClena);
        Task DeleteTreninkClenaAsync(int treninkId, int clenKlubuId);
    }
}
