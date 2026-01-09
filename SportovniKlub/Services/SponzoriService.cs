using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class SponzoriService : ISponzoriService
    {
        private readonly IUnitOfWork _uow;
        private readonly ISponzoriMapper _mapper;
        private readonly SponzoriRepository _repo;

        public SponzoriService(
            IUnitOfWork uow,
            ISponzoriMapper mapper,
            SponzoriRepository repo)
        {
            _uow = uow;
            _mapper = mapper;
            _repo = repo;
        }

        public async Task<List<SponzorDTO>> GetAllSponzori()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var data = await _repo.GetAllSponzori();
                return data.Select(s => _mapper.ToDTO(s)).ToList();
            });
        }

        public async Task AddSponzor(SponzorDTO dto)
        {
            var sponzor = _mapper.ToEntity(dto);

            await _uow.Execute(async () =>
            {
                await _repo.AddSponzor(sponzor);
            });
        }

        public async Task UpdateSponzor(SponzorDTO dto)
        {
            var sponzor = _mapper.ToEntity(dto);

            await _uow.Execute(async () =>
            {
                await _repo.UpdateSponzor(sponzor);
            });
        }

        public async Task DeleteSponzor(int id)
        {
            await _uow.Execute(async () =>
            {
                await _repo.DeleteSponzor(id);
            });
        }
    }
}
