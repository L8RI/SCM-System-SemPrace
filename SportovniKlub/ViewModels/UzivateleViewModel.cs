using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class UzivateleViewModel
    {
        private readonly IUzivateleService _service;
        private readonly INavigationService _navigationService;
        private readonly ISessionService _sessionService;
        private readonly IMessageService _messageService;
        private readonly IHistorieZmenService _historieZmenService;

        public ObservableCollection<Uzivatel> Uzivatele { get; } = new();

        public Uzivatel VybranyUzivatel { get; set; }

        public IAsyncRelayCommand DeleteUzivatelCommand { get; }
        public IAsyncRelayCommand ShowAddUzivatelWindowCommand { get; }
        public IAsyncRelayCommand ShowEditUzivatelWindowCommand { get; }
        public IAsyncRelayCommand EmulateUserCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public UzivateleViewModel(
            IUzivateleService service,
            INavigationService navigation,
            ISessionService sessionService,
            IMessageService messageService,
            IHistorieZmenService historieZmenService)
        {
            _service = service;
            _navigationService = navigation;
            _sessionService = sessionService;
            _messageService = messageService;
            _historieZmenService = historieZmenService;

            ShowAddUzivatelWindowCommand = new AsyncRelayCommand(async () =>
            {
                await _navigationService.ShowAddUzivateleWindow(async () =>
                {
                    await Load();
                });
            });

            ShowEditUzivatelWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyUzivatel != null)
                {
                    await _navigationService.ShowEditUzivateleWindow(VybranyUzivatel, async () =>
                    {
                        await Load();
                    });
                }
            });

            DeleteUzivatelCommand = new AsyncRelayCommand(Delete);
            EmulateUserCommand = new AsyncRelayCommand(EmulateUserAsync);

            CloseWindowCommand = new RelayCommand(_ => _navigationService.CloseCurrentWindow());
        }

        private async Task EmulateUserAsync()
        {
            if (VybranyUzivatel == null)
            {
                _messageService.ShowMessage("Vyberte prosím uživatele pro emulaci.");
                return;
            }

            var current = _sessionService.CurrentUser;
            if (current == null || current.Role != Role.ADMIN)
            {
                _messageService.ShowMessage("Emulaci může provádět pouze administrátor.");
                return;
            }

            if ((VybranyUzivatel.Role == Role.CLEN_KLUBU || VybranyUzivatel.Role == Role.TRENER) && VybranyUzivatel.OsobaId == null)
            {
                _messageService.ShowMessage("Nelze emulovat uživatele bez přiřazeného OSOBA_ID.");
                return;
            }

            var admin = _sessionService.OriginalAdminUser ?? current;
            _sessionService.OriginalAdminUser = admin;
            _sessionService.CurrentUser = VybranyUzivatel;

            Debug.WriteLine($"[RO4] Admin {admin.PrihlasovaciJmeno} zahájil emulaci uživatele {VybranyUzivatel.PrihlasovaciJmeno} ({VybranyUzivatel.Role}).");
            try
            {
                await _historieZmenService.AddZaznam(new HistorieZmen(
                    0,
                    "UZIVATELE",
                    "EMULACE",
                    DateTime.Now,
                    admin.PrihlasovaciJmeno,
                    $"Admin: {admin.PrihlasovaciJmeno}",
                    $"Emulace uživatele: {VybranyUzivatel.PrihlasovaciJmeno} ({VybranyUzivatel.Role})"
                ));
            }
            catch { }

            var mainVm = App.ServiceProvider.GetRequiredService<MainViewModel>();
            mainVm.RefreshAfterEmulation();
        }

        public async Task Load()
        {
            Uzivatele.Clear();
            var data = await _service.GetAllUzivatele();
            foreach (var u in data)
                Uzivatele.Add(u);
        }

        private async Task Delete()
        {
            if (VybranyUzivatel == null) return;
            await _service.DeleteUzivatele(VybranyUzivatel.Id);
            Uzivatele.Remove(VybranyUzivatel);
        }
    }
}
