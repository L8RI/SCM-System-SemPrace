using SportovniKlub.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IHistorieZmenService
    {
        Task<List<HistorieZmen>> GetAllHistorie();
        Task AddZaznam(HistorieZmen zaznam);
        Task ExportToExcelAsync(string filePath);

    }
}
