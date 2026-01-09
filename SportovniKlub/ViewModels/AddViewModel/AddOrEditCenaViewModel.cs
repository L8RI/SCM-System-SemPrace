using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditCenaViewModel : INotifyPropertyChanged
    {
        private readonly ICenyService _service;
        private readonly INavigationService _navigationService;

        public string CastkaText { get; set; }
        public bool TrofejFlag { get; set; }

        public IAsyncRelayCommand SaveCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        private Cena? _editingCena;

        public AddOrEditCenaViewModel(ICenyService service, INavigationService navigationService)
        {
            _service = service;
            _navigationService = navigationService;

            SaveCommand = new AsyncRelayCommand(SaveCena);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public void SetCena(Cena cena)
        {
            _editingCena = cena;
            CastkaText = cena.Castka.ToString();
            TrofejFlag = cena.TrofejFlag;
        }

        public async Task SaveCena()
        {
            if (!decimal.TryParse(CastkaText, out decimal castka))
            {
                System.Windows.MessageBox.Show("Částka musí být číslo.", "Chyba");
                return;
            }

            if (_editingCena == null)
            {
                var newCena = new Cena(0, castka, TrofejFlag);
                await _service.AddCena(newCena);
            }
            else
            {
                _editingCena.Castka = castka;
                _editingCena.TrofejFlag = TrofejFlag;
                await _service.UpdateCena(_editingCena);
            }

            CloseWindow();
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
