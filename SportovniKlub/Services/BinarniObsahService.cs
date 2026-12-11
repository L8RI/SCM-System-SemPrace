using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class BinarniObsahService : IBinarniObsahService
    {
        private readonly BinarniObsahRepository _repo;
        private readonly IUnitOfWork _uow;

        public BinarniObsahService(BinarniObsahRepository repo, IUnitOfWork uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task UploadFileAsync(string filePath, string uzivatel)
        {
            await _uow.Execute(async () =>
            {
                byte[] data = await File.ReadAllBytesAsync(filePath);

                var soubor = new BinarniObsah
                {
                    NazevSouboru = Path.GetFileName(filePath),
                    PriponaSouboru = Path.GetExtension(filePath),
                    MimeTyp = GetMimeType(filePath),
                    Obsah = data,
                    VytvorilUzivatel = uzivatel
                };

                await _repo.AddAsync(soubor);
            });
        }

        public async Task UpdateFileAsync(int id, string filePath, string uzivatel)
        {
            await _uow.Execute(async () =>
            {
                byte[] data = await File.ReadAllBytesAsync(filePath);

                var soubor = new BinarniObsah
                {
                    Id = id,
                    NazevSouboru = Path.GetFileName(filePath),
                    PriponaSouboru = Path.GetExtension(filePath),
                    MimeTyp = GetMimeType(filePath),
                    Obsah = data,
                    ModifikovalUzivatel = uzivatel
                };

                await _repo.UpdateAsync(soubor);
            });
        }

        public async Task DeleteFileAsync(int id, string uzivatel)
        {
            await _uow.Execute(() =>
            {
                return _repo.DeleteAsync(id, uzivatel);
            });
        }

        public async Task<BinarniObsah> GetFileAsync(int id)
        {
            return await _uow.ExecuteQuery(() => _repo.GetByIdAsync(id));
        }

        private string GetMimeType(string path)
        {
            return path.EndsWith(".png") ? "image/png" :
                   path.EndsWith(".jpg") ? "image/jpeg" :
                   path.EndsWith(".pdf") ? "application/pdf" :
                   "application/octet-stream";
        }

        public async Task<List<BinarniObsah>> GetAllAsync()
        {
            return await _uow.ExecuteQuery(() => _repo.GetAllAsync());
        }
    }
}
