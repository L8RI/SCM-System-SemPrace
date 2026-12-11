using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface IBinarniObsahService
    {
        Task UploadFileAsync(string filePath, string login);
        Task UpdateFileAsync(int id, string filePath, string login);
        Task<BinarniObsah> GetFileAsync(int id);
        Task<List<BinarniObsah>> GetAllAsync();
        Task DeleteFileAsync(int id, string uzivatel);
    }
}
