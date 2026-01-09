using CommunityToolkit.Mvvm.Input;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels.AddViewModel
{
    public class AddOrEditUzivateleViewModel : INotifyPropertyChanged
    {
        private readonly IUzivateleService _service;
        private readonly INavigationService _navigation;
        private readonly IOsobyService _osobyService;
        private readonly IMessageService _messageService;

        private Uzivatel _editing;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Login { get; set; }
        public string Role { get; set; }
        public int? OsobaId { get; set; }
        public string Heslo { get; set; }
        public ObservableCollection<OsobaDTO> Osoby { get; set; }
        private OsobaDTO _vybranaOsoba;
        public OsobaDTO VybranaOsoba
        {
            get => _vybranaOsoba;
            set
            {
                _vybranaOsoba = value;
                OnPropertyChanged(nameof(VybranaOsoba));
                UpdateRoleList();
            }
        }


        public ObservableCollection<string>? RoleList { get; } =
            new() { "ADMIN", "TRENER", "CLEN_KLUBU", "NEOVERENY" };

        public IAsyncRelayCommand SaveCommand { get; }
        public RelayCommand CloseWindowCommand { get; }

        public AddOrEditUzivateleViewModel(IUzivateleService service,
                                           INavigationService navigation, IOsobyService osobyService, IMessageService messageService)
        {
            _service = service;
            _navigation = navigation;
            _osobyService = osobyService;
            _messageService = messageService;

            Osoby = new ObservableCollection<OsobaDTO>();

            SaveCommand = new AsyncRelayCommand(Save);
            CloseWindowCommand = new RelayCommand(_ => _navigation.CloseCurrentWindow());
        }

        public void SetUzivatel(Uzivatel u)
        {
            _editing = u;
            Login = u.PrihlasovaciJmeno;
            Role = u.Role.ToString();

            VybranaOsoba = Osoby.FirstOrDefault(o => o.OsobaId == u.OsobaId);
        }

        public async Task LoadOsoby()
        {
            var data = await _osobyService.GetAllOsoby();
            Osoby.Clear();
            Osoby.Insert(0, new OsobaDTO
            {
                OsobaId = -1,
                Prijmeni = "žádný"
            });
            foreach (var item in data)
                Osoby.Add(item);
        }

        private async Task Save()
        {
            if (Role == null)
            {
                _messageService.ShowMessage("Role je null");
                return;
            }

            if (_editing == null)
            {
                await _service.CreateUzivatele(Login, Heslo, Role, VybranaOsoba.OsobaId);
            }
            else
            {
                _editing.PrihlasovaciJmeno = Login;
                _editing.Role = Enum.Parse<Role>(Role);
                _editing.OsobaId = (VybranaOsoba == null || VybranaOsoba.OsobaId == -1)
                   ? null
                   : VybranaOsoba.OsobaId;
                await _service.UpdateUzivatele(_editing);
            }

            _navigation.CloseCurrentWindow();
        }

        private void UpdateRoleList()
        {
            RoleList.Clear();

            if (VybranaOsoba == null || VybranaOsoba.OsobaId == -1)
            {
                RoleList.Add("ADMIN");
                RoleList.Add("NEOVERENY");
                return;
            }

            switch (VybranaOsoba.TypOsoby)
            {
                case 'T':
                    RoleList.Add("TRENER");
                    break;

                case 'C':
                    RoleList.Add("CLEN_KLUBU");
                    break;

                default:
                    RoleList.Add("NEOVERENY");
                    break;
            }

            Role = RoleList.FirstOrDefault();
            OnPropertyChanged(nameof(Role));
        }

        protected void OnPropertyChanged(string name)
    => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
