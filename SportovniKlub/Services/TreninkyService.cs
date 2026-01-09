using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SportovniKlub.Services
{
    public class TreninkyService : ITreninkyService
    {
        private readonly ISessionService _sessionService;
        private readonly UzivateleRepository _uzivateleRepository;
        private readonly IUnitOfWork _uow;
        private readonly TreninkyRepository _repo;
        private readonly SportovniDisciplinyRepository _disciplinaRepo;
        private readonly TypyTreninkuRepository _typyTreninkuRepository;
        private readonly TreneriRepository _treneriRepository;
        private readonly ITreninkyMapper _treninkMapper;

        public TreninkyService(IUnitOfWork uow, TreninkyRepository repo, 
            ITreninkyMapper treninkMapper, SportovniDisciplinyRepository disciplinaRepo,
            TypyTreninkuRepository typyTreninkuRepository, TreneriRepository treneriRepository,
            ISessionService sessionService, UzivateleRepository uzivateleRepository)
        {
            _uow = uow;
            _repo = repo;
            _treninkMapper = treninkMapper;
            _disciplinaRepo = disciplinaRepo;
            _typyTreninkuRepository = typyTreninkuRepository;
            _treneriRepository = treneriRepository;
            _sessionService = sessionService;
            _uzivateleRepository = uzivateleRepository;
        }

        public async Task<List<TreninkDTO>> GetAllTreninkyAsync()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                List<Trenink> treninky;

                var user = _sessionService.CurrentUser;

                if (user.Role == Role.ADMIN)
                {
                    treninky = await _repo.ShowTreninkyAsync();
                }
                else
                {
                    if (user.OsobaId == null)
                    {
                        treninky = await _repo.ShowTreninkyAsync();
                    }
                    else
                    {
                        char? typOsoby =
                            await _uzivateleRepository.GetTypOsobyFromUzivatelId(user.Id);

                        treninky = typOsoby switch
                        {
                            'T' => await _repo.GetTreninkyForTrenerAsync(user.OsobaId.Value),
                            'C' => await _repo.GetTreninkyForClenKlubuAsync(user.OsobaId.Value),
                            _ => await _repo.ShowTreninkyAsync()
                        };
                    }
                }

                var discipliny = (await _disciplinaRepo.GetAllDisciplineAsync())
                    .ToDictionary(d => d.SportovniDisciplinaId);

                var treneri = (await _treneriRepository.GetAllTreneri())
                    .ToDictionary(t => t.TrenerId);

                var typyTreninku = (await _typyTreninkuRepository.GetAll())
                    .ToDictionary(t => t.Id);

                foreach (var t in treninky)
                {
                    if (discipliny.TryGetValue(t.SportDisciplinaId, out var d))
                        t.SportDisciplina = d;

                    if (treneri.TryGetValue(t.TrenerID, out var tr))
                        t.Trener = tr;

                    if (typyTreninku.TryGetValue(t.TypTreninkuID, out var typ))
                        t.TypTreninkuNazev = typ;
                }

                return treninky
                    .Select(t => _treninkMapper.ToDTO(t))
                    .ToList();
            });
        }


        //public async Task<List<TreninkDTO>> GetAllTreninkyAsync(int? id)
        //{
        //    return await _uow.ExecuteQuery(async () =>
        //    {
        //        List<Trenink> treninky = new List<Trenink>();
        //        //if (_sessionService.CurrentUser.Role.Equals(Role.ADMIN))
        //        //{
        //        //    treninky = await _repo.ShowTreninkyAsync();
        //        //}
        //        //else if (_sessionService.CurrentUser.Role.Equals(Role.CLEN_KLUBU))
        //        //{
        //        //    treninky = await _repo.GetTreninkyForClenKlubuAsync(_sessionService.CurrentUser.OsobaId!.Value);
        //        //}
        //        //else if (_sessionService.CurrentUser.Role.Equals(Role.TRENER))
        //        //{
        //        //    treninky = await _repo.GetTreninkyForTrenerAsync(_sessionService.CurrentUser.OsobaId!.Value);
        //        //}
        //        if (id == null)
        //        {
        //            treninky = await _repo.ShowTreninkyAsync(); 
        //        } else
        //        {
        //            treninky = await _repo.ShowTreninkyAsync(id);
        //        }

        //        var discipliny = (await _disciplinaRepo.GetAllDisciplineAsync()).ToDictionary(d => d.SportovniDisciplinaId);
        //        var trener = (await _treneriRepository.GetAllTreneri()).ToDictionary(t => t.TrenerId);
        //        var typTreninku = (await _typyTreninkuRepository.GetAll()).ToDictionary(typy => typy.Id);


        //        foreach (var t in treninky)
        //        {
        //            if (discipliny.TryGetValue(t.SportDisciplinaId, out var d))
        //                t.SportDisciplina = d;
        //            if (trener.TryGetValue(t.TrenerID, out var tr))
        //                t.Trener = tr;
        //            if (typTreninku.TryGetValue(t.TypTreninkuID, out var typ))
        //                t.TypTreninkuNazev = typ;
        //        }

        //        return treninky.Select(t => _treninkMapper.ToDTO(t)).ToList();
        //    });
        //}


        public async Task AddTrenink(TreninkDTO treninkDTO)
        {
            var trenink = _treninkMapper.ToEntity(treninkDTO);

            await _uow.Execute(async () =>
            {
                await _repo.AddTrenink(trenink);
            });
        }

        public async Task UpdateTrenink(TreninkDTO dto)
        {
            var trenink = _treninkMapper.ToEntity(dto);

            Debug.WriteLine($"[Service] Trener Id: {dto.TrenerId}");
            Debug.WriteLine($"[Service] Disciplina Id: {dto.DisciplinaId}");

            await _uow.Execute(async () =>
            {
                await _repo.UpdateTrenink(trenink);
            });
        }

        public async Task DeleteTrenink(int id)
        {
            await _uow.Execute(async () =>
            {
                await _repo.DeleteTrenink(id);
            });
        }
    }
}
