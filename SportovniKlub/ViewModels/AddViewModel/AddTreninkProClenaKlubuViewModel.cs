using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddTreninkProClenaKlubuViewModel
    {
        private IClenoveKlubuService _clenoveKlubuService;
        private ITymyService _tymyService;
        private ITreninkyClenaService _treninkyClenaService;
        private INavigationService _navigationService;

        public ObservableCollection<ClenKlubuDTO> ClenoveKlubu { get; set; }

        public ClenKlubuDTO VybranyClen { get; set; }
        public int Body { get; set; } = 0;

        public RelayCommand CloseWindowCommand { get; }
        public IAsyncRelayCommand NaplanovatTreninkCommand { get; }

        private int _treninkId;
        
        public AddTreninkProClenaKlubuViewModel(IClenoveKlubuService clenoveKlubuService, ITymyService tymyService, 
            INavigationService navigationService, ITreninkyClenaService treninkyClenaService)
        {
            _clenoveKlubuService = clenoveKlubuService;
            _tymyService = tymyService;
            _navigationService = navigationService;
            _treninkyClenaService = treninkyClenaService;

            CloseWindowCommand = new RelayCommand(_ => CloseWindow());
            NaplanovatTreninkCommand = new AsyncRelayCommand(AddClenaKlubu);

            ClenoveKlubu = new ObservableCollection<ClenKlubuDTO>();
        }

        public async Task AddClenaKlubu()
        {
            if (VybranyClen != null)
            {
                var newTrenink = new TreninkClenaKlubu(_treninkId, VybranyClen.Id, Body);
                await _treninkyClenaService.AddTreninkClenaAsync(newTrenink);
            }
            CloseWindow();
        }

        public async Task LoadClenoveKlubu()
        {
            var data = await _clenoveKlubuService.GetAllClenove();

            ClenoveKlubu.Clear();
            foreach (var item in data)
            {
                ClenoveKlubu.Add(item);
            }
        }

        public void SetId(int id)
        {
            _treninkId = id;
        }

        public void CloseWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

    }
}
