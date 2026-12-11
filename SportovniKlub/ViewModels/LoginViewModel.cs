using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Security;
using SportovniKlub.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private IUzivateleService _uzivateleService;
        private IMessageService _messageService;
        private INavigationService _navigationService;
        private ISessionService _sessionService;
        private readonly IAppErrorLogger _errorLogger;
        public IAsyncRelayCommand ShowMainWindowCommand { get; set; }
        public RelayCommand ShowRegistrationWindowCommand { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Id { get; set; }
        public string Login { get; set; }
        public string Heslo { get; set; }

        public LoginViewModel(IUzivateleService uzivateleService, IMessageService messageService, 
            INavigationService navigationService, ISessionService sessionService, IAppErrorLogger errorLogger)
        {
            _uzivateleService = uzivateleService;
            _messageService = messageService;
            _navigationService = navigationService;
            _sessionService = sessionService;
            _errorLogger = errorLogger;
            ShowMainWindowCommand = new AsyncRelayCommand(ShowMainWindow);
            ShowRegistrationWindowCommand = new RelayCommand(_ =>
            {
                ShowRegistrationWindow();
            });
        }

        private async Task ShowMainWindow()
        {
            bool check = await CompareLoginAndHeslo();

            if (check == true)
            {   
                if (_sessionService.CurrentUser.Role == Role.CLEN_KLUBU || _sessionService.CurrentUser.Role == Role.TRENER)
                {
                    if (_sessionService.CurrentUser.OsobaId == null)
                    {
                        _messageService.ShowMessage("Osoba nezjištěna (Osoba je null)");
                        return;
                    }
                }
                await _navigationService.ShowMainWindow();
                _navigationService.CloseLoginWindow();
                Debug.WriteLine($"[LoginViewModel] {_sessionService.CurrentUser.Role}");
            }
        }

        private void ShowRegistrationWindow()
        {
            _navigationService.ShowRegistrationWindow();
            _navigationService.CloseLoginWindow();
        }

        private async Task<bool> CompareLoginAndHeslo()
        {
            try
            {
                var uzivatel = await _uzivateleService.GetUzivatelByLogin(Login);
                if (uzivatel == null)
                {
                    _messageService.ShowMessage("Uživatel nenalezen");
                    return false;
                }

                if (!PasswordHasher.Verify(Heslo, uzivatel.HashovaneHeslo, uzivatel.SaltHeslo))
                {
                    _messageService.ShowMessage("Špatné heslo");
                    return false;
                }

                _sessionService.CurrentUser = uzivatel;
                return true;
            }
            catch (Exception ex)
            {
                _errorLogger.LogError(Login, "Přihlášení (WPF)", ex);
                _messageService.ShowMessage($"Chyba: {ex.Message}");
                return false;
            }
        }

    }
}
