using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Views;
using SportovniKlub.Views.ViewsControl;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ISessionService _sessionService;
        private readonly INavigationService _navigationService;
        private readonly IHistorieZmenService _historieZmenService;

        public bool IsEmulating => _sessionService.IsEmulating;
        public string EmulationInfo => IsEmulating
            ? $"Emulace: {_sessionService.CurrentUser?.PrihlasovaciJmeno} ({_sessionService.CurrentUser?.Role})"
            : string.Empty;

        #region Current View (Right panel)

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        #endregion

        #region Commands & Menu

        public bool IsAdmin => _sessionService.CurrentUser?.Role == Role.ADMIN;
        public string PrivacyButtonText => _sessionService.HidePersonalData ? "Zobrazit osobní údaje" : "Skrýt osobní údaje";
        public RelayCommand LogoutCommand { get; }
        public RelayCommand TogglePrivacyCommand { get; }
        public IAsyncRelayCommand StopEmulationCommand { get; }
        public ObservableCollection<MenuButton> MenuButtons { get; private set;  }

        #endregion

        public MainViewModel(
            ISessionService sessionService,
            INavigationService navigationService,
            IHistorieZmenService historieZmenService)
        {
            _sessionService = sessionService;
            _navigationService = navigationService;
            _historieZmenService = historieZmenService;

            LogoutCommand = new RelayCommand(_ => Logout());
            TogglePrivacyCommand = new RelayCommand(_ => TogglePrivacy());
            StopEmulationCommand = new AsyncRelayCommand(StopEmulationAsync);
        }

        #region Navigation (Right panel content)

        private async Task OpenZapasy()
        {
            CurrentView = await _navigationService.ShowZapasyWindow();
        }

        private async Task OpenTymy()
        {
            CurrentView = await _navigationService.ShowTymyWindow();
        }

        private async Task OpenTreninky()
        {
            CurrentView = await _navigationService.ShowTreninkyWindow();
        }

        private async Task OpenSouteze()
        {
            CurrentView = await _navigationService.ShowSoutezeWindow();
        }

        private async Task OpenOsoby()
        {
            CurrentView = await _navigationService.ShowOsobyWindow();
        }

        private async Task OpenTypyTreninku()
        {
            CurrentView = await _navigationService.ShowTypyTreninkuWindow();
        }

        private async Task OpenCeny()
        {
            CurrentView = await _navigationService.ShowCenyWindow();
        }

        private async Task OpenDiscipliny()
        {
            CurrentView = await _navigationService.ShowDisciplinyWindow();
        }

        private async Task OpenSponzori()
        {
            CurrentView = await _navigationService.ShowSponzoriWindow();
        }

        private async Task OpenTreneri()
        {
            CurrentView = await _navigationService.ShowTreneriWindow();
        }

        private async Task OpenClenoveKlubu()
        {
            CurrentView = await _navigationService.ShowClenoveKlubuWindow();
        }

        private async Task OpenUzivatele()
        {
            CurrentView = await _navigationService.ShowUzivateleWindow();
        }

        private async Task OpenBinarniObsah()
        {
            CurrentView = await _navigationService.ShowBinarniObsahWindow();
        }

        private async Task OpenZebrek()
        {
            CurrentView = await _navigationService.ShowZebrekWindow();
        }

        private async Task OpenKatalogDb()
        {
            CurrentView = await _navigationService.ShowKatalogDbWindow();
        }

        private async Task OpenErrorLog()
        {
            CurrentView = await _navigationService.ShowErrorLogWindow();
        }

        private void TogglePrivacy()
        {
            _sessionService.HidePersonalData = !_sessionService.HidePersonalData;
            OnPropertyChanged(nameof(PrivacyButtonText));
            CurrentView = null;
        }

        public void RefreshAfterEmulation()
        {
            CurrentView = null;
            InitializeMenu();
            OnPropertyChanged(nameof(MenuButtons));
            OnPropertyChanged(nameof(IsEmulating));
            OnPropertyChanged(nameof(EmulationInfo));
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(PrivacyButtonText));
        }

        private async Task StopEmulationAsync()
        {
            var original = _sessionService.OriginalAdminUser;
            if (original == null) return;

            var emulated = _sessionService.CurrentUser;
            _sessionService.CurrentUser = original;
            _sessionService.OriginalAdminUser = null;

            Debug.WriteLine($"[RO4] Admin {original.PrihlasovaciJmeno} ukončil emulaci uživatele {emulated?.PrihlasovaciJmeno}.");
            try
            {
                await _historieZmenService.AddZaznam(new HistorieZmen(
                    0,
                    "UZIVATELE",
                    "EMUL_END",
                    System.DateTime.Now,
                    original.PrihlasovaciJmeno,
                    $"Emulovaný: {emulated?.PrihlasovaciJmeno}",
                    $"Návrat na admina: {original.PrihlasovaciJmeno}"
                ));
            }
            catch { }

            RefreshAfterEmulation();
        }

        #endregion

        #region Logout

        private void Logout()
        {
            _sessionService.OriginalAdminUser = null;
            _sessionService.CurrentUser = null;
            OnPropertyChanged(nameof(IsEmulating));
            OnPropertyChanged(nameof(EmulationInfo));
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(PrivacyButtonText));
            CurrentView = null;
            MenuButtons.Clear();
            _navigationService.ShowLoginWindow();
            _navigationService.CloseMainWindow();
            Debug.WriteLine("User logged out");
        }

        #endregion

        public void SetView(object view)
        {
            CurrentView = view; 
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void InitializeMenu()
        {
            var allButtons = new[]
            {
                new MenuButton
                {
                    Name = "Zápasy",
                    Command = new AsyncRelayCommand(OpenZapasy),
                    Icon = "../Images/ball.png",
                    Background = "#FFE91E63",
                    AllowedRoles = new[] { Role.ADMIN, Role.NEOVERENY }
                },
                new MenuButton
                {
                    Name = _sessionService.CurrentUser.Role == Role.ADMIN || _sessionService.CurrentUser.Role == Role.NEOVERENY
                        ? "Týmy"
                        : "Můj tým",
                    Command = new AsyncRelayCommand(OpenTymy),
                    Icon = "../Images/multiple-persons.png",
                    Background = "#FF9800",
                    AllowedRoles = new[] { Role.ADMIN, Role.CLEN_KLUBU, Role.TRENER }
                },
                new MenuButton
                {
                    Name = "Sponzoři",
                    Command = new AsyncRelayCommand(OpenSponzori),
                    Icon = "../Images/multiple-persons.png",
                    Background = "#795548",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = _sessionService.CurrentUser.Role == Role.ADMIN
                        ? "Tréninky"
                        : "Moje tréninky",
                    Command = new AsyncRelayCommand(OpenTreninky),
                    Icon = "../Images/shoe-icon.png",
                    Background = "#FF3F51B5",
                    AllowedRoles = new[] { Role.ADMIN, Role.CLEN_KLUBU, Role.TRENER }
                },
                new MenuButton
                {
                    Name = "Soutěže",
                    Command = new AsyncRelayCommand(OpenSouteze),
                    Icon = "../Images/ball.png",
                    Background = "#9C27B0",
                    AllowedRoles = new[] { Role.ADMIN, Role.NEOVERENY }
                },
                new MenuButton
                {
                    Name = "Osoby",
                    Command = new AsyncRelayCommand(OpenOsoby),
                    Icon = "../Images/multiple-persons.png",
                    Background = "#FF5722",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Typy",
                    Command = new AsyncRelayCommand(OpenTypyTreninku),
                    Icon = "../Images/shoe-icon.png",
                    Background = "#2196F3",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Ceny",
                    Command = new AsyncRelayCommand(OpenCeny),
                    Icon = "../Images/trophy.png",
                    Background = "#FFC107",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Discipliny",
                    Command = new AsyncRelayCommand(OpenDiscipliny),
                    Icon = "../Images/ball.png",
                    Background = "#F44336",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Trenéři",
                    Command = new AsyncRelayCommand(OpenTreneri),
                    Icon = "../Images/single-person.png",
                    Background = "#009688",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Členové",
                    Command = new AsyncRelayCommand(OpenClenoveKlubu),
                    Icon = "../Images/single-person.png",
                    Background = "#009688",
                    AllowedRoles = new[] { Role.ADMIN, Role.NEOVERENY }
                },
                new MenuButton
                {
                    Name = "Uživatelé",
                    Command = new AsyncRelayCommand(OpenUzivatele),
                    Icon = "../Images/single-person.png",
                    Background = "#009688",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Soubory",
                    Command = new AsyncRelayCommand(OpenBinarniObsah),
                    Icon = "../Images/single-person.png",
                    Background = "#009688",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Žebříček",
                    Command = new AsyncRelayCommand(OpenZebrek),
                    Icon = "../Images/trophy.png",
                    Background = "#607D8B",
                    AllowedRoles = new[] { Role.ADMIN, Role.TRENER }
                },
                new MenuButton
                {
                    Name = "Katalog DB",
                    Command = new AsyncRelayCommand(OpenKatalogDb),
                    Icon = "../Images/trophy.png",
                    Background = "#455A64",
                    AllowedRoles = new[] { Role.ADMIN }
                },
                new MenuButton
                {
                    Name = "Log chyb",
                    Command = new AsyncRelayCommand(OpenErrorLog),
                    Icon = "../Images/trophy.png",
                    Background = "#D32F2F",
                    AllowedRoles = new[] { Role.ADMIN }
                }
            };

            MenuButtons = new ObservableCollection<MenuButton>(
                allButtons.Where(b => b.AllowedRoles.Contains(_sessionService.CurrentUser.Role))
            );
        }
    }

    public class MenuButton
    {
        public string Name { get; set; }
        public IAsyncRelayCommand Command { get; set; }
        public string Icon { get; set; }
        public string Background { get; set; }
        public Role[] AllowedRoles { get; set; }
    }
}
