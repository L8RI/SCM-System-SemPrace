using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Enums;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class SoutezeViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<SoutezDTO> Souteze { get; } = new();

        private readonly ISoutezeService _soutezeService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly ISessionService _sessionService;

        public SoutezDTO VybranaSoutez { get; set; }

        public IAsyncRelayCommand DeleteSoutezCommand { get; }
        public IAsyncRelayCommand ShowAddSoutezWindowCommand { get; }
        public IAsyncRelayCommand ShowEditSoutezWindowCommand { get; }
        public IAsyncRelayCommand ShowSoutezniZapasyWindowCommand { get; }
        public IAsyncRelayCommand ShowVysledkyCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public SoutezeViewModel(
            ISoutezeService soutezeService,
            INavigationService navigationService,
            IMessageService messageService,
            ISessionService sessionService)
        {
            _soutezeService = soutezeService;
            _navigationService = navigationService;
            _messageService = messageService;
            _sessionService = sessionService;

            DeleteSoutezCommand = new AsyncRelayCommand(async () => {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await DeleteSoutez();
            });
            CloseWindowCommand = new RelayCommand(_ => _navigationService.CloseCurrentWindow());

            ShowAddSoutezWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await _navigationService.ShowAddSoutezWindow(async () => await InitializeAsync());
            });

            ShowEditSoutezWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranaSoutez == null) return;
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await _navigationService.ShowEditSoutezWindow(VybranaSoutez, async () => await InitializeAsync());
            });

            ShowSoutezniZapasyWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranaSoutez == null) return;
                await _navigationService.ShowSoutezniZapasyWindow(VybranaSoutez.Id);
            });

            ShowVysledkyCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranaSoutez == null) return;
                await _navigationService.ShowVysledkySoutezeWindow(VybranaSoutez);
            });
        }

        public async Task InitializeAsync()
        {
            var data = await _soutezeService.GetAllSouteze();
            Souteze.Clear();
            foreach (var soutez in data)
            {
                Souteze.Add(soutez);
                Debug.WriteLine($"[Souteze ViewModel] {soutez.CenaId}: {soutez.CenaCastka}");
            }
        }

        private async Task DeleteSoutez()
        {
            if (VybranaSoutez == null) return;
            await _soutezeService.DeleteSouteze(VybranaSoutez.Id);
            Souteze.Remove(VybranaSoutez);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
