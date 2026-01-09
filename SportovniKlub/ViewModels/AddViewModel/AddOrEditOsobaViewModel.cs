using SportovniKlub.Interfaces.Services;
using CommunityToolkit.Mvvm.Input;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditOsobaViewModel : INotifyPropertyChanged
    {
        #region Properties
        private IOsobyService _osobyService { get; }
        private INavigationService _navigationService { get; }
        private IMessageService _messageService { get; }
        private ISportovniDisciplinaService _sportovniDisciplinaService { get; }

        public IAsyncRelayCommand SaveOsobaCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public string Jmeno { get; set; }
        public string Prijmeni { get; set; }
        public DateTime DatumNarozeni { get; set; } = DateTime.Today;
        public string Mail { get; set; }
        public char TypOsoby { get; set; }
        public ObservableCollection<char> TypyOsob { get; } = new ObservableCollection<char> { 'T', 'C' };
        public ObservableCollection<SportovniDisciplinaDTO> SportovniDiscipliny { get; }
        public SportovniDisciplinaDTO VybranaDisciplina { get; set; }

        private OsobaDTO? _editingOsoba;
        #endregion

        public AddOrEditOsobaViewModel(IOsobyService osobyService,
                                       INavigationService navigationService,
                                       IMessageService messageService,
                                       ISportovniDisciplinaService sportovniDisciplinaService)
        {
            _osobyService = osobyService;
            _navigationService = navigationService;
            _messageService = messageService;
            _sportovniDisciplinaService = sportovniDisciplinaService;

            SportovniDiscipliny = new ObservableCollection<SportovniDisciplinaDTO>();

            SaveOsobaCommand = new AsyncRelayCommand(SaveOsoba);
            CloseWindowCommand = new RelayCommand(_ => _navigationService.CloseCurrentWindow());
        }

        public void SetOsoba(OsobaDTO osoba)
        {
            _editingOsoba = osoba;
            Jmeno = osoba.Jmeno;
            Prijmeni = osoba.Prijmeni;
            DatumNarozeni = osoba.DatumNarozeni;
            Mail = osoba.Mail;
            TypOsoby = osoba.TypOsoby;
            VybranaDisciplina = SportovniDiscipliny.FirstOrDefault(d => d.Id == osoba.SportovniDisciplinaId);
        }

        public async Task LoadDisciplinyAsync()
        {
            var data = await _sportovniDisciplinaService.GetAllDiscipliny();
            SportovniDiscipliny.Clear();
            foreach (var item in data)
            {
                SportovniDiscipliny.Add(item);
            }
        }

        private async Task SaveOsoba()
        {
            try
            {
                var dto = new OsobaDTO
                {
                    OsobaId = _editingOsoba?.OsobaId ?? 0,
                    Jmeno = Jmeno,
                    Prijmeni = Prijmeni,
                    DatumNarozeni = DatumNarozeni,
                    Mail = Mail,
                    TypOsoby = TypOsoby,
                    SportovniDisciplinaId = VybranaDisciplina?.Id ?? 0,
                    SportovniDisciplinaNazev = VybranaDisciplina?.Nazev
                };

                if (!Mail.Contains("@"))
                {
                    _messageService.ShowMessage("Špatný e-mail");
                    return;
                }

                if (_editingOsoba == null)
                    await _osobyService.Add(dto);
                else
                    await _osobyService.Update(dto);

                _navigationService.CloseCurrentWindow();
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
