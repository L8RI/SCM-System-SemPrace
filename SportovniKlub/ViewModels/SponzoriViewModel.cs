using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class SponzoriViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<SponzorDTO> Sponzori { get; set; }

        private readonly ISponzoriService _sponzoriService;
        private readonly INavigationService _navigationService;

        public SponzorDTO VybranySponzor { get; set; }

        public IAsyncRelayCommand DeleteSponzorCommand { get; }
        public IAsyncRelayCommand ShowAddSponzorWindowCommand { get; }
        public IAsyncRelayCommand ShowEditSponzorWindowCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public SponzoriViewModel(ISponzoriService sponzoriService, INavigationService navigationService)
        {
            _sponzoriService = sponzoriService;
            _navigationService = navigationService;

            Sponzori = new ObservableCollection<SponzorDTO>();

            DeleteSponzorCommand = new AsyncRelayCommand(DeleteSponzor);

            ShowAddSponzorWindowCommand = new AsyncRelayCommand(async () =>
            {
                await _navigationService.ShowAddSponzorWindow(async () =>
                {
                    await LoadSponzoriAsync();
                });
            });

            ShowEditSponzorWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranySponzor != null)
                {
                    await _navigationService.ShowEditSponzorWindow(
                        VybranySponzor,
                        async () => await LoadSponzoriAsync()
                    );
                }
            });

            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public async Task LoadSponzoriAsync()
        {
            var data = await _sponzoriService.GetAllSponzori();
            Sponzori.Clear();
            foreach (var s in data)
                Sponzori.Add(s);
        }

        public async Task DeleteSponzor()
        {
            int id = VybranySponzor.Id;
            Sponzori.Remove(VybranySponzor);
            await _sponzoriService.DeleteSponzor(id);
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
