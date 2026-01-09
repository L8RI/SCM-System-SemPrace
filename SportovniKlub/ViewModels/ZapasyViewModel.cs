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
    public class ZapasyViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ZapasDTO> Zapasy { get; } = new();

        private readonly IZapasyService _zapasyService;
        private readonly INavigationService _navigationService;
        private readonly ISessionService _sessionService;
        private readonly IMessageService _messageService;

        private ZapasyLoadMode _loadMode = ZapasyLoadMode.All;
        private int _filterId;

        public ZapasyLoadMode LoadMode => _loadMode;
        public int FilterId => _filterId;

        public ZapasDTO VybranyZapas { get; set; }

        public IAsyncRelayCommand ShowVysledekCommand { get; }
        public IAsyncRelayCommand ShowAddZapasWindowCommand { get; }
        public IAsyncRelayCommand ShowEditZapasWindowCommand { get; }
        public IAsyncRelayCommand DeleteZapasCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public ZapasyViewModel(
            IZapasyService zapasyService,
            INavigationService navigationService,
            ISessionService sessionService,
            IMessageService messageService)
        {
            _zapasyService = zapasyService;
            _navigationService = navigationService;
            _sessionService = sessionService;
            _messageService = messageService;

            DeleteZapasCommand = new AsyncRelayCommand(async () => {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                DeleteZapas();
            });

            ShowVysledekCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyZapas == null) return;

                await _navigationService.ShowVysledekZapasuWindow(VybranyZapas);
            });

            ShowEditZapasWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyZapas == null) return;

                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }

                await _navigationService.ShowEditZapasWindow(VybranyZapas,
                    async () =>
                {
                    await LoadZapasyAsync();
                });
            });

            ShowAddZapasWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }

                await _navigationService.ShowAddZapasWindow(async () =>
                {
                    await LoadZapasyAsync();
                });
            });

            CloseWindowCommand = new RelayCommand(_ => { _navigationService.CloseCurrentWindow(); });
        }

        public void SetZapasyTymu(int tymId)
        {
            _loadMode = ZapasyLoadMode.Tym;
            _filterId = tymId;
        }

        public void SetSoutezniZapasy(int tymId)
        {
            _loadMode = ZapasyLoadMode.Soutez;
            _filterId = tymId;
        }

        public async Task LoadZapasyAsync()
        {
            var data = _loadMode switch
            {
                ZapasyLoadMode.Tym => await _zapasyService.GetZapasyTymu(_filterId),
                ZapasyLoadMode.Soutez => await _zapasyService.GetSoutezniZapasy(_filterId),
                _ => await _zapasyService.GetAllZapasy()
            };

            Zapasy.Clear();
            foreach (var zapas in data)
                Zapasy.Add(zapas);
        }

        private async Task DeleteZapas()
        {
            if (VybranyZapas == null) return;

            int id = VybranyZapas.ZapasId;
            Zapasy.Remove(VybranyZapas);
            await _zapasyService.DeleteZapas(id);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
