using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ITypyTreninkuService
    {
        Task<List<TypTreninku>> GetAllTypyTreninku();
        Task AddTyp(TypTreninku typTreninku);
        Task UpdateTyp(TypTreninku typTreninku);
        Task DeleteTyp(int id);
    }
}
