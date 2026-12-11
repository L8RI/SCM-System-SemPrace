using SportovniKlub.Models;

namespace SportovniKlub.Security
{
    public static class PersonalDataMasker
    {
        public static bool ShouldHide(Uzivatel? user, bool adminPreviewHide = false)
        {
            if (user == null) return true;
            if (user.Role == Role.ADMIN) return adminPreviewHide;
            return true;
        }

        public static string MaskEmail(string? email, bool hide)
        {
            if (!hide) return email ?? string.Empty;
            if (string.IsNullOrWhiteSpace(email)) return "***";
            var atIndex = email.IndexOf('@');
            if (atIndex <= 1) return "***@***";
            return $"{email[0]}***@{email[(atIndex + 1)..]}";
        }

        public static string MaskDate(DateTime date, bool hide)
        {
            return hide ? "**.**.****" : date.ToString("dd.MM.yyyy");
        }

        public static string MaskAmount(decimal amount, bool hide)
        {
            return hide ? "***" : amount.ToString("N0");
        }
    }
}
