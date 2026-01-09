using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditTrenerViewModel : INotifyPropertyChanged
    {
        #region Services

        private readonly ITreneriService _treneriService;
        private readonly IOsobyService _osobyService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;

        #endregion

        #region Commands

        public IAsyncRelayCommand SaveTrenerCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        #endregion

        #region Properties
        public int Zkusenost { get; set; }

        public ObservableCollection<OsobaDTO> Osoby { get; }
        public OsobaDTO VybranaOsoba { get; set; }

        #endregion

        private TrenerDTO? _editingTrener;

        public AddOrEditTrenerViewModel(
            ITreneriService treneriService,
            IOsobyService osobyService,
            INavigationService navigationService,
            IMessageService messageService)
        {
            _treneriService = treneriService;
            _osobyService = osobyService;
            _navigationService = navigationService;
            _messageService = messageService;

            Osoby = new ObservableCollection<OsobaDTO>();

            SaveTrenerCommand = new AsyncRelayCommand(SaveTrener);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public async Task LoadOsobyAsync()
        {
            var data = await _osobyService.GetAllOsoby();
            Osoby.Clear();
            foreach (var item in data) {
                if (item.TypOsoby == 'T')
                {
                    Osoby.Add(item);
                }
            }
        }

        public async Task SaveTrener()
        {
            try
            {
                var dto = new TrenerDTO
                {
                    Osoba = VybranaOsoba,
                    Zkusenost = Zkusenost
                };

                if (_editingTrener == null)
                    await _treneriService.AddTrenera(dto);
                else
                    await _treneriService.UpdateTrenera(dto);

                CloseWindow();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public void SetTrener(TrenerDTO trener)
        {
            _editingTrener = trener;
            
            Zkusenost = trener.Zkusenost;

            VybranaOsoba =
                Osoby.FirstOrDefault(o => o.OsobaId == trener.Osoba.OsobaId);
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
