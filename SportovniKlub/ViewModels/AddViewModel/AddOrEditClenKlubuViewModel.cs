using CommunityToolkit.Mvvm.Input;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditClenKlubuViewModel : INotifyPropertyChanged
    {
        #region Services
        private readonly IClenoveKlubuService _clenoveService;
        private readonly IOsobyService _osobyService;
        private readonly ITymyService _tymyService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        #endregion

        #region Commands
        public IAsyncRelayCommand SaveClenCommand { get; }
        public RelayCommand CloseWindowCommand { get; }
        #endregion

        #region Properties
        public DateTime DatumRegistrace { get; set; } = DateTime.Now;
        public int Body { get; set; }

        public ObservableCollection<OsobaDTO> Osoby { get; }
        public OsobaDTO VybranaOsoba { get; set; }

        public ObservableCollection<TymDTO> Tymy { get; }
        public TymDTO? VybranyTym { get; set; }
        #endregion

        private ClenKlubuDTO? _editingClen;

        public AddOrEditClenKlubuViewModel(
            IClenoveKlubuService clenoveService,
            IOsobyService osobyService,
            ITymyService tymyService,
            INavigationService navigationService,
            IMessageService messageService)
        {
            _clenoveService = clenoveService;
            _osobyService = osobyService;
            _tymyService = tymyService;
            _navigationService = navigationService;
            _messageService = messageService;

            Osoby = new ObservableCollection<OsobaDTO>();
            Tymy = new ObservableCollection<TymDTO>();

            SaveClenCommand = new AsyncRelayCommand(SaveClen);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        #region Load data
        public async Task LoadOsobyAsync()
        {
            var data = await _osobyService.GetAllOsoby();
            Osoby.Clear();
            foreach (var o in data)
            {
                if (o.TypOsoby == 'C')
                {
                    Osoby.Add(o);
                }
            }
        }

        public async Task LoadTymyAsync()
        {
            var data = await _tymyService.GetTymy(null);
            Tymy.Clear();
            Tymy.Insert(0, new TymDTO
            {
                TymID = -1,
                NazevTymu = "žádný"
            });

            foreach (var t in data)
                Tymy.Add(t);
        }
        #endregion

        public async Task SaveClen()
        {
            try
            {
                var dto = new ClenKlubuDTO
                {
                    Osoba = VybranaOsoba,
                    DatumRegistrace = DatumRegistrace,
                    Body = Body,
                    TymId = VybranyTym?.TymID
                };

                if (_editingClen == null)
                    await _clenoveService.AddClena(dto);
                else
                    await _clenoveService.UpdateClena(dto);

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

        public void SetClen(ClenKlubuDTO clen)
        {
            _editingClen = clen;

            DatumRegistrace = clen.DatumRegistrace;
            Body = clen.Body;

            VybranaOsoba = Osoby.FirstOrDefault(o => o.OsobaId == clen.Osoba.OsobaId);
            VybranyTym = Tymy.FirstOrDefault(t => t.TymID == clen.TymId);
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
