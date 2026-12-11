using SportovniKlub.Interfaces.Services;

namespace SportovniKlub.Web.Services
{
    public class WebMessageService : IMessageService
    {
        private readonly ILogger<WebMessageService> _logger;

        public WebMessageService(ILogger<WebMessageService> logger)
        {
            _logger = logger;
        }

        public void ShowMessage(string message)
        {
            _logger.LogInformation("[MessageService] {Message}", message);
        }

        public bool ShowConfirmation(string message, string title)
        {
            _logger.LogInformation("[MessageService] Confirmation '{Title}': {Message}", title, message);
            return false;
        }
    }
}
