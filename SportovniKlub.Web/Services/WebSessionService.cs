using System.Text.Json;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;

namespace SportovniKlub.Web.Services
{
    public class WebSessionService : ISessionService
    {
        private const string SessionKey = "CurrentUser";
        private const string OriginalAdminKey = "OriginalAdminUser";
        private const string HidePersonalDataKey = "HidePersonalData";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WebSessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Uzivatel? CurrentUser
        {
            get => GetUser(SessionKey);
            set => SetUser(SessionKey, value);
        }

        public Uzivatel? OriginalAdminUser
        {
            get => GetUser(OriginalAdminKey);
            set => SetUser(OriginalAdminKey, value);
        }

        public bool HidePersonalData
        {
            get => _httpContextAccessor.HttpContext?.Session.GetString(HidePersonalDataKey) == "1";
            set => _httpContextAccessor.HttpContext?.Session.SetString(HidePersonalDataKey, value ? "1" : "0");
        }

        private Uzivatel? GetUser(string key)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return null;

            var json = session.GetString(key);
            if (string.IsNullOrEmpty(json)) return null;

            var dto = JsonSerializer.Deserialize<SessionUser>(json);
            if (dto == null) return null;

            return new Uzivatel(dto.Id, dto.PrihlasovaciJmeno, string.Empty, string.Empty, dto.Role, dto.OsobaId);
        }

        private void SetUser(string key, Uzivatel? value)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            if (value == null)
            {
                session.Remove(key);
                return;
            }

            var dto = new SessionUser
            {
                Id = value.Id,
                PrihlasovaciJmeno = value.PrihlasovaciJmeno,
                Role = value.Role,
                OsobaId = value.OsobaId
            };

            session.SetString(key, JsonSerializer.Serialize(dto));
        }

        private sealed class SessionUser
        {
            public int Id { get; set; }
            public string PrihlasovaciJmeno { get; set; } = string.Empty;
            public Role Role { get; set; }
            public int? OsobaId { get; set; }
        }
    }
}
