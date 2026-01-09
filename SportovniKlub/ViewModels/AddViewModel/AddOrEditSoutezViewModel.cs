using CommunityToolkit.Mvvm.Input;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditSoutezViewModel
    {
        #region Properties

        public string Nazev { get; set; }

        public ObservableCollection<SportovniDisciplinaDTO> SportovniDiscipliny { get; }
        public SportovniDisciplinaDTO VybranaDisciplina { get; set; }
        public ObservableCollection<Cena> Ceny { get; }
        public Cena VybranaCena { get; set; }

        public IAsyncRelayCommand SaveSoutezCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        private readonly ISoutezeService _soutezeService;
        private readonly ISportovniDisciplinaService _disciplinyService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        private readonly ICenyService _cenyService;

        #endregion

        private SoutezDTO _editingSoutez;

        public AddOrEditSoutezViewModel(
            ISoutezeService soutezeService,
            ISportovniDisciplinaService disciplinyService,
            ICenyService cenyService,
            IMessageService messageService,
            INavigationService navigationService)
        {
            _soutezeService = soutezeService;
            _disciplinyService = disciplinyService;
            _messageService = messageService;
            _navigationService = navigationService;
            _cenyService = cenyService;

            SportovniDiscipliny = new ObservableCollection<SportovniDisciplinaDTO>();
            Ceny = new ObservableCollection<Cena>();

            SaveSoutezCommand = new AsyncRelayCommand(SaveSoutez);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        #region Navigation

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        #endregion

        #region Load data

        public async Task LoadDisciplinyAsync()
        {
            var data = await _disciplinyService.GetAllDiscipliny();
            foreach (var item in data)
            {
                SportovniDiscipliny.Add(item);
            }
        }

        public async Task LoadCenyAsync()
        {
            var data = await _cenyService.GetAllCeny();
            foreach (var item in data)
            {
                Ceny.Add(item);
            }
        }

        #endregion

        private async Task SaveSoutez()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Nazev))
                    throw new Exception("Název soutěže nesmí být prázdný.");

                if (VybranaDisciplina == null)
                    throw new Exception("Musí být vybrána sportovní disciplína.");

                var dto = new SoutezDTO
                {
                    Id = _editingSoutez?.Id ?? 0,
                    Nazev = Nazev,
                    CenaId = VybranaCena.Id,
                    SportovniDisciplinaId = VybranaDisciplina.Id
                };

                if (_editingSoutez == null)
                {
                    await _soutezeService.AddSoutez(dto);
                }
                else
                {
                    await _soutezeService.UpdateSouteze(dto);
                }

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

        public void SetSoutez(SoutezDTO soutez)
        {
            _editingSoutez = soutez;

            Nazev = soutez.Nazev;
            VybranaCena = Ceny.FirstOrDefault(c => c.Id == soutez.CenaId);
            VybranaDisciplina = SportovniDiscipliny
                .FirstOrDefault(d => d.Id == soutez.SportovniDisciplinaId);
        }
    }
}
