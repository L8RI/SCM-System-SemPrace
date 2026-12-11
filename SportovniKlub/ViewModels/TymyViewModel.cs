using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class TymyViewModel : INotifyPropertyChanged
    {
        #region Properties
        public ObservableCollection<TymDTO> Tymy { get; set; }
        private ITymyService _tymyService { get; set; }
        private ISessionService _sessionService { get; set; }
        private IMessageService _messageService { get; set; }
        private INavigationService _navigationService { get; set; }
        private readonly IAnalytikaService _analytikaService;
        public IAsyncRelayCommand DeleteTymCommand { get; set; }
        public IAsyncRelayCommand ShowAddTymyWindowCommand { get; set; }
        public IAsyncRelayCommand ShowAddClenaKlubuDoTymuWindowCommand { get; set; }
        public IAsyncRelayCommand ShowEditTymyWindowCommand { get; set; }
        public IAsyncRelayCommand ShowClenoveKlubuVTymu { get; }
        public IAsyncRelayCommand ShowZapasyTymu { get; }
        public IAsyncRelayCommand ShowUspesnostTymuCommand { get; }
        public RelayCommand CloseWindowCommand { get; }
        public TymDTO VybranyTym { get; set; }

        #endregion

        public TymyViewModel(ITymyService tymyService, INavigationService navigationService, 
            ISessionService sessionService, IMessageService messageService, IAnalytikaService analytikaService)
        {
            _tymyService = tymyService;
            _navigationService = navigationService;
            _sessionService = sessionService;
            _messageService = messageService;
            _analytikaService = analytikaService;

            Tymy = new ObservableCollection<TymDTO>();

            DeleteTymCommand = new AsyncRelayCommand(async () => {
                if (_sessionService.CurrentUser.Role is not (Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await DeleteTym();
            });

            ShowAddTymyWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role is not (Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await _navigationService.ShowAddTymWindow(async () =>
                {
                    await LoadTymyAsync();
                });
            });

            ShowAddClenaKlubuDoTymuWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                if (VybranyTym != null)
                {
                    await _navigationService.ShowAddClenKlubuDoTymuWindow(VybranyTym.TymID, async () =>
                    {
                        await LoadTymyAsync();
                    });
                }
            });

            ShowEditTymyWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role is not (Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                if (VybranyTym != null)
                {
                    await _navigationService.ShowEditTymWindow(VybranyTym, async () => 
                        { await LoadTymyAsync(); }
                    );
                }
            });

            ShowClenoveKlubuVTymu = new AsyncRelayCommand(async () =>
            {
                if (VybranyTym == null) { return; }
                await _navigationService.ShowClenoveKlubuZTymuWindow(VybranyTym.TymID);
            });

            ShowZapasyTymu = new AsyncRelayCommand(async () =>
            {
                if (VybranyTym == null) { return; }
                await _navigationService.ShowZapasyTymuWindow(VybranyTym.TymID);
            });

            ShowUspesnostTymuCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyTym == null) { return; }
                var uspesnost = await _analytikaService.GetUspesnostTymuAsync(VybranyTym.TymID);
                _messageService.ShowMessage($"Úspěšnost týmu {VybranyTym.NazevTymu}: {uspesnost:N2} %");
            });

            CloseWindowCommand = new RelayCommand(_ =>
            {
                CloseWindow();
            });
        }

        public async Task LoadTymyAsync()
        {
            List<TymDTO> data;
            if (_sessionService.CurrentUser.Role == Role.ADMIN || _sessionService.CurrentUser.Role == Role.NEOVERENY)
            {
                data = await _tymyService.GetTymy(null);
            } else
            {
                data = await _tymyService.GetTymy(_sessionService.CurrentUser.OsobaId);
            }
            Tymy.Clear();
            foreach (var tym in data)
            {
                Tymy.Add(tym);
            }
        }

        public async Task DeleteTym()
        {
            int id = VybranyTym.TymID;
            Tymy.Remove(VybranyTym);
            await _tymyService.DeleteTym(id);
        }

        public void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
