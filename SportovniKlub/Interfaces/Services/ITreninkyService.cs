using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ITreninkyService
    {
        Task<List<TreninkDTO>> GetAllTreninkyAsync();

        public Task AddTrenink(TreninkDTO trenink);

        public Task UpdateTrenink(TreninkDTO trenink);

        public Task DeleteTrenink(int id);
    }
}
