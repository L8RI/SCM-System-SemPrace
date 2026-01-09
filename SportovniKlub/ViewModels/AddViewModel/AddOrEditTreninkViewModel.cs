using CommunityToolkit.Mvvm.Input;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditTreninkViewModel
    {
        #region Properties

        public ObservableCollection<TrenerDTO> Treneri { get; }
        public TrenerDTO VybranyTrener { get; set; }

        public DateTime? VybraneDatum { get; set; }

        public ObservableCollection<SportovniDisciplinaDTO> SportovniDiscipliny { get; }
        public SportovniDisciplinaDTO VybranaDisciplina { get; set; }

        public ObservableCollection<TypTreninku> TypyTreninku { get; }
        public TypTreninku VybranyTypTreninku { get; set; }

        public DateTime? Datum { get; set; }

        public IAsyncRelayCommand AddTreninkCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        private readonly INavigationService _navigationService;
        private readonly ITreninkyService _service;
        private readonly IMessageService _messageService;
        private readonly ITreneriService _treneriService;
        private readonly ISportovniDisciplinaService _disciplinyService;
        private readonly ITypyTreninkuService _typyTreninkuService;

        #endregion

        private TreninkDTO _editingTrenink;

        public AddOrEditTreninkViewModel(
            ITreninkyService service,
            IMessageService messageService,
            ITreneriService treneriService,
            ISportovniDisciplinaService disciplinaService,
            ITypyTreninkuService typyService,
            INavigationService navigationService)
        {
            _navigationService = navigationService;
            _service = service;
            _messageService = messageService;
            _treneriService = treneriService;
            _disciplinyService = disciplinaService;
            _typyTreninkuService = typyService;

            Treneri = new ObservableCollection<TrenerDTO>();
            SportovniDiscipliny = new ObservableCollection<SportovniDisciplinaDTO>();
            TypyTreninku = new ObservableCollection<TypTreninku>();

            AddTreninkCommand = new AsyncRelayCommand(SaveTrenink);

            CloseWindowCommand = new RelayCommand(_ => 
            {
                CloseWindow();
            });
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        #region Load data

        public async Task LoadTreneriAsync()
        {
            var data = await _treneriService.GetAllTreneri();
            foreach (var item in data)
            {
                Treneri.Add(item);
            }
        }

        public async Task LoadDisciplinyAsync()
        {
            var data = await _disciplinyService.GetAllDiscipliny();
            foreach (var item in data)
            {
                SportovniDiscipliny.Add(item);
            }
        }

        public async Task LoadTypyAsync()
        {
            var data = await _typyTreninkuService.GetAllTypyTreninku();
            foreach (var item in data)
            {
                TypyTreninku.Add(item);
            }
        }

        #endregion

        public async Task SaveTrenink()
        {
            try
            {
                var dto = new TreninkDTO
                {
                    TreninkID = _editingTrenink?.TreninkID ?? 0,
                    TrenerId = VybranyTrener.Id,
                    Datum = VybraneDatum.Value,
                    DisciplinaId = VybranaDisciplina.Id,
                    TypTreninkuId = VybranyTypTreninku.Id
                };

                if (_editingTrenink == null)
                {
                    await _service.AddTrenink(dto);
                } else
                {
                    await _service.UpdateTrenink(dto);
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

        public void SetTrenink(TreninkDTO trenink)
        {
            _editingTrenink = trenink;

            VybranyTrener = Treneri.FirstOrDefault(t => t.Id == trenink.TrenerId);
            VybraneDatum = trenink.Datum;
            VybranaDisciplina = SportovniDiscipliny.FirstOrDefault(s => s.Id == trenink.DisciplinaId);
            VybranyTypTreninku = TypyTreninku.FirstOrDefault(typ => typ.Id == trenink.TypTreninkuId);
        }
    }
}
