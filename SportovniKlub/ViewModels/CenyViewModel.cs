using CommunityToolkit.Mvvm.Input;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace SportovniKlub.ViewModels
{
    public class CenyViewModel : INotifyPropertyChanged
    {
        private readonly ICenyService _cenyService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;

        public ObservableCollection<Cena> Ceny { get; set; } = new ObservableCollection<Cena>();
        public Cena VybranaCena { get; set; }

        public IAsyncRelayCommand LoadCommand { get; }
        public IAsyncRelayCommand DeleteCommand { get; }
        public IAsyncRelayCommand ShowAddWindowCommand { get; }
        public IAsyncRelayCommand ShowEditWindowCommand { get; }
        public RelayCommand CloseCommand { get; }

        public CenyViewModel(ICenyService cenyService, INavigationService navigationService, IMessageService messageService)
        {
            _cenyService = cenyService;
            _navigationService = navigationService;
            _messageService = messageService;

            LoadCommand = new AsyncRelayCommand(LoadAsync);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync);
            ShowAddWindowCommand = new AsyncRelayCommand(async () =>
            {
                await _navigationService.ShowAddCenaWindow(async () =>
                {
                    await LoadAsync();
                });
            });

            ShowEditWindowCommand = new AsyncRelayCommand(async () =>
            {
                try
                {
                    if (VybranaCena == null) { return; }
                    await _navigationService.ShowEditCenaWindow(VybranaCena, async () =>
                    {
                        await LoadAsync();
                    });
                }
                catch (OracleException ex) 
                {
                    _messageService.ShowMessage(ex.Message);
                }  
                catch (Exception ex)
                {
                    _messageService.ShowMessage(ex.Message);
                }
            });

            CloseCommand = new RelayCommand(_ => _navigationService.CloseCurrentWindow());
        }

        public async Task LoadAsync()
        {
            Ceny.Clear();
            var data = await _cenyService.GetAllCeny();
            foreach (var c in data)
                Ceny.Add(c);
        }

        public async Task DeleteAsync()
        {
            if (VybranaCena != null)
            {
                await _cenyService.DeleteCena(VybranaCena.Id);
                Ceny.Remove(VybranaCena);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
