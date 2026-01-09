using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.Windows;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditSportovniDisciplinaViewModel : INotifyPropertyChanged
    {
        #region Properties
        private ISportovniDisciplinaService _disciplinaService;
        private INavigationService _navigationService;
        private IMessageService _messageService;

        public IAsyncRelayCommand AddDisciplinaCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public string Nazev { get; set; }
        private SportovniDisciplinaDTO _editingDisciplina;
        #endregion

        public AddOrEditSportovniDisciplinaViewModel(ISportovniDisciplinaService disciplinaService,
                                                     INavigationService navigationService,
                                                     IMessageService messageService)
        {
            _disciplinaService = disciplinaService;
            _navigationService = navigationService;
            _messageService = messageService;

            AddDisciplinaCommand = new AsyncRelayCommand(SaveDisciplina);
            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
        }

        public void SetDisciplina(SportovniDisciplinaDTO disciplina)
        {
            _editingDisciplina = disciplina;
            Nazev = disciplina.Nazev;
        }

        private async Task SaveDisciplina()
        {
            try
            {
                var dto = new SportovniDisciplinaDTO
                {
                    Id = _editingDisciplina?.Id ?? 0,
                    Nazev = Nazev
                };

                if (_editingDisciplina == null)
                {
                    await _disciplinaService.AddDisciplina(dto);
                }
                else
                {
                    await _disciplinaService.UpdateDisciplina(dto);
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

        private void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
