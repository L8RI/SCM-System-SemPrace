using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddClenaKlubuDoTymuViewModel
    {
        private IClenoveKlubuService _clenoveKlubuService;
        private ITymyService _tymyService;
        private INavigationService _navigationService;

        public ObservableCollection<ClenKlubuDTO> ClenoveKlubu { get; set; }

        public ClenKlubuDTO VybranyClen { get; set; }

        private int tymId;

        public RelayCommand CloseWindowCommand { get; }
        public IAsyncRelayCommand AddClenaKlubuDoTymuCommand { get; }

        public AddClenaKlubuDoTymuViewModel(IClenoveKlubuService clenoveKlubuService, ITymyService tymyService, INavigationService navigationService)
        {
            _clenoveKlubuService = clenoveKlubuService;
            _tymyService = tymyService;
            _navigationService = navigationService;

            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
            AddClenaKlubuDoTymuCommand = new AsyncRelayCommand(Update);

            ClenoveKlubu = new ObservableCollection<ClenKlubuDTO>();
        }

        public async Task Update()
        {
            if (VybranyClen != null)
            {
                VybranyClen.TymId = tymId;
                await _clenoveKlubuService.UpdateClena(VybranyClen);
            }
            CloseWindow();
        }

        public async Task LoadClenoveKlubu()
        {
            var data = await _clenoveKlubuService.GetAllClenove();

            ClenoveKlubu.Clear();
            int count = 0;
            foreach (var item in data) 
            {
                if (!item.TymId.HasValue)
                {
                    ClenoveKlubu.Add(item);
                }
            }
        }

        public void SetId(int id)
        {
            tymId = id;
        }

        public void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

    }
}
