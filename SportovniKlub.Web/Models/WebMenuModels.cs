using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;

namespace SportovniKlub.Web.Models
{
    public class SidebarMenuItem
    {
        public string Name { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Controller { get; set; } = "Club";
        public string Icon { get; set; } = string.Empty;
        public string Background { get; set; } = "#3F51B5";
        public Role[] AllowedRoles { get; set; } = Array.Empty<Role>();
    }

    public class LoginViewModel
    {
        public string Login { get; set; } = string.Empty;
        public string Heslo { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
    }

    public class RegisterViewModel
    {
        public string Login { get; set; } = string.Empty;
        public string Heslo { get; set; } = string.Empty;
        public string PotvrzeniHesla { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }
    }

    public class RowContextAction
    {
        public string Label { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class SectionTableRow
    {
        public int Id { get; set; }
        public List<string> Cells { get; set; } = new();
        public List<RowContextAction> ContextActions { get; set; } = new();
    }

    public class SectionTableViewModel
    {
        public string SectionKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public bool CanModify { get; set; }
        public string? ErrorMessage { get; set; }
        public List<string> Columns { get; set; } = new();
        public List<SectionTableRow> Rows { get; set; } = new();
    }

    public class SelectOptionItem
    {
        public string Value { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }

    public class FormFieldDefinition
    {
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string InputType { get; set; } = "text"; // text, number, date, datetime-local, checkbox, select, password
        public string? Value { get; set; }
        public bool IsChecked { get; set; }
        public bool Required { get; set; } = true;
        public string? Step { get; set; }
        public List<SelectOptionItem> Options { get; set; } = new();
    }

    public class CrudFormViewModel
    {
        public string SectionKey { get; set; } = string.Empty;
        public string PostAction { get; set; } = "Save";
        public string Title { get; set; } = string.Empty;
        public int? Id { get; set; }
        public string? ErrorMessage { get; set; }
        public List<FormFieldDefinition> Fields { get; set; } = new();
    }

    public class BinarniObsahPageViewModel
    {
        public string Title { get; set; } = "Soubory";
        public string? ErrorMessage { get; set; }
        public List<BinarniObsah> Files { get; set; } = new();
    }

    public class ZebrekPageViewModel
    {
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }
        public List<ZebrekClenuDTO> Zebrek { get; set; } = new();
        public int? SelectedClenId { get; set; }
        public string? SelectedClenName { get; set; }
        public string? SouhrnAktivity { get; set; }
        public List<DoporucenyTreninkDTO> DoporuceneTreninky { get; set; } = new();
        public List<TymDTO> Tymy { get; set; } = new();
        public List<ClenKlubuDTO> Clenove { get; set; } = new();
        public List<TreninkDTO> Treninky { get; set; } = new();
        public List<SoutezDTO> Souteze { get; set; } = new();
    }
}
