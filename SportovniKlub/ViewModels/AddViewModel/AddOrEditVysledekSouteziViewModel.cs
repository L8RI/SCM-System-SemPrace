using CommunityToolkit.Mvvm.Input;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditVysledekSouteziViewModel
    {
        public int SoutezId { get; set; }
        public ObservableCollection<TymDTO> Tymy { get; set; }
        public TymDTO VybranyTym { get; set; }
        public int Misto { get; set; }

        private readonly IVysledkySouteziService _service;
        private readonly INavigationService _navigationService;
        private readonly ITymyService _tymyService;
        private readonly IMessageService _messageService;

        private VysledekSoutezeDTO _editing;

        private SoutezDTO _soutez;

        public IAsyncRelayCommand SaveCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public AddOrEditVysledekSouteziViewModel(
            IVysledkySouteziService service,
            INavigationService navigationService, ITymyService tymyService,
            IMessageService messageService)
        {
            _service = service;
            _navigationService = navigationService;
            _tymyService = tymyService;
            _messageService = messageService;

            Tymy = new ObservableCollection<TymDTO>();

            SaveCommand = new AsyncRelayCommand(SaveAsync);
            CloseWindowCommand = new RelayCommand(_ => _navigationService.CloseCurrentWindow());
        }

        public async Task LoadTymy()
        {
            var data = await _tymyService.GetTymy(null);
            foreach (var item in data)
            {
                Tymy.Add(item);
            }
        }

        public void SetSoutez(SoutezDTO soutezDTO)
        {
            _soutez = soutezDTO;
        }

        public void SetVysledek(VysledekSoutezeDTO vysledek)
        {
            _editing = vysledek;
            SoutezId = vysledek.SoutezId;
            Misto = vysledek.Misto;
        }

        private async Task SaveAsync()
        {
            try
            {
                var entity = new VysledekSouteze(_editing?.SoutezId ?? _soutez.Id, VybranyTym.TymID, Misto);

                if (_editing == null)
                    await _service.AddVysledek(entity);
                else
                    await _service.UpdateVysledek(entity);

                _navigationService.CloseCurrentWindow();
            } catch (OracleException oex)
            {
                _messageService.ShowMessage("Týmová disciplína neodpovídá soutěžní disciplíně.");
            }
        }
    }
}
