using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System.ComponentModel;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditSponzorViewModel : INotifyPropertyChanged
    {
        private readonly ISponzoriService _sponzoriService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;

        private SponzorDTO? _editingSponzor;

        public IAsyncRelayCommand SaveSponzorCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public string Nazev { get; set; }

        public AddOrEditSponzorViewModel(
            ISponzoriService sponzoriService,
            INavigationService navigationService,
            IMessageService messageService)
        {
            _sponzoriService = sponzoriService;
            _navigationService = navigationService;
            _messageService = messageService;

            SaveSponzorCommand = new AsyncRelayCommand(SaveSponzor);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public async Task SaveSponzor()
        {
            try
            {
                var dto = new SponzorDTO
                {
                    Id = _editingSponzor?.Id ?? 0,
                    Nazev = Nazev
                };

                if (_editingSponzor == null)
                    await _sponzoriService.AddSponzor(dto);
                else
                    await _sponzoriService.UpdateSponzor(dto);

                CloseWindow();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public void SetSponzor(SponzorDTO sponzor)
        {
            _editingSponzor = sponzor;
            Nazev = sponzor.Nazev;
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
