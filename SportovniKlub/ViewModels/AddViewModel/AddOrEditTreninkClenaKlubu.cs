using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditTreninkClenaKlubuViewModel : ObservableObject
    {
        private readonly ITreninkyClenaService _treninkyClenaService;
        private readonly INavigationService _navigationService;

        private int _treninkId = 0;
        private int _clenKlubuId = 0;
        public int _Body { get; set; }


        public AddOrEditTreninkClenaKlubuViewModel(
            ITreninkyClenaService treninkyClenaService,
            INavigationService navigationService)
        {
            _treninkyClenaService = treninkyClenaService;
            _navigationService = navigationService;

            SaveClenCommand = new AsyncRelayCommand(SaveClenAsync);
            CloseWindowCommand = new AsyncRelayCommand(CloseWindowAsync);
        }

        #region Commands

        public IAsyncRelayCommand SaveClenCommand { get; }
        public IAsyncRelayCommand CloseWindowCommand { get; }

        #endregion

        #region Methods

        private async Task SaveClenAsync()
        {
            var newEntity = new TreninkClenaKlubu
                 (
                     _treninkId,
                     _clenKlubuId,
                     _Body
                 );
            await _treninkyClenaService.AddTreninkClenaAsync(newEntity);
            await CloseWindowAsync();
        }

        public void SetId(int clenKlubuId, int treninkId)
        {
            _clenKlubuId = clenKlubuId;
            _treninkId = treninkId;
        }

        private async Task CloseWindowAsync()
        {
            _navigationService.CloseCurrentWindow();
            // await _navigationService.ShowClenoveKlubuWindow();
        }

        #endregion
    }
}
