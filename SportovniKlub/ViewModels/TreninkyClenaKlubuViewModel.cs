using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class TreninkyClenaKlubuViewModel : INotifyPropertyChanged
    {
        #region Properties

        public ObservableCollection<TreninkClenaKlubuDTO> TreninkyClena { get; }
        public TreninkClenaKlubuDTO VybranyTrenink { get; set; }
        public int TreninkId { get; set; }
        private int _clenKlubuId {  get; set; }
        private int _treninkId { get; set; }

        #endregion

        #region Services

        private readonly ITreninkyClenaService _treninkyClenaService;
        private readonly INavigationService _navigationService;
        private readonly ISessionService _sessionService;
        private readonly IMessageService _messageService;

        #endregion

        #region Commands

        public IAsyncRelayCommand ShowAddTreninkClenaKlubuWindowCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        #endregion

        public TreninkyClenaKlubuViewModel(
            ITreninkyClenaService treninkyClenaService,
            INavigationService navigationService)
        {
            _treninkyClenaService = treninkyClenaService;
            _navigationService = navigationService;

            TreninkyClena = new ObservableCollection<TreninkClenaKlubuDTO>();

            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public async Task LoadAsync(ClenKlubuDTO clenKlubu)
        {
            var data = await _treninkyClenaService.GetRozvrhClenaAsync(clenKlubu.Id);

            TreninkyClena.Clear();
            foreach (var t in data)
                TreninkyClena.Add(t);
        }

        public void Set(int clenKlubuId, int treninkId)
        {
            _clenKlubuId = clenKlubuId;
            _treninkId = treninkId;
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
