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
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels
{
    public class TreninkyViewModel : INotifyPropertyChanged
    {
        #region Properties

        public ObservableCollection<TreninkDTO> Treninky { get; set; }

        private readonly ITreninkyService _treninkyService;

        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        private readonly ISessionService _sessionService;

        public event PropertyChangedEventHandler? PropertyChanged;

        public RelayCommand CloseTreninkyWindowCommand { get; }
        public IAsyncRelayCommand ShowAddTreninkWindowCommand { get; }
        public IAsyncRelayCommand ShowEditTreninkWindowCommand { get; }
        public IAsyncRelayCommand ShowClenoveProTreninkCommand { get; }
        public IAsyncRelayCommand ShowNaplanovatTreninkClenuKlubuCommand { get; }
        public IAsyncRelayCommand DeleteTreninkCommand { get; }
        public TreninkDTO VybranyTrenink { get; set; }

        #endregion

        public TreninkyViewModel(ITreninkyService treninkyService, IMessageService messageService, 
            INavigationService navigationService, ISessionService sessionService)
        {
            _navigationService = navigationService;
            _treninkyService = treninkyService;
            _messageService = messageService;
            _sessionService = sessionService;
            Treninky = new ObservableCollection<TreninkDTO>();

            CloseTreninkyWindowCommand = new RelayCommand(_ =>
            {
                CloseWindow();
            });

            DeleteTreninkCommand = new AsyncRelayCommand(DeleteTrenink);

            ShowAddTreninkWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role == Role.CLEN_KLUBU)
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await _navigationService.ShowAddTreninkWindow(async () =>
                {
                    await InitializeAsync();
                });
            });

            ShowEditTreninkWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role == Role.CLEN_KLUBU) 
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return; 
                }
                if (VybranyTrenink == null) { return; }
                await _navigationService.ShowEditTreninkWindow(VybranyTrenink, async () =>
                {
                    await InitializeAsync();
                });
            });

            ShowClenoveProTreninkCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyTrenink == null) { Debug.WriteLine("[TreninkyViewModel] Vybrany trenink je null");  return; }
                await _navigationService.ShowClenoveKlubuForTreninkWindow(VybranyTrenink.TreninkID);
            });

            ShowNaplanovatTreninkClenuKlubuCommand = new AsyncRelayCommand(async () =>
            {
                if (_sessionService.CurrentUser.Role is not (Role.TRENER or Role.ADMIN))
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return;
                }
                await _navigationService.ShowAddTreninkProClenaKlubuWindow(VybranyTrenink.TreninkID);
            });
        }

        public async Task InitializeAsync()
        {
            var data = await _treninkyService.GetAllTreninkyAsync();
            Treninky.Clear();
            foreach (var t in data)
            {
                Treninky.Add(t);
            }
        }

        private async Task DeleteTrenink()
        {
            if (_sessionService.CurrentUser.Role == Role.CLEN_KLUBU)
            {
                _messageService.ShowMessage("Nemáte přístup");
                return;
            }
            if (VybranyTrenink == null) return;
            await _treninkyService.DeleteTrenink(VybranyTrenink.TreninkID);
            Treninky.Remove(VybranyTrenink);
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }
    }
}
