using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class ZebrekViewModel : INotifyPropertyChanged
    {
        private readonly IAnalytikaService _analytikaService;
        private readonly ITymyService _tymyService;
        private readonly IClenoveKlubuService _clenoveService;
        private readonly ITreninkyService _treninkyService;
        private readonly ISoutezeService _soutezeService;
        private readonly IMessageService _messageService;

        public ObservableCollection<ZebrekClenuDTO> Zebrek { get; } = new();
        public ObservableCollection<DoporucenyTreninkDTO> DoporuceneTreninky { get; } = new();
        public ObservableCollection<TymDTO> Tymy { get; } = new();
        public ObservableCollection<ClenKlubuDTO> Clenove { get; } = new();
        public ObservableCollection<TreninkDTO> Treninky { get; } = new();
        public ObservableCollection<SoutezDTO> Souteze { get; } = new();

        private ZebrekClenuDTO? _vybranyClen;
        public ZebrekClenuDTO? VybranyClen
        {
            get => _vybranyClen;
            set { _vybranyClen = value; OnPropertyChanged(nameof(VybranyClen)); }
        }

        private string _souhrnAktivity = "Vyberte člena v žebříčku a klikněte na 'Aktivita & Doporučení'.";
        public string SouhrnAktivity
        {
            get => _souhrnAktivity;
            set { _souhrnAktivity = value; OnPropertyChanged(nameof(SouhrnAktivity)); }
        }

        // Parametry procedur
        public DateTime DatumOd { get; set; } = DateTime.Today.AddMonths(-1);
        public DateTime DatumDo { get; set; } = DateTime.Today;
        public int MinTreninku { get; set; } = 2;

        public ClenKlubuDTO? PrestupClen { get; set; }
        public TymDTO? PrestupTym { get; set; }

        public TreninkDTO? RegTrenink { get; set; }
        public TymDTO? RegTym { get; set; }
        public int VychoziBody { get; set; } = 10;

        public SoutezDTO? RozpisSoutez { get; set; }
        public DateTime PrvniDatum { get; set; } = DateTime.Today.AddDays(7);
        public int IntervalDny { get; set; } = 7;

        public IAsyncRelayCommand ShowAktivitaCommand { get; }
        public IAsyncRelayCommand PrepocetBonusuCommand { get; }
        public IAsyncRelayCommand PrestupHraceCommand { get; }
        public IAsyncRelayCommand HromadnaRegistraceCommand { get; }
        public IAsyncRelayCommand GenerovatRozpisCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public ZebrekViewModel(
            IAnalytikaService analytikaService,
            ITymyService tymyService,
            IClenoveKlubuService clenoveService,
            ITreninkyService treninkyService,
            ISoutezeService soutezeService,
            IMessageService messageService)
        {
            _analytikaService = analytikaService;
            _tymyService = tymyService;
            _clenoveService = clenoveService;
            _treninkyService = treninkyService;
            _soutezeService = soutezeService;
            _messageService = messageService;

            ShowAktivitaCommand = new AsyncRelayCommand(ShowAktivitaAsync);
            PrepocetBonusuCommand = new AsyncRelayCommand(PrepocetBonusuAsync);
            PrestupHraceCommand = new AsyncRelayCommand(PrestupHraceAsync);
            HromadnaRegistraceCommand = new AsyncRelayCommand(HromadnaRegistraceAsync);
            GenerovatRozpisCommand = new AsyncRelayCommand(GenerovatRozpisAsync);
        }

        public async Task LoadAsync()
        {
            Zebrek.Clear();
            foreach (var item in await _analytikaService.GetZebrekClenuAsync())
                Zebrek.Add(item);

            Tymy.Clear();
            foreach (var t in await _tymyService.GetTymy(null))
                Tymy.Add(t);

            Clenove.Clear();
            foreach (var c in await _clenoveService.GetAllClenove())
                Clenove.Add(c);

            Treninky.Clear();
            foreach (var tr in await _treninkyService.GetAllTreninkyAsync())
                Treninky.Add(tr);

            Souteze.Clear();
            foreach (var s in await _soutezeService.GetAllSouteze())
                Souteze.Add(s);
        }

        private async Task ShowAktivitaAsync()
        {
            if (VybranyClen == null)
            {
                _messageService.ShowMessage("Vyberte prosím člena v žebříčku.");
                return;
            }

            try
            {
                SouhrnAktivity = await _analytikaService.GetSouhrnAktivityClenaAsync(VybranyClen.ClenKlubuId);
                DoporuceneTreninky.Clear();
                foreach (var tr in await _analytikaService.GetDoporuceneTreninkyAsync(VybranyClen.ClenKlubuId))
                    DoporuceneTreninky.Add(tr);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage($"Chyba: {ex.Message}");
            }
        }

        private async Task PrepocetBonusuAsync()
        {
            try
            {
                var count = await _analytikaService.PrepocetBonusuZaObdobiAsync(DatumOd, DatumDo, MinTreninku);
                _messageService.ShowMessage($"Bonusové body přepočítány. Aktualizováno členů: {count}.");
                await LoadAsync();
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage($"Chyba: {ex.Message}");
            }
        }

        private async Task PrestupHraceAsync()
        {
            if (PrestupClen == null || PrestupTym == null)
            {
                _messageService.ShowMessage("Vyberte hráče a cílový tým.");
                return;
            }

            try
            {
                var msg = await _analytikaService.PrestupHraceAsync(PrestupClen.Id, PrestupTym.TymID);
                _messageService.ShowMessage(msg);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage($"Chyba: {ex.Message}");
            }
        }

        private async Task HromadnaRegistraceAsync()
        {
            if (RegTrenink == null || RegTym == null)
            {
                _messageService.ShowMessage("Vyberte trénink a tým.");
                return;
            }

            try
            {
                var count = await _analytikaService.HromadnaRegistraceNaTreninkAsync(RegTrenink.TreninkID, RegTym.TymID, VychoziBody);
                _messageService.ShowMessage($"Zapsáno hráčů na trénink: {count}.");
                await LoadAsync();
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage($"Chyba: {ex.Message}");
            }
        }

        private async Task GenerovatRozpisAsync()
        {
            if (RozpisSoutez == null)
            {
                _messageService.ShowMessage("Vyberte soutěž.");
                return;
            }

            try
            {
                var count = await _analytikaService.GenerovatRozpisZapasuAsync(RozpisSoutez.Id, PrvniDatum, IntervalDny);
                _messageService.ShowMessage($"Vygenerováno nových zápasů: {count}.");
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage($"Chyba: {ex.Message}");
            }
        }
    }
}
