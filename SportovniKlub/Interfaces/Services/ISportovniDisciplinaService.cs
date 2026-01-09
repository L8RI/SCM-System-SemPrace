using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ISportovniDisciplinaService
    {
        Task<List<SportovniDisciplinaDTO>> GetAllDiscipliny();
        Task AddDisciplina(SportovniDisciplinaDTO sportovniDisciplina);

        Task UpdateDisciplina(SportovniDisciplinaDTO sportovniDisciplina);

        Task DeleteDisciplina(int id);
    }
}
