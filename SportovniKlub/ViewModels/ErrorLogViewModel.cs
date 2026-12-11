using SportovniKlub.Interfaces.Services;
using System.Collections.ObjectModel;

namespace SportovniKlub.ViewModels
{
    public class ErrorLogViewModel
    {
        public ObservableCollection<ErrorLogEntry> Logs { get; } = new();

        public ErrorLogViewModel(IAppErrorLogger errorLogger)
        {
            foreach (var entry in errorLogger.GetLogs())
            {
                Logs.Add(entry);
            }
        }
    }
}
