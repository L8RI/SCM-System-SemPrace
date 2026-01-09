using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class TreninkyClenaService : ITreninkyClenaService
    {
        private readonly TreninkyClenaRepository _repo;
        private readonly IUnitOfWork _uow;
        private readonly ITreninkyMapper _treninkyMapper;
        private readonly TreninkyRepository _treninkyRepo;

        public TreninkyClenaService(TreninkyClenaRepository repo, IUnitOfWork uow, TreninkyRepository treninkyRepo, ITreninkyMapper treninkyMapper)
        {
            _repo = repo;
            _uow = uow;
            _treninkyRepo = treninkyRepo;
            _treninkyMapper = treninkyMapper;
        }

        public async Task<List<TreninkClenaKlubuDTO>> GetRozvrhClenaAsync(int clenId)
        {
            return await _uow.ExecuteQuery(async () =>
            {
                var vazby = await _repo.GetTreninkyForClenAsync(clenId);
                var treninky = await _treninkyRepo.ShowTreninkyAsync();

                var treninkyDict = treninky.ToDictionary(t => t.TreninkID);

                var result = new List<TreninkClenaKlubuDTO>();

                foreach (var v in vazby)
                {
                    if (!treninkyDict.TryGetValue(v.TreninkId, out var trenink))
                        continue;

                    var treninkDto = _treninkyMapper.ToDTO(trenink);

                    result.Add(new TreninkClenaKlubuDTO
                    {
                        Id = treninkDto.TreninkID,
                        Datum = treninkDto.Datum,
                        Body = v.Body
                    });
                }

                return result;
            });
        }


        public async Task AddTreninkClenaAsync(TreninkClenaKlubu treninkClena)
        {
            await _uow.Execute(async () =>
            {
                await _repo.AddTreninkClenaAsync(treninkClena);
            });
        }

        public async Task UpdateTreninkClenaAsync(TreninkClenaKlubu treninkClena)
        {
            await _uow.Execute(async () =>
            {
                await _repo.UpdateTreninkClenaAsync(treninkClena);
            });
        }

        public async Task DeleteTreninkClenaAsync(int treninkId, int clenKlubuId)
        {
            await _uow.Execute(async () =>
            {
                await _repo.DeleteTreninkClenaAsync(treninkId, clenKlubuId);
            });
        }

        public Task<List<TreninkClenaKlubuDTO>> GetRozvrhClenaKlubuViewAsync(int clenId)
        {
            //_repo.GetTreninkyForClenKlubuViewAsync();

            return null;
        }
    }
}
