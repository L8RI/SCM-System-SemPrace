using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ISponzoriService
    {
        Task<List<SponzorDTO>> GetAllSponzori();
        Task AddSponzor(SponzorDTO sportovniDisciplina);
        Task UpdateSponzor(SponzorDTO sportovniDisciplina);
        Task DeleteSponzor(int id);
    }
}
