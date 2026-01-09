using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace SportovniKlub.ViewModels
{
    public class VysledkyZapasuViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<VysledekZapasu> Vysledky { get; } = new();

        private readonly IVysledkyZapasuService _service;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        private readonly ISessionService _sessionService;

        public VysledekZapasu VybranyVysledek { get; set; }

        public IAsyncRelayCommand DeleteVysledekCommand { get; }
        public IAsyncRelayCommand ShowEditVysledekCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public VysledkyZapasuViewModel(
            IVysledkyZapasuService service,
            IMessageService messageService,
            INavigationService navigationService,
            ISessionService sessionService)
        {
            _service = service;
            _messageService = messageService;
            _navigationService = navigationService;
            _sessionService = sessionService;

            DeleteVysledekCommand = new AsyncRelayCommand(async _ =>
            {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await DeleteVysledek();
                _navigationService.CloseCurrentWindow();
            });

            CloseWindowCommand = new RelayCommand(async _ =>
            {
                _navigationService.CloseCurrentWindow();
            });

            ShowEditVysledekCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyVysledek == null)
                {
                    return;
                }

                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }

                await _navigationService.ShowEditVysledekZapasuWindow(
                    VybranyVysledek,
                    async () =>
                    {
                        _navigationService.CloseCurrentWindow();
                    });
            });
        }

        public async Task<bool> LoadVysledekAsync(ZapasDTO zapas)
        {

            var data = await _service.GetVysledekZapasu(zapas.ZapasId);
            Vysledky.Clear();

            if (data == null)
            {
                bool add = _messageService.ShowConfirmation(
                    "K tomuto zápasu zatím neexistuje výsledek.\nChcete ho přidat?",
                    "Výsledek nenalezen"
                );

                if (add)
                {
                    if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                    {
                        _messageService.ShowMessage("Nemáte přístup");
                        return false;
                    }
                    await _navigationService.ShowAddVysledekZapasuWindow(zapas);
                }

                return false;
            }

            Vysledky.Add(data);
            return true;
        }

        private async Task DeleteVysledek()
        {
            if (VybranyVysledek == null) return;

            await _service.DeleteVysledek(VybranyVysledek.Id);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
