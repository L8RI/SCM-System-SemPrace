using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class SportovniDisciplinyViewModel : INotifyPropertyChanged
    {
        #region Properties
        public ObservableCollection<SportovniDisciplinaDTO> Discipliny { get; set; }
        private ISportovniDisciplinaService _disciplinaService;
        private INavigationService _navigationService;

        public IAsyncRelayCommand DeleteDisciplinaCommand { get; set; }
        public IAsyncRelayCommand ShowAddDisciplinaWindowCommand { get; set; }
        public IAsyncRelayCommand ShowEditDisciplinaWindowCommand { get; set; }
        public RelayCommand CloseWindowCommand { get; }

        public SportovniDisciplinaDTO VybranaDisciplina { get; set; }
        #endregion

        public SportovniDisciplinyViewModel(ISportovniDisciplinaService disciplinaService,
                                            INavigationService navigationService)
        {
            _disciplinaService = disciplinaService;
            _navigationService = navigationService;

            Discipliny = new ObservableCollection<SportovniDisciplinaDTO>();

            DeleteDisciplinaCommand = new AsyncRelayCommand(DeleteDisciplina);
            ShowAddDisciplinaWindowCommand = new AsyncRelayCommand(async () =>
            {
                await _navigationService.ShowAddDisciplinaWindow(async () => {
                    await LoadDisciplinyAsync();
                });
            });

            ShowEditDisciplinaWindowCommand = new AsyncRelayCommand(async () =>
            {
                if (VybranaDisciplina != null)
                {
                    await _navigationService.ShowEditDisciplinaWindow(VybranaDisciplina, async () =>
                    {
                        await LoadDisciplinyAsync();
                    });
                }
            });

            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public async Task LoadDisciplinyAsync()
        {
            var data = await _disciplinaService.GetAllDiscipliny();
            Discipliny.Clear();
            foreach (var d in data)
                Discipliny.Add(d);
        }

        private async Task DeleteDisciplina()
        {
            if (VybranaDisciplina != null)
            {
                int id = VybranaDisciplina.Id;
                Discipliny.Remove(VybranaDisciplina);
                await _disciplinaService.DeleteDisciplina(id);
            }
        }

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
