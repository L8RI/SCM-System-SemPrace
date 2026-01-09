using CommunityToolkit.Mvvm.Input;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditZapasViewModel
    {
        #region Properties

        public ObservableCollection<TymDTO> Tymy { get; }
        public TymDTO VybranyTym { get; set; }

        public ObservableCollection<SoutezDTO> Souteze { get; }
        public SoutezDTO VybranaSoutez { get; set; }

        public DateTime? Datum { get; set; }
        public string Souper { get; set; }

        public IAsyncRelayCommand SaveZapasCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        #endregion

        #region Services

        private readonly IZapasyService _zapasyService;
        private readonly ITymyService _tymyService;
        private readonly ISoutezeService _soutezeService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;

        #endregion

        private ZapasDTO _editingZapas;

        public AddOrEditZapasViewModel(
            IZapasyService zapasyService,
            ITymyService tymyService,
            ISoutezeService soutezeService,
            IMessageService messageService,
            INavigationService navigationService)
        {
            _zapasyService = zapasyService;
            _tymyService = tymyService;
            _soutezeService = soutezeService;
            _messageService = messageService;
            _navigationService = navigationService;

            Tymy = new ObservableCollection<TymDTO>();
            Souteze = new ObservableCollection<SoutezDTO>();

            SaveZapasCommand = new AsyncRelayCommand(SaveZapasAsync);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        #region Load data

        public async Task LoadTymyAsync()
        {
            Tymy.Clear();
            var data = await _tymyService.GetTymy(null);
            foreach (var item in data)
                Tymy.Add(item);
        }

        public async Task LoadSoutezeAsync()
        {
            Souteze.Clear();
            var data = await _soutezeService.GetAllSouteze();
            foreach (var item in data)
                Souteze.Add(item);
        }

        #endregion

        private async Task SaveZapasAsync()
        {
            try
            {
                var dto = new ZapasDTO
                {
                    ZapasId = _editingZapas?.ZapasId ?? 0,
                    TymId = VybranyTym.TymID,
                    SoutezId = VybranaSoutez.Id,
                    Datum = Datum.Value,
                    Souper = Souper
                };

                if (_editingZapas == null)
                    await _zapasyService.AddZapas(dto);
                else
                    await _zapasyService.UpdateZapas(dto);

                CloseWindow();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.ToString());
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.ToString());
            }
        }

        public void SetZapas(ZapasDTO zapas)
        {
            _editingZapas = zapas;

            VybranyTym = Tymy.FirstOrDefault(t => t.TymID == zapas.TymId);
            VybranaSoutez = Souteze.FirstOrDefault(s => s.Id == zapas.SoutezId);
            Datum = zapas.Datum;
            Souper = zapas.Souper;
        }
    }
}
