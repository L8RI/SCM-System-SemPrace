using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class TypyTreninkuViewModel : INotifyPropertyChanged
    {
        #region Properties
        public ObservableCollection<TypTreninku> TypyTreninku { get; set; }
        private ITypyTreninkuService _service { get; set; }
        private INavigationService _navigationService { get; set; }
        public IAsyncRelayCommand DeleteTypCommand { get; set; }
        public IAsyncRelayCommand ShowAddTypWindowCommand { get; set; }
        public IAsyncRelayCommand ShowEditTypWindowCommand { get; set; }
        public RelayCommand CloseWindowCommand { get; }
        public TypTreninku VybranyTyp { get; set; }
        #endregion

        public TypyTreninkuViewModel(ITypyTreninkuService service, INavigationService navigationService)
        {
            _service = service;
            _navigationService = navigationService;

            TypyTreninku = new ObservableCollection<TypTreninku>();

            DeleteTypCommand = new AsyncRelayCommand(DeleteTyp);

            ShowAddTypWindowCommand = new AsyncRelayCommand(async () =>
            {
                await _navigationService.ShowAddTypTreninkuWindow(async () =>
                {
                    await LoadTypyAsync();
                });
            });

            ShowEditTypWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranyTyp != null)
                {
                    await _navigationService.ShowEditTypTreninkuWindow(VybranyTyp, async () =>
                    {
                        await LoadTypyAsync();
                    });
                }
            });

            CloseWindowCommand = new RelayCommand(_ =>
            {
                CloseWindow();
            });
        }

        public async Task LoadTypyAsync()
        {
            var data = await _service.GetAllTypyTreninku();
            TypyTreninku.Clear();
            foreach (var typ in data)
            {
                TypyTreninku.Add(typ);
            }
        }

        public async Task DeleteTyp()
        {
            if (VybranyTyp != null)
            {
                await _service.DeleteTyp(VybranyTyp.Id);
                TypyTreninku.Remove(VybranyTyp);
            }
        }

        public void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
