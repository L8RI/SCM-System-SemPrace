using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Collections.Generic;

namespace SportovniKlub.Interfaces.Services
{
    public interface IOsobyService
    {
        Task<List<OsobaDTO>> GetAllOsoby();
        Task Add(OsobaDTO osoba);
        Task Update(OsobaDTO osoba);
        Task Delete(int osobaId);
    }
}
