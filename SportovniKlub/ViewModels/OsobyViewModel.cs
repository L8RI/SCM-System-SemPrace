using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class OsobyViewModel : INotifyPropertyChanged
    {
        #region Properties
        public ObservableCollection<OsobaDTO> Osoby { get; set; }
        private IOsobyService _osobyService { get; set; }
        private INavigationService _navigationService { get; set; }
        public IAsyncRelayCommand DeleteOsobaCommand { get; set; }
        public IAsyncRelayCommand ShowAddOsobaWindowCommand { get; set; }
        public IAsyncRelayCommand ShowEditOsobaWindowCommand { get; set; }
        public RelayCommand CloseWindowCommand { get; }
        public OsobaDTO VybranaOsoba { get; set; }
        #endregion

        public OsobyViewModel(IOsobyService osobyService, INavigationService navigationService)
        {
            _osobyService = osobyService;
            _navigationService = navigationService;

            Osoby = new ObservableCollection<OsobaDTO>();

            DeleteOsobaCommand = new AsyncRelayCommand(DeleteOsoba);

            ShowAddOsobaWindowCommand = new AsyncRelayCommand(async () =>
            {
                await _navigationService.ShowAddOsobaWindow(async () =>
                {
                    await LoadOsobyAsync();
                });
            });

            ShowEditOsobaWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranaOsoba != null)
                {
                    await _navigationService.ShowEditOsobaWindow(VybranaOsoba, async () =>
                    {
                        await LoadOsobyAsync();
                    });
                }
            });

            CloseWindowCommand = new RelayCommand(_ =>
            {
                CloseWindow();
            });
        }

        public async Task LoadOsobyAsync()
        {
            var data = await _osobyService.GetAllOsoby();
            Osoby.Clear();
            foreach (var osoba in data)
            {
                Osoby.Add(osoba);
            }
        }

        public async Task DeleteOsoba()
        {
            if (VybranaOsoba != null)
            {
                int id = VybranaOsoba.OsobaId;
                Osoby.Remove(VybranaOsoba);
                await _osobyService.Delete(id);
            }
        }

        public void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
