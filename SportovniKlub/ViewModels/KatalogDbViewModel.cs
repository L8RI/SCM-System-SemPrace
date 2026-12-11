using SportovniKlub.Interfaces.Services;
using SportovniKlub.ModelsDTO;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SportovniKlub.ViewModels
{
    public class KatalogDbViewModel
    {
        private readonly IAnalytikaService _analytikaService;
        public ObservableCollection<UserObjectDTO> Objects { get; } = new();

        public KatalogDbViewModel(IAnalytikaService analytikaService)
        {
            _analytikaService = analytikaService;
        }

        public async Task LoadAsync()
        {
            Objects.Clear();
            foreach (var obj in await _analytikaService.GetUserObjectsAsync())
            {
                Objects.Add(obj);
            }
        }
    }
}
