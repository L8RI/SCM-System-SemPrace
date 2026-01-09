using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ICenyService
    {
        Task<List<Cena>> GetAllCeny();

        Task AddCena(Cena cena);

        Task UpdateCena(Cena cena);

        Task DeleteCena(int id);
    }
}
