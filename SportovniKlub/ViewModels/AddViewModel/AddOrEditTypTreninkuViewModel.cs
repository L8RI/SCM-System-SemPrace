using SportovniKlub.Interfaces.Services;
using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditTypTreninkuViewModel : INotifyPropertyChanged
    {
        #region Properties

        private ITypyTreninkuService _service { get; set; }
        private INavigationService _navigationService { get; set; }
        public IAsyncRelayCommand SaveTypCommand { get; set; }
        public RelayCommand CloseWindowCommand { get; }

        public string Nazev { get; set; }

        #endregion

        private TypTreninku? _editingTyp;

        public AddOrEditTypTreninkuViewModel(ITypyTreninkuService service, INavigationService navigationService)
        {
            _service = service;
            _navigationService = navigationService;

            SaveTypCommand = new AsyncRelayCommand(SaveTyp);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public void SetTyp(TypTreninku typ)
        {
            _editingTyp = typ;
            Nazev = typ.Nazev;
        }

        public async Task SaveTyp()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Nazev))
                    throw new Exception("Název typu treninku nesmí být prázdný.");

                if (_editingTyp == null)
                {
                    var newTyp = new TypTreninku(0, Nazev);
                    await _service.AddTyp(newTyp);
                }
                else
                {
                    _editingTyp.Nazev = Nazev;
                    await _service.UpdateTyp(_editingTyp);
                }

                CloseWindow();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "Chyba", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
