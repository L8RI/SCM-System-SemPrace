using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class ClenoveKlubuViewModel : INotifyPropertyChanged
    {
        #region Properties
        public ObservableCollection<ClenKlubuDTO> Clenove { get; set; }
        public ClenKlubuDTO VybranyClen { get; set; }
        public ObservableCollection<TymDTO> Tymy { get; set; }

        private readonly IClenoveKlubuService _clenoveService;
        private readonly ITymyService _tymyService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly ISessionService _sessionsService;

        public IAsyncRelayCommand DeleteClenCommand { get; }
        public IAsyncRelayCommand ShowAddClenWindowCommand { get; }
        public IAsyncRelayCommand ShowEditClenWindowCommand { get; }
        public IAsyncRelayCommand ShowTreninkyClenaKlubuWindowCommand { get; }
        public RelayCommand CloseWindowCommand { get; }
        private int _id;
        #endregion

        public ClenoveKlubuViewModel(
            IClenoveKlubuService clenoveService,
            INavigationService navigationService,
            ITymyService tymyService,
            IMessageService messageService,
            ISessionService sessionService)
        {
            _clenoveService = clenoveService;
            _navigationService = navigationService;
            _messageService = messageService;
            _tymyService = tymyService;
            _sessionsService = sessionService;

            Clenove = new ObservableCollection<ClenKlubuDTO>();
            Tymy = new ObservableCollection<TymDTO>();

            DeleteClenCommand = new AsyncRelayCommand(DeleteClen);

            ShowAddClenWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (sessionService.CurrentUser.Role == Role.ADMIN)
                {
                    await _navigationService.ShowAddClenKlubuWindow(async () =>
                    {
                        await LoadClenoveAsync();
                    });
                } else
                {
                    _messageService.ShowMessage("Nemáte přístup");
                }
            });

            ShowEditClenWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (sessionService.CurrentUser.Role == Role.ADMIN)
                {
                    if (VybranyClen != null)
                    {
                    await _navigationService.ShowEditClenKlubuWindow(
                        VybranyClen,
                        async () => await LoadClenoveAsync());
                    }
                }
                else
                {
                    _messageService.ShowMessage("Nemáte přístup");
                }
            });

            ShowTreninkyClenaKlubuWindowCommand = new AsyncRelayCommand(async () =>
            { 
                if (_sessionsService.CurrentUser.Role == Role.CLEN_KLUBU && _sessionsService.CurrentUser.OsobaId != VybranyClen.Id) 
                {
                    _messageService.ShowMessage("Nemáte přístup");
                    return; 
                }
  
                if (VybranyClen != null)
                {
                    await _navigationService.ShowTreninkyClenaKlubuWindow(VybranyClen);
                }
            });

            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public async Task LoadClenoveAsync()
        {
            var hide = SportovniKlub.Security.PersonalDataMasker.ShouldHide(_sessionsService.CurrentUser, _sessionsService.HidePersonalData);
            var data = await _clenoveService.GetAllClenove();
            Clenove.Clear();
            foreach (var c in data)
            {
                if (c.Osoba != null)
                    c.Osoba.Mail = SportovniKlub.Security.PersonalDataMasker.MaskEmail(c.Osoba.Mail, hide);
                Clenove.Add(c);
            }
        }

        public async Task LoadClenoveProTrenink()
        {
            var data = await _clenoveService.GetClenoveProTrenink(_id);
            Clenove.Clear();
            foreach (var c in data)
                Clenove.Add(c);
        }

        public async Task LoadClenoveZTymu()
        {
            var data = await _clenoveService.GetClenoveZTymu(_id);
            Clenove.Clear();
            foreach (var c in data)
                Clenove.Add(c);
        }

        public void SetId(int id)
        {
            _id = id;
        }

        public async Task LoadTymyAsync()
        {
            var data = await _tymyService.GetTymy(null);
            Tymy.Clear();
            foreach (var item in data)
            {
                Tymy.Add(item);
            }
        }

        public async Task DeleteClen()
        {
            if (_sessionsService.CurrentUser.Role == Role.ADMIN) { 
                if (VybranyClen != null)
                {
                    await _clenoveService.DeleteClena(VybranyClen.Id);
                    Clenove.Remove(VybranyClen);
                }
            }
            else
            {
                _messageService.ShowMessage("Nemáte přístup");
            }
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
