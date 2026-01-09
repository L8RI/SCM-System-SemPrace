using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ISoutezeService
    {
        Task<List<SoutezDTO>> GetAllSouteze();

        Task AddSoutez(SoutezDTO soutez);

        Task UpdateSouteze(SoutezDTO soutez);

        Task DeleteSouteze(int id);
    }
}
