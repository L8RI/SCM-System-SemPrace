using CommunityToolkit.Mvvm.Input;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class TreneriViewModel : INotifyPropertyChanged
    {
        #region Properties
        public ObservableCollection<TrenerDTO> Treneri { get; set; }
        private ITreneriService _treneriService { get; set; }
        private INavigationService _navigationService { get; set; }
        private IMessageService _messageService { get; set; }
        private readonly ISessionService _sessionService;
        public IAsyncRelayCommand DeleteTrenerCommand { get; set; }
        public IAsyncRelayCommand ShowAddTrenerWindowCommand { get; set; }
        public IAsyncRelayCommand ShowEditTrenerWindowCommand { get; set; }
        public RelayCommand CloseWindowCommand { get; }
        public TrenerDTO VybranyTrener { get; set; }
        #endregion

        public TreneriViewModel(ITreneriService treneriService, INavigationService navigationService, IMessageService messageService, ISessionService sessionService)
        {
            _treneriService = treneriService;
            _navigationService = navigationService;
            _messageService = messageService;
            _sessionService = sessionService;

            Treneri = new ObservableCollection<TrenerDTO>();

            DeleteTrenerCommand = new AsyncRelayCommand(DeleteTrener);

            ShowAddTrenerWindowCommand = new AsyncRelayCommand(async () =>
            {
                await _navigationService.ShowAddTrenerWindow(async () =>
                {
                    await LoadTreneriAsync();
                });
            });

            ShowEditTrenerWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyTrener != null)
                {
                    await _navigationService.ShowEditTrenerWindow(VybranyTrener, async () =>
                    {
                        await LoadTreneriAsync();
                    });
                }
            });

            CloseWindowCommand = new RelayCommand(_ =>
            {
                CloseWindow();
            });
        }

        public async Task LoadTreneriAsync()
        {
            var hide = SportovniKlub.Security.PersonalDataMasker.ShouldHide(_sessionService.CurrentUser, _sessionService.HidePersonalData);
            var data = await _treneriService.GetAllTreneri();
            Treneri.Clear();
            foreach (var item in data)
            {
                if (item.Osoba != null)
                    item.Osoba.Mail = SportovniKlub.Security.PersonalDataMasker.MaskEmail(item.Osoba.Mail, hide);
                Treneri.Add(item);
            }
        }

        public async Task DeleteTrener()
        {
            try
            {
                if (VybranyTrener != null)
                {
                    int id = VybranyTrener.Id;
                    await _treneriService.DeleteTrenera(id);
                    Treneri.Remove(VybranyTrener);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
            }
        }

        public void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
