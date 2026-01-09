using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Enums;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class VysledkySouteziViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<VysledekSoutezeDTO> Vysledky { get; } = new();

        private readonly IVysledkySouteziService _service;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        private readonly ISessionService _sessionService;

        public VysledekSoutezeDTO VybranyVysledek { get; set; }

        public IAsyncRelayCommand DeleteVysledekCommand { get; }
        public IAsyncRelayCommand ShowAddVysledekCommand { get; }
        public IAsyncRelayCommand ShowEditVysledekCommand { get; }
        public IAsyncRelayCommand CloseWindowCommand { get; }

        public VysledkySouteziViewModel(
            IVysledkySouteziService service,
            INavigationService navigationService,
            IMessageService messageService,
            ISessionService sessionService)
        {
            _service = service;
            _navigationService = navigationService;
            _messageService = messageService;
            _sessionService = sessionService;

            DeleteVysledekCommand = new AsyncRelayCommand(async () => {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await DeleteVysledek();
                _navigationService.CloseCurrentWindow();
            });

            CloseWindowCommand = new AsyncRelayCommand(async () =>
            {
                _navigationService.CloseCurrentWindow();
            });

            ShowEditVysledekCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyVysledek == null) return;
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }

                await _navigationService.ShowEditVysledekWindow(
                    VybranyVysledek,
                    async () => _navigationService.CloseCurrentWindow());
            });
        }

        public async Task<bool> LoadAsync(SoutezDTO soutez)
        {
            Vysledky.Clear();

            var data = await _service.GetVysledky(soutez.Id);

            if (data == null || data.Count == 0)
            {
                bool add = _messageService.ShowConfirmation(
                    "Pro tuto soutěž zatím neexistuje výsledek.\nChcete ho přidat?",
                    "Výsledek nenalezen"
                );

                if (add)
                {
                    if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                    {
                        _messageService.ShowMessage("Nemáte přístup");
                        return false;
                    }

                    await _navigationService.ShowAddVysledekWindow(soutez);
                }

                return false;
            }

            foreach (var v in data)
            {
                Vysledky.Add(v);
            }
            return true;
        }


        private async Task DeleteVysledek()
        {
            if (VybranyVysledek == null) return;
            await _service.DeleteVysledek(VybranyVysledek.SoutezId, VybranyVysledek.TymId);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
