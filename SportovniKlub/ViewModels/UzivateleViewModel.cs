using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace SportovniKlub.ViewModels
{
    public class UzivateleViewModel
    {
        private readonly IUzivateleService _service;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Uzivatel> Uzivatele { get; } = new();

        public Uzivatel VybranyUzivatel { get; set; }

        public IAsyncRelayCommand DeleteUzivatelCommand { get; }
        public IAsyncRelayCommand ShowAddUzivatelWindowCommand { get; }
        public IAsyncRelayCommand ShowEditUzivatelWindowCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public UzivateleViewModel(IUzivateleService service, INavigationService navigation)
        {
            _service = service;
            _navigationService = navigation;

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

            CloseWindowCommand = new RelayCommand(_ => _navigationService.CloseCurrentWindow());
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
