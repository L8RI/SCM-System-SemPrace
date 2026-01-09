using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class RegistrationViewModel : INotifyPropertyChanged
    {
        private readonly IUzivateleService _uzivateleService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;

        public IAsyncRelayCommand RegisterCommand { get; }
        public RelayCommand ShowLoginWindowCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        private string _login;
        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
            }
        }

        private string _heslo;
        public string Heslo
        {
            get => _heslo;
            set
            {
                _heslo = value;
                OnPropertyChanged();
            }
        }

        public RegistrationViewModel(
            IUzivateleService uzivateleService,
            IMessageService messageService,
            INavigationService navigationService)
        {
            _uzivateleService = uzivateleService;
            _messageService = messageService;
            _navigationService = navigationService;

            RegisterCommand = new AsyncRelayCommand(Register);
            ShowLoginWindowCommand = new RelayCommand(_ => {
                ShowLoginWindow();
            });
        }

        private async Task Register()
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Heslo))
            {
                _messageService.ShowMessage("Vyplňte přihlašovací jméno a heslo.");
                return;
            }

            try
            {
                await _uzivateleService.CreateUzivatele(Login, Heslo);

                _messageService.ShowMessage("Registrace proběhla úspěšně.");
                _navigationService.ShowLoginWindow();
                _navigationService.CloseRegistrationWindow();
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage("Uživatel s tímto jménem již existuje.");
            }
        }

        private void ShowLoginWindow()
        {
            _navigationService.ShowLoginWindow();
            _navigationService.CloseRegistrationWindow();
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
