using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditVysledekZapasuViewModel
    {
        public int ZapasId { get; set; }
        public KonecnyVysledek KonecnyVysledek { get; set; }
        public ObservableCollection<KonecnyVysledek> MozneVysledky { get; set; }
        public string SkoreTym1 { get; set; }
        public string SkoreTym2 { get; set; }

        public IAsyncRelayCommand SaveVysledekCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        private readonly IVysledkyZapasuService _service;
        private readonly INavigationService _navigationService;

        private VysledekZapasu _editing;
        private ZapasDTO _zapas;

        public AddOrEditVysledekZapasuViewModel(
            IVysledkyZapasuService service,
            INavigationService navigationService)
        {
            _service = service;
            _navigationService = navigationService;

            MozneVysledky = new ObservableCollection<KonecnyVysledek>(
                (KonecnyVysledek[])Enum.GetValues(typeof(KonecnyVysledek)));

            SaveVysledekCommand = new AsyncRelayCommand(SaveVysledekAsync);
            CloseWindowCommand = new RelayCommand(_ => _navigationService.CloseCurrentWindow());
        }

        public void SetZapas(ZapasDTO zapasDTO)
        {
            _zapas = zapasDTO;
            ZapasId = zapasDTO.ZapasId;
        }

        public void SetVysledek(VysledekZapasu vysledek)
        {
            _editing = vysledek;

            ZapasId = vysledek.Id;
            KonecnyVysledek = vysledek.KonecnyVysledek;
            SkoreTym1 = vysledek?.SkoreTym1;
            SkoreTym2 = vysledek?.SkoreTym2;
        }

        private async Task SaveVysledekAsync()
        {
            var dto = new VysledekZapasu
            (
                _editing?.Id ?? ZapasId,
                KonecnyVysledek,
                SkoreTym1,
                SkoreTym2
            );

            if (_editing == null)
                await _service.AddVysledek(dto);
            else
                await _service.UpdateVysledek(dto);

            _navigationService.CloseCurrentWindow();
        }
    }
}
