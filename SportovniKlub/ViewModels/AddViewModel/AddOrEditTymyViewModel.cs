using SportovniKlub.Interfaces.Services;
using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.Windows;
using System.Diagnostics;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditTymyViewModel
    {

        #region Properties

        private IMessageService _messageService { get; set; }
        private ITymyService _tymyService { get; set; }
        private ITreneriService _treneriService { get; set; }
        private ISportovniDisciplinaService _sportovniDisciplinaService { get; set; }
        private ISponzoriService _sponzoriService { get; set; }
        private INavigationService _navigationService { get; set; }
        public IAsyncRelayCommand AddTymCommand { get; set; }
        public RelayCommand CloseWindowCommand { get; }

        public string NazevTymu { get; set; }
        public int PocetHracu {  get; set; }
        public decimal Plat { get; set; }
        public int PocetTrofeji { get; set; }
        public decimal VyseOdmen { get; set; }
        public ObservableCollection<SportovniDisciplinaDTO> SportovniDiscipliny { get; }
        public SportovniDisciplinaDTO VybranaDisciplina { get; set; }
        public ObservableCollection<SponzorDTO> Sponzori { get; }
        public SponzorDTO? VybranySponzor { get; set; }
        public ObservableCollection<TrenerDTO> Treneri { get; }
        public TrenerDTO VybranyTrener { get; set; }

        #endregion

        private TymDTO? _editingTym;

        public AddOrEditTymyViewModel(ITymyService tymyService, ITreneriService treneriService, 
            ISportovniDisciplinaService sportovniDisciplinaService, ISponzoriService sponzoriService,
            INavigationService navigationService, IMessageService messageService)
        {
            _tymyService = tymyService;
            _treneriService = treneriService;
            _sportovniDisciplinaService = sportovniDisciplinaService;
            _sponzoriService = sponzoriService;
            _navigationService = navigationService;
            _messageService = messageService;

            Treneri = new ObservableCollection<TrenerDTO>();
            SportovniDiscipliny = new ObservableCollection<SportovniDisciplinaDTO>();
            Sponzori = new ObservableCollection<SponzorDTO>();

            AddTymCommand = new AsyncRelayCommand(SaveTym);

            CloseWindowCommand = new RelayCommand(_ =>
            {
                CloseWindow();
            });
        }

        #region Load data

        public async Task LoadTreneriAsync()
        {
            var data = await _treneriService.GetAllTreneri();
            Treneri.Clear();
            foreach (var item in data)
            {
                if (item.Zkusenost >= 5)
                {
                    Debug.WriteLine($"[AddOrEditTymyViewModel] Trener Id: {item.Id}, Zkusenost: {item.Zkusenost}");
                    Treneri.Add(item);
                }
            }
        }

        public async Task LoadDisciplinyAsync()
        {
            var data = await _sportovniDisciplinaService.GetAllDiscipliny();
            SportovniDiscipliny.Clear();
            foreach (var item in data)
            {
                SportovniDiscipliny.Add(item);
            }
        }

        public async Task LoadSponzoriAsync()
        {
            var data = await _sponzoriService.GetAllSponzori();
            Sponzori.Clear();
            foreach (var item in data)
            {
                Sponzori.Add(item);
            }
        }

        #endregion

        public async Task SaveTym()
        {
            try
            {
                var dto = new TymDTO
                {
                    TymID = _editingTym?.TymID ?? 0,
                    NazevTymu = NazevTymu,
                    PocetHracu = PocetHracu,
                    Plat = Plat,
                    PocetTrofeju = PocetTrofeji,
                    VyseOdmen = VyseOdmen,
                    SportovniDisciplinaId = VybranaDisciplina.Id,
                    SponzorId = VybranySponzor?.Id,
                    TrenerId = VybranyTrener.Id,
                };

                if (VybranaDisciplina.Id != VybranyTrener.Osoba.SportovniDisciplinaId)
                {
                    _messageService.ShowMessage("Sportovní disciplína týmu musí odpovídat disciplíně trenéra");
                    return;
                }

                if (_editingTym == null)
                {
                    await _tymyService.AddTym(dto);
                } else
                {
                    await _tymyService.UpdateTym(dto);
                }
                CloseWindow();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public void SetTym(TymDTO tym)
        {
            _editingTym = tym;

            NazevTymu = tym.NazevTymu;
            PocetHracu = tym.PocetHracu;
            Plat = tym.Plat;
            PocetTrofeji = tym.PocetTrofeju;
            VyseOdmen = tym.VyseOdmen;

            VybranaDisciplina = SportovniDiscipliny.FirstOrDefault(d => d.Id == tym.SportovniDisciplinaId);
            VybranyTrener = Treneri.FirstOrDefault(t => t.Id == tym.TrenerId);
            VybranySponzor = Sponzori.FirstOrDefault(s => s.Id == tym.SponzorId.GetValueOrDefault());
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
