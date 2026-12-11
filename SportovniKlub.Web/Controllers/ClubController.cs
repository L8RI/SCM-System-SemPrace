using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Security;
using SportovniKlub.Web.Infrastructure;
using SportovniKlub.Web.Models;

namespace SportovniKlub.Web.Controllers
{
    public class ClubController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ILogger<ClubController> _logger;
        private readonly IZapasyService _zapasyService;
        private readonly ITymyService _tymyService;
        private readonly ISponzoriService _sponzoriService;
        private readonly ITreninkyService _treninkyService;
        private readonly ISoutezeService _soutezeService;
        private readonly IOsobyService _osobyService;
        private readonly ITypyTreninkuService _typyTreninkuService;
        private readonly ICenyService _cenyService;
        private readonly ISportovniDisciplinaService _disciplinyService;
        private readonly ITreneriService _treneriService;
        private readonly IClenoveKlubuService _clenoveKlubuService;
        private readonly IUzivateleService _uzivateleService;
        private readonly IBinarniObsahService _binarniObsahService;
        private readonly IHistorieZmenService _historieZmenService;
        private readonly IAnalytikaService _analytikaService;
        private readonly IVysledkyZapasuService _vysledkyZapasuService;
        private readonly IVysledkySouteziService _vysledkySouteziService;
        private readonly ITreninkyClenaService _treninkyClenaService;
        private readonly IAppErrorLogger _errorLogger;

        public ClubController(
            ISessionService sessionService,
            ILogger<ClubController> logger,
            IZapasyService zapasyService,
            ITymyService tymyService,
            ISponzoriService sponzoriService,
            ITreninkyService treninkyService,
            ISoutezeService soutezeService,
            IOsobyService osobyService,
            ITypyTreninkuService typyTreninkuService,
            ICenyService cenyService,
            ISportovniDisciplinaService disciplinyService,
            ITreneriService treneriService,
            IClenoveKlubuService clenoveKlubuService,
            IUzivateleService uzivateleService,
            IBinarniObsahService binarniObsahService,
            IHistorieZmenService historieZmenService,
            IAnalytikaService analytikaService,
            IVysledkyZapasuService vysledkyZapasuService,
            IVysledkySouteziService vysledkySouteziService,
            ITreninkyClenaService treninkyClenaService,
            IAppErrorLogger errorLogger)
        {
            _sessionService = sessionService;
            _logger = logger;
            _zapasyService = zapasyService;
            _tymyService = tymyService;
            _sponzoriService = sponzoriService;
            _treninkyService = treninkyService;
            _soutezeService = soutezeService;
            _osobyService = osobyService;
            _typyTreninkuService = typyTreninkuService;
            _cenyService = cenyService;
            _disciplinyService = disciplinyService;
            _treneriService = treneriService;
            _clenoveKlubuService = clenoveKlubuService;
            _uzivateleService = uzivateleService;
            _binarniObsahService = binarniObsahService;
            _historieZmenService = historieZmenService;
            _analytikaService = analytikaService;
            _vysledkyZapasuService = vysledkyZapasuService;
            _vysledkySouteziService = vysledkySouteziService;
            _treninkyClenaService = treninkyClenaService;
            _errorLogger = errorLogger;
        }

        private IActionResult? EnsureAuthenticated(params Role[] allowedRoles)
        {
            var user = _sessionService.CurrentUser;
            if (user == null)
                return RedirectToAction("Login", "Account");

            if (allowedRoles.Length > 0 && !allowedRoles.Contains(user.Role))
                return RedirectToAction("Index", "Home");

            return null;
        }

        private bool CanModifySection(string section)
        {
            if (section == nameof(KatalogDb) || section == nameof(ErrorLog)) return false;
            var role = _sessionService.CurrentUser?.Role;
            if (role == Role.ADMIN) return true;
            if (role == Role.TRENER && (section == "Zapasy" || section == "Treninky")) return true;
            return false;
        }

        private async Task<IActionResult> RenderTableAsync(
            string sectionKey,
            string title,
            List<string> columns,
            Func<Task<List<SectionTableRow>>> loadRows,
            params Role[] allowedRoles)
        {
            var authResult = EnsureAuthenticated(allowedRoles);
            if (authResult != null) return authResult;

            var model = new SectionTableViewModel
            {
                SectionKey = sectionKey,
                Title = title,
                CanModify = CanModifySection(sectionKey),
                Columns = columns
            };

            try
            {
                model.Rows = await loadRows();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při načítání sekce {Title}.", title);
                _errorLogger.LogError(_sessionService.CurrentUser?.PrihlasovaciJmeno, $"Načtení sekce {title}", ex);
                model.ErrorMessage = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }

            return View("SectionTable", model);
        }

        #region Table Views

        public Task<IActionResult> Zapasy() => RenderTableAsync(
            nameof(Zapasy),
            "Zápasy",
            new() { "Datum", "Soupeř", "Tým", "Soutěž" },
            async () => (await _zapasyService.GetAllZapasy())
                .Select(z => new SectionTableRow
                {
                    Id = z.ZapasId,
                    Cells = new()
                    {
                        z.Datum.ToString("dd.MM.yyyy HH:mm"),
                        z.Souper ?? "",
                        z.TymNazev ?? "",
                        z.SoutezNazev ?? ""
                    },
                    ContextActions = new()
                    {
                        new() { Label = "Zobrazit výsledek zápasu", Url = Url.Action(nameof(VysledekZapasu), new { id = z.ZapasId })! }
                    }
                }).ToList(),
            Role.ADMIN, Role.NEOVERENY);

        public Task<IActionResult> Tymy()
        {
            var user = _sessionService.CurrentUser;
            var title = user != null && (user.Role == Role.ADMIN || user.Role == Role.NEOVERENY)
                ? "Týmy"
                : "Můj tým";

            return RenderTableAsync(
                nameof(Tymy),
                title,
                new() { "Název týmu", "Hráčů", "Disciplína", "Trenér", "Sponzor", "Trofeje", "Plat" },
                async () =>
                {
                    var filterId = user!.Role == Role.ADMIN || user.Role == Role.NEOVERENY
                        ? (int?)null
                        : user.OsobaId;

                    return (await _tymyService.GetTymy(filterId))
                        .Select(t =>
                        {
                            var actions = new List<RowContextAction>
                            {
                                new() { Label = "Zobrazit členy týmu", Url = Url.Action(nameof(ClenoveTymu), new { id = t.TymID })! },
                                new() { Label = "Zobrazit zápasy týmu", Url = Url.Action(nameof(ZapasyTymu), new { id = t.TymID })! },
                                new() { Label = "Úspěšnost týmu (%)", Url = Url.Action(nameof(UspesnostTymu), new { id = t.TymID })! }
                            };
                            if (user.Role == Role.ADMIN)
                            {
                                actions.Add(new() { Label = "Přidat člena týmu", Url = Url.Action(nameof(AddClenDoTymuForm), new { tymId = t.TymID })! });
                            }
                            return new SectionTableRow
                            {
                                Id = t.TymID,
                                Cells = new()
                                {
                                    t.NazevTymu ?? "",
                                    t.PocetHracu.ToString(),
                                    t.SportovniDisciplinaNazev ?? "",
                                    t.TrenerPrijmeni ?? "",
                                    t.SponzorNazev ?? "-",
                                    t.PocetTrofeju.ToString(),
                                    PersonalDataMasker.MaskAmount(t.Plat, PersonalDataMasker.ShouldHide(user, _sessionService.HidePersonalData))
                                },
                                ContextActions = actions
                            };
                        }).ToList();
                },
                Role.ADMIN, Role.CLEN_KLUBU, Role.TRENER);
        }

        public Task<IActionResult> Sponzori() => RenderTableAsync(
            nameof(Sponzori),
            "Sponzoři",
            new() { "Název" },
            async () => (await _sponzoriService.GetAllSponzori())
                .Select(s => new SectionTableRow
                {
                    Id = s.Id,
                    Cells = new() { s.Nazev ?? "" }
                }).ToList(),
            Role.ADMIN);

        public Task<IActionResult> Treninky()
        {
            var user = _sessionService.CurrentUser;
            var title = user != null && user.Role == Role.ADMIN ? "Tréninky" : "Moje tréninky";

            return RenderTableAsync(
                nameof(Treninky),
                title,
                new() { "Datum", "Typ tréninku", "Disciplína", "Trenér" },
                async () => (await _treninkyService.GetAllTreninkyAsync())
                    .Select(t =>
                    {
                        var actions = new List<RowContextAction>
                        {
                            new() { Label = "Všichni účastníci tréninku", Url = Url.Action(nameof(UcastniciTreninku), new { id = t.TreninkID })! }
                        };
                        if (user!.Role == Role.ADMIN || user.Role == Role.TRENER)
                        {
                            actions.Add(new() { Label = "Naplánovat pro člena klubu", Url = Url.Action(nameof(AddTreninkProClenaForm), new { treninkId = t.TreninkID })! });
                        }
                        return new SectionTableRow
                        {
                            Id = t.TreninkID,
                            Cells = new()
                            {
                                t.Datum.ToString("dd.MM.yyyy HH:mm"),
                                t.TypTreninkuNazev ?? "",
                                t.Disciplina ?? "",
                                t.TrenerPrijmeni ?? ""
                            },
                            ContextActions = actions
                        };
                    }).ToList(),
                Role.ADMIN, Role.CLEN_KLUBU, Role.TRENER);
        }

        public Task<IActionResult> Souteze() => RenderTableAsync(
            nameof(Souteze),
            "Soutěže",
            new() { "Název", "Disciplína", "Cena", "Trofej" },
            async () => (await _soutezeService.GetAllSouteze())
                .Select(s => new SectionTableRow
                {
                    Id = s.Id,
                    Cells = new()
                    {
                        s.Nazev ?? "",
                        s.SportovniDisciplinaNazev ?? "",
                        s.CenaCastka.ToString("N0"),
                        s.TrofejFlag ? "Ano" : "Ne"
                    },
                    ContextActions = new()
                    {
                        new() { Label = "Zobrazit soutěžní zápasy", Url = Url.Action(nameof(SoutezniZapasy), new { id = s.Id })! },
                        new() { Label = "Zobrazit soutěžní výsledky", Url = Url.Action(nameof(VysledkySouteze), new { id = s.Id })! }
                    }
                }).ToList(),
            Role.ADMIN, Role.NEOVERENY);

        public Task<IActionResult> Osoby() => RenderTableAsync(
            nameof(Osoby),
            "Osoby",
            new() { "Jméno", "Příjmení", "Datum narození", "E-mail", "Typ", "Disciplína" },
            async () =>
            {
                var hide = PersonalDataMasker.ShouldHide(_sessionService.CurrentUser, _sessionService.HidePersonalData);
                return (await _osobyService.GetAllOsoby())
                    .Select(o => new SectionTableRow
                    {
                        Id = o.OsobaId,
                        Cells = new()
                        {
                            o.Jmeno ?? "",
                            o.Prijmeni ?? "",
                            PersonalDataMasker.MaskDate(o.DatumNarozeni, hide),
                            PersonalDataMasker.MaskEmail(o.Mail, hide),
                            o.TypOsoby.ToString(),
                            o.SportovniDisciplinaNazev ?? ""
                        }
                    }).ToList();
            },
            Role.ADMIN);

        public Task<IActionResult> TypyTreninku() => RenderTableAsync(
            nameof(TypyTreninku),
            "Typy tréninků",
            new() { "Název" },
            async () => (await _typyTreninkuService.GetAllTypyTreninku())
                .Select(t => new SectionTableRow
                {
                    Id = t.Id,
                    Cells = new() { t.Nazev ?? "" }
                }).ToList(),
            Role.ADMIN);

        public Task<IActionResult> Ceny() => RenderTableAsync(
            nameof(Ceny),
            "Ceny",
            new() { "Částka", "Trofej" },
            async () => (await _cenyService.GetAllCeny())
                .Select(c => new SectionTableRow
                {
                    Id = c.Id,
                    Cells = new()
                    {
                        c.Castka.ToString("N0"),
                        c.TrofejFlag ? "Ano" : "Ne"
                    }
                }).ToList(),
            Role.ADMIN);

        public Task<IActionResult> Discipliny() => RenderTableAsync(
            nameof(Discipliny),
            "Disciplíny",
            new() { "Název" },
            async () => (await _disciplinyService.GetAllDiscipliny())
                .Select(d => new SectionTableRow
                {
                    Id = d.Id,
                    Cells = new() { d.Nazev ?? "" }
                }).ToList(),
            Role.ADMIN);

        public Task<IActionResult> Treneri() => RenderTableAsync(
            nameof(Treneri),
            "Trenéři",
            new() { "Jméno", "Příjmení", "E-mail", "Zkušenost (roky)" },
            async () =>
            {
                var hide = PersonalDataMasker.ShouldHide(_sessionService.CurrentUser, _sessionService.HidePersonalData);
                return (await _treneriService.GetAllTreneri())
                    .Select(t => new SectionTableRow
                    {
                        Id = t.Id,
                        Cells = new()
                        {
                            t.Osoba?.Jmeno ?? "",
                            t.Osoba?.Prijmeni ?? "",
                            PersonalDataMasker.MaskEmail(t.Osoba?.Mail, hide),
                            t.Zkusenost.ToString()
                        }
                    }).ToList();
            },
            Role.ADMIN);

        public Task<IActionResult> ClenoveKlubu() => RenderTableAsync(
            nameof(ClenoveKlubu),
            "Členové",
            new() { "Jméno", "Příjmení", "Tým", "Body", "Datum registrace" },
            async () => (await _clenoveKlubuService.GetAllClenove())
                .Select(c => new SectionTableRow
                {
                    Id = c.Id,
                    Cells = new()
                    {
                        c.Osoba?.Jmeno ?? "",
                        c.Osoba?.Prijmeni ?? "",
                        c.TymName ?? "-",
                        c.Body.ToString(),
                        c.DatumRegistrace.ToString("dd.MM.yyyy")
                    },
                    ContextActions = new()
                    {
                        new() { Label = "Zobrazit tréninky člena", Url = Url.Action(nameof(TreninkyClena), new { id = c.Id })! },
                        new() { Label = "Aktivita a doporučení", Url = Url.Action(nameof(Zebrek), new { clenId = c.Id })! }
                    }
                }).ToList(),
            Role.ADMIN, Role.NEOVERENY);

        public Task<IActionResult> Uzivatele() => RenderTableAsync(
            nameof(Uzivatele),
            "Uživatelé",
            new() { "Přihlašovací jméno", "Role", "Osoba" },
            async () =>
            {
                var osoby = (await _osobyService.GetAllOsoby())
                    .ToDictionary(o => o.OsobaId, o => $"{o.Jmeno} {o.Prijmeni}");

                return (await _uzivateleService.GetAllUzivatele())
                    .Select(u => new SectionTableRow
                    {
                        Id = u.Id,
                        Cells = new()
                        {
                            u.PrihlasovaciJmeno ?? "",
                            u.Role.ToString(),
                            u.OsobaId.HasValue && osoby.TryGetValue(u.OsobaId.Value, out var jmeno) ? jmeno : "-"
                        },
                        ContextActions = new()
                        {
                            new() { Label = "Emulovat uživatele", Url = Url.Action(nameof(EmulateUser), new { id = u.Id })! }
                        }
                    }).ToList();
            },
            Role.ADMIN);

        #endregion

        #region CRUD (Create / Edit / Save / Delete)

        [HttpGet]
        public async Task<IActionResult> Create(string section)
        {
            var auth = EnsureAuthenticated();
            if (auth != null) return auth;
            if (!CanModifySection(section)) return RedirectToAction(section);

            try
            {
                var vm = await BuildFormAsync(section, null);
                return View("EditItem", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při přípravě formuláře pro {Section}.", section);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return RedirectToAction(section);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string section, int id)
        {
            var auth = EnsureAuthenticated();
            if (auth != null) return auth;
            if (!CanModifySection(section)) return RedirectToAction(section);

            try
            {
                var vm = await BuildFormAsync(section, id);
                return View("EditItem", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při načítání záznamu {Id} v sekci {Section}.", id, section);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return RedirectToAction(section);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(string section, int? id, IFormCollection form)
        {
            var auth = EnsureAuthenticated();
            if (auth != null) return auth;
            if (!CanModifySection(section)) return RedirectToAction(section);

            try
            {
                await SaveEntityAsync(section, id, form);
                TempData["SuccessMessage"] = id.HasValue ? "Záznam byl úspěšně upraven." : "Záznam byl úspěšně přidán.";
                return RedirectToAction(section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při ukládání v sekci {Section}.", section);
                _errorLogger.LogError(_sessionService.CurrentUser?.PrihlasovaciJmeno, $"Uložení v sekci {section}", ex);
                var vm = await BuildFormAsync(section, id);
                vm.ErrorMessage = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return View("EditItem", vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string section, int id)
        {
            var auth = EnsureAuthenticated();
            if (auth != null) return auth;
            if (!CanModifySection(section)) return RedirectToAction(section);

            try
            {
                await DeleteEntityAsync(section, id);
                TempData["SuccessMessage"] = "Záznam byl úspěšně smazán.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při mazání záznamu {Id} v sekci {Section}.", id, section);
                _errorLogger.LogError(_sessionService.CurrentUser?.PrihlasovaciJmeno, $"Smazání v sekci {section}", ex);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }

            return RedirectToAction(section);
        }

        private async Task<CrudFormViewModel> BuildFormAsync(string section, int? id)
        {
            var vm = new CrudFormViewModel
            {
                SectionKey = section,
                Id = id,
                Title = (id.HasValue ? "Upravit: " : "Přidat: ") + section
            };

            switch (section)
            {
                case nameof(Zapasy):
                {
                    var tymy = await _tymyService.GetTymy(null);
                    var souteze = await _soutezeService.GetAllSouteze();
                    var item = id.HasValue ? (await _zapasyService.GetAllZapasy()).FirstOrDefault(x => x.ZapasId == id.Value) : null;
                    vm.Fields = new()
                    {
                        new() { Name = "Datum", Label = "Datum a čas", InputType = "datetime-local", Value = (item?.Datum ?? DateTime.Now).ToString("yyyy-MM-ddTHH:mm") },
                        new() { Name = "Souper", Label = "Soupeř", InputType = "text", Value = item?.Souper ?? "" },
                        new() { Name = "TymId", Label = "Tým", InputType = "select", Value = item?.TymId.ToString(), Options = tymy.Select(t => new SelectOptionItem { Value = t.TymID.ToString(), Text = t.NazevTymu }).ToList() },
                        new() { Name = "SoutezId", Label = "Soutěž", InputType = "select", Value = item?.SoutezId.ToString(), Options = souteze.Select(s => new SelectOptionItem { Value = s.Id.ToString(), Text = s.Nazev }).ToList() }
                    };
                    break;
                }
                case nameof(Tymy):
                {
                    var discipliny = await _disciplinyService.GetAllDiscipliny();
                    var treneri = await _treneriService.GetAllTreneri();
                    var sponzori = await _sponzoriService.GetAllSponzori();
                    var item = id.HasValue ? (await _tymyService.GetTymy(null)).FirstOrDefault(x => x.TymID == id.Value) : null;
                    var sponzorOptions = new List<SelectOptionItem> { new() { Value = "", Text = "-- Bez sponzora --" } };
                    sponzorOptions.AddRange(sponzori.Select(s => new SelectOptionItem { Value = s.Id.ToString(), Text = s.Nazev }));
                    vm.Fields = new()
                    {
                        new() { Name = "NazevTymu", Label = "Název týmu", InputType = "text", Value = item?.NazevTymu ?? "" },
                        new() { Name = "PocetHracu", Label = "Počet hráčů", InputType = "number", Value = (item?.PocetHracu ?? 0).ToString() },
                        new() { Name = "Plat", Label = "Plat", InputType = "number", Step = "0.01", Value = (item?.Plat ?? 0).ToString(CultureInfo.InvariantCulture) },
                        new() { Name = "PocetTrofeju", Label = "Počet trofejí", InputType = "number", Value = (item?.PocetTrofeju ?? 0).ToString() },
                        new() { Name = "VyseOdmen", Label = "Výše odměn", InputType = "number", Step = "0.01", Value = (item?.VyseOdmen ?? 0).ToString(CultureInfo.InvariantCulture) },
                        new() { Name = "SportovniDisciplinaId", Label = "Disciplína", InputType = "select", Value = item?.SportovniDisciplinaId.ToString(), Options = discipliny.Select(d => new SelectOptionItem { Value = d.Id.ToString(), Text = d.Nazev }).ToList() },
                        new() { Name = "TrenerId", Label = "Trenér", InputType = "select", Value = item?.TrenerId.ToString(), Options = treneri.Select(t => new SelectOptionItem { Value = t.Id.ToString(), Text = $"{t.Osoba?.Jmeno} {t.Osoba?.Prijmeni}" }).ToList() },
                        new() { Name = "SponzorId", Label = "Sponzor", InputType = "select", Required = false, Value = item?.SponzorId?.ToString() ?? "", Options = sponzorOptions }
                    };
                    break;
                }
                case nameof(Sponzori):
                {
                    var item = id.HasValue ? (await _sponzoriService.GetAllSponzori()).FirstOrDefault(x => x.Id == id.Value) : null;
                    vm.Fields = new() { new() { Name = "Nazev", Label = "Název sponzora", InputType = "text", Value = item?.Nazev ?? "" } };
                    break;
                }
                case nameof(Treninky):
                {
                    var typy = await _typyTreninkuService.GetAllTypyTreninku();
                    var discipliny = await _disciplinyService.GetAllDiscipliny();
                    var treneri = await _treneriService.GetAllTreneri();
                    var item = id.HasValue ? (await _treninkyService.GetAllTreninkyAsync()).FirstOrDefault(x => x.TreninkID == id.Value) : null;
                    vm.Fields = new()
                    {
                        new() { Name = "Datum", Label = "Datum a čas", InputType = "datetime-local", Value = (item?.Datum ?? DateTime.Now).ToString("yyyy-MM-ddTHH:mm") },
                        new() { Name = "TypTreninkuId", Label = "Typ tréninku", InputType = "select", Value = item?.TypTreninkuId.ToString(), Options = typy.Select(t => new SelectOptionItem { Value = t.Id.ToString(), Text = t.Nazev }).ToList() },
                        new() { Name = "DisciplinaId", Label = "Disciplína", InputType = "select", Value = item?.DisciplinaId.ToString(), Options = discipliny.Select(d => new SelectOptionItem { Value = d.Id.ToString(), Text = d.Nazev }).ToList() },
                        new() { Name = "TrenerId", Label = "Trenér", InputType = "select", Value = item?.TrenerId.ToString(), Options = treneri.Select(t => new SelectOptionItem { Value = t.Id.ToString(), Text = $"{t.Osoba?.Jmeno} {t.Osoba?.Prijmeni}" }).ToList() }
                    };
                    break;
                }
                case nameof(Souteze):
                {
                    var discipliny = await _disciplinyService.GetAllDiscipliny();
                    var ceny = await _cenyService.GetAllCeny();
                    var item = id.HasValue ? (await _soutezeService.GetAllSouteze()).FirstOrDefault(x => x.Id == id.Value) : null;
                    vm.Fields = new()
                    {
                        new() { Name = "Nazev", Label = "Název soutěže", InputType = "text", Value = item?.Nazev ?? "" },
                        new() { Name = "SportovniDisciplinaId", Label = "Disciplína", InputType = "select", Value = item?.SportovniDisciplinaId.ToString(), Options = discipliny.Select(d => new SelectOptionItem { Value = d.Id.ToString(), Text = d.Nazev }).ToList() },
                        new() { Name = "CenaId", Label = "Cena", InputType = "select", Value = item?.CenaId.ToString(), Options = ceny.Select(c => new SelectOptionItem { Value = c.Id.ToString(), Text = $"{c.Castka:N0} (Trofej: {(c.TrofejFlag ? "Ano" : "Ne")})" }).ToList() }
                    };
                    break;
                }
                case nameof(Osoby):
                {
                    var discipliny = await _disciplinyService.GetAllDiscipliny();
                    var item = id.HasValue ? (await _osobyService.GetAllOsoby()).FirstOrDefault(x => x.OsobaId == id.Value) : null;
                    vm.Fields = new()
                    {
                        new() { Name = "Jmeno", Label = "Jméno", InputType = "text", Value = item?.Jmeno ?? "" },
                        new() { Name = "Prijmeni", Label = "Příjmení", InputType = "text", Value = item?.Prijmeni ?? "" },
                        new() { Name = "DatumNarozeni", Label = "Datum narození", InputType = "date", Value = (item?.DatumNarozeni ?? DateTime.Today.AddYears(-20)).ToString("yyyy-MM-dd") },
                        new() { Name = "Mail", Label = "E-mail", InputType = "text", Value = item?.Mail ?? "" },
                        new() { Name = "TypOsoby", Label = "Typ osoby", InputType = "select", Value = (item?.TypOsoby ?? 'C').ToString(), Options = new() { new() { Value = "C", Text = "Člen klubu (C)" }, new() { Value = "T", Text = "Trenér (T)" } } },
                        new() { Name = "SportovniDisciplinaId", Label = "Disciplína", InputType = "select", Value = item?.SportovniDisciplinaId.ToString(), Options = discipliny.Select(d => new SelectOptionItem { Value = d.Id.ToString(), Text = d.Nazev }).ToList() }
                    };
                    break;
                }
                case nameof(TypyTreninku):
                {
                    var item = id.HasValue ? (await _typyTreninkuService.GetAllTypyTreninku()).FirstOrDefault(x => x.Id == id.Value) : null;
                    vm.Fields = new() { new() { Name = "Nazev", Label = "Název typu tréninku", InputType = "text", Value = item?.Nazev ?? "" } };
                    break;
                }
                case nameof(Ceny):
                {
                    var item = id.HasValue ? (await _cenyService.GetAllCeny()).FirstOrDefault(x => x.Id == id.Value) : null;
                    vm.Fields = new()
                    {
                        new() { Name = "Castka", Label = "Částka", InputType = "number", Step = "0.01", Value = (item?.Castka ?? 0).ToString(CultureInfo.InvariantCulture) },
                        new() { Name = "TrofejFlag", Label = "Obsahuje trofej", InputType = "checkbox", Required = false, IsChecked = item?.TrofejFlag ?? false }
                    };
                    break;
                }
                case nameof(Discipliny):
                {
                    var item = id.HasValue ? (await _disciplinyService.GetAllDiscipliny()).FirstOrDefault(x => x.Id == id.Value) : null;
                    vm.Fields = new() { new() { Name = "Nazev", Label = "Název disciplíny", InputType = "text", Value = item?.Nazev ?? "" } };
                    break;
                }
                case nameof(Treneri):
                {
                    var osoby = await _osobyService.GetAllOsoby();
                    var discipliny = await _disciplinyService.GetAllDiscipliny();
                    var item = id.HasValue ? (await _treneriService.GetAllTreneri()).FirstOrDefault(x => x.Id == id.Value) : null;
                    if (!id.HasValue)
                    {
                        vm.Fields = new()
                        {
                            new() { Name = "OsobaId", Label = "Osoba", InputType = "select", Options = osoby.Select(o => new SelectOptionItem { Value = o.OsobaId.ToString(), Text = $"{o.Jmeno} {o.Prijmeni} ({o.Mail})" }).ToList() },
                            new() { Name = "Zkusenost", Label = "Zkušenost (roky)", InputType = "number", Value = "1" }
                        };
                    }
                    else
                    {
                        vm.Fields = new()
                        {
                            new() { Name = "Jmeno", Label = "Jméno", InputType = "text", Value = item?.Osoba?.Jmeno ?? "" },
                            new() { Name = "Prijmeni", Label = "Příjmení", InputType = "text", Value = item?.Osoba?.Prijmeni ?? "" },
                            new() { Name = "DatumNarozeni", Label = "Datum narození", InputType = "date", Value = (item?.Osoba?.DatumNarozeni ?? DateTime.Today).ToString("yyyy-MM-dd") },
                            new() { Name = "Mail", Label = "E-mail", InputType = "text", Value = item?.Osoba?.Mail ?? "" },
                            new() { Name = "SportovniDisciplinaId", Label = "Disciplína", InputType = "select", Value = item?.Osoba?.SportovniDisciplinaId.ToString(), Options = discipliny.Select(d => new SelectOptionItem { Value = d.Id.ToString(), Text = d.Nazev }).ToList() },
                            new() { Name = "Zkusenost", Label = "Zkušenost (roky)", InputType = "number", Value = (item?.Zkusenost ?? 0).ToString() }
                        };
                    }
                    break;
                }
                case nameof(ClenoveKlubu):
                {
                    var osoby = await _osobyService.GetAllOsoby();
                    var tymy = await _tymyService.GetTymy(null);
                    var discipliny = await _disciplinyService.GetAllDiscipliny();
                    var item = id.HasValue ? (await _clenoveKlubuService.GetAllClenove()).FirstOrDefault(x => x.Id == id.Value) : null;
                    var tymOptions = new List<SelectOptionItem> { new() { Value = "", Text = "-- Bez týmu --" } };
                    tymOptions.AddRange(tymy.Select(t => new SelectOptionItem { Value = t.TymID.ToString(), Text = t.NazevTymu }));
                    if (!id.HasValue)
                    {
                        vm.Fields = new()
                        {
                            new() { Name = "OsobaId", Label = "Osoba", InputType = "select", Options = osoby.Select(o => new SelectOptionItem { Value = o.OsobaId.ToString(), Text = $"{o.Jmeno} {o.Prijmeni} ({o.Mail})" }).ToList() },
                            new() { Name = "TymId", Label = "Tým", InputType = "select", Required = false, Options = tymOptions },
                            new() { Name = "Body", Label = "Body", InputType = "number", Value = "0" },
                            new() { Name = "DatumRegistrace", Label = "Datum registrace", InputType = "date", Value = DateTime.Today.ToString("yyyy-MM-dd") }
                        };
                    }
                    else
                    {
                        vm.Fields = new()
                        {
                            new() { Name = "Jmeno", Label = "Jméno", InputType = "text", Value = item?.Osoba?.Jmeno ?? "" },
                            new() { Name = "Prijmeni", Label = "Příjmení", InputType = "text", Value = item?.Osoba?.Prijmeni ?? "" },
                            new() { Name = "DatumNarozeni", Label = "Datum narození", InputType = "date", Value = (item?.Osoba?.DatumNarozeni ?? DateTime.Today).ToString("yyyy-MM-dd") },
                            new() { Name = "Mail", Label = "E-mail", InputType = "text", Value = item?.Osoba?.Mail ?? "" },
                            new() { Name = "SportovniDisciplinaId", Label = "Disciplína", InputType = "select", Value = item?.Osoba?.SportovniDisciplinaId.ToString(), Options = discipliny.Select(d => new SelectOptionItem { Value = d.Id.ToString(), Text = d.Nazev }).ToList() },
                            new() { Name = "TymId", Label = "Tým", InputType = "select", Required = false, Value = item?.TymId?.ToString() ?? "", Options = tymOptions },
                            new() { Name = "Body", Label = "Body", InputType = "number", Value = (item?.Body ?? 0).ToString() },
                            new() { Name = "DatumRegistrace", Label = "Datum registrace", InputType = "date", Value = (item?.DatumRegistrace ?? DateTime.Today).ToString("yyyy-MM-dd") }
                        };
                    }
                    break;
                }
                case nameof(Uzivatele):
                {
                    var osoby = await _osobyService.GetAllOsoby();
                    var item = id.HasValue ? (await _uzivateleService.GetAllUzivatele()).FirstOrDefault(x => x.Id == id.Value) : null;
                    var roleOptions = Enum.GetNames<Role>().Select(r => new SelectOptionItem { Value = r, Text = r }).ToList();
                    var osobaOptions = new List<SelectOptionItem> { new() { Value = "", Text = "-- Bez osoby --" } };
                    osobaOptions.AddRange(osoby.Select(o => new SelectOptionItem { Value = o.OsobaId.ToString(), Text = $"{o.Jmeno} {o.Prijmeni} ({o.Mail})" }));
                    vm.Fields = new()
                    {
                        new() { Name = "Login", Label = "Přihlašovací jméno", InputType = "text", Value = item?.PrihlasovaciJmeno ?? "" },
                        new() { Name = "Role", Label = "Role", InputType = "select", Value = (item?.Role ?? Role.NEOVERENY).ToString(), Options = roleOptions },
                        new() { Name = "OsobaId", Label = "Osoba", InputType = "select", Required = !id.HasValue, Value = item?.OsobaId?.ToString() ?? "", Options = osobaOptions }
                    };
                    if (!id.HasValue)
                    {
                        vm.Fields.Insert(1, new() { Name = "Password", Label = "Heslo", InputType = "password" });
                    }
                    break;
                }
            }

            return vm;
        }

        private async Task SaveEntityAsync(string section, int? id, IFormCollection form)
        {
            static int ParseInt(IFormCollection f, string key) => int.Parse(f[key]!);
            static int? ParseNullableInt(IFormCollection f, string key) => string.IsNullOrWhiteSpace(f[key]) ? null : int.Parse(f[key]!);
            static decimal ParseDecimal(IFormCollection f, string key) => decimal.Parse(f[key]!, CultureInfo.InvariantCulture);
            static DateTime ParseDate(IFormCollection f, string key) => DateTime.Parse(f[key]!, CultureInfo.InvariantCulture);

            switch (section)
            {
                case nameof(Zapasy):
                {
                    var dto = new ZapasDTO
                    {
                        ZapasId = id ?? 0,
                        Datum = ParseDate(form, "Datum"),
                        Souper = form["Souper"].ToString(),
                        TymId = ParseInt(form, "TymId"),
                        SoutezId = ParseInt(form, "SoutezId")
                    };
                    if (id.HasValue) await _zapasyService.UpdateZapas(dto);
                    else await _zapasyService.AddZapas(dto);
                    break;
                }
                case nameof(Tymy):
                {
                    var dto = new TymDTO
                    {
                        TymID = id ?? 0,
                        NazevTymu = form["NazevTymu"].ToString(),
                        PocetHracu = ParseInt(form, "PocetHracu"),
                        Plat = ParseDecimal(form, "Plat"),
                        PocetTrofeju = ParseInt(form, "PocetTrofeju"),
                        VyseOdmen = ParseDecimal(form, "VyseOdmen"),
                        SportovniDisciplinaId = ParseInt(form, "SportovniDisciplinaId"),
                        TrenerId = ParseInt(form, "TrenerId"),
                        SponzorId = ParseNullableInt(form, "SponzorId")
                    };
                    if (id.HasValue) await _tymyService.UpdateTym(dto);
                    else await _tymyService.AddTym(dto);
                    break;
                }
                case nameof(Sponzori):
                {
                    var dto = new SponzorDTO { Id = id ?? 0, Nazev = form["Nazev"].ToString() };
                    if (id.HasValue) await _sponzoriService.UpdateSponzor(dto);
                    else await _sponzoriService.AddSponzor(dto);
                    break;
                }
                case nameof(Treninky):
                {
                    var dto = new TreninkDTO
                    {
                        TreninkID = id ?? 0,
                        Datum = ParseDate(form, "Datum"),
                        TypTreninkuId = ParseInt(form, "TypTreninkuId"),
                        DisciplinaId = ParseInt(form, "DisciplinaId"),
                        TrenerId = ParseInt(form, "TrenerId")
                    };
                    if (id.HasValue) await _treninkyService.UpdateTrenink(dto);
                    else await _treninkyService.AddTrenink(dto);
                    break;
                }
                case nameof(Souteze):
                {
                    var dto = new SoutezDTO
                    {
                        Id = id ?? 0,
                        Nazev = form["Nazev"].ToString(),
                        SportovniDisciplinaId = ParseInt(form, "SportovniDisciplinaId"),
                        CenaId = ParseInt(form, "CenaId")
                    };
                    if (id.HasValue) await _soutezeService.UpdateSouteze(dto);
                    else await _soutezeService.AddSoutez(dto);
                    break;
                }
                case nameof(Osoby):
                {
                    var dto = new OsobaDTO
                    {
                        OsobaId = id ?? 0,
                        Jmeno = form["Jmeno"].ToString(),
                        Prijmeni = form["Prijmeni"].ToString(),
                        DatumNarozeni = ParseDate(form, "DatumNarozeni"),
                        Mail = form["Mail"].ToString(),
                        TypOsoby = form["TypOsoby"].ToString()[0],
                        SportovniDisciplinaId = ParseInt(form, "SportovniDisciplinaId")
                    };
                    if (id.HasValue) await _osobyService.Update(dto);
                    else await _osobyService.Add(dto);
                    break;
                }
                case nameof(TypyTreninku):
                {
                    var entity = new TypTreninku(id ?? 0, form["Nazev"].ToString());
                    if (id.HasValue) await _typyTreninkuService.UpdateTyp(entity);
                    else await _typyTreninkuService.AddTyp(entity);
                    break;
                }
                case nameof(Ceny):
                {
                    var trofej = form["TrofejFlag"].ToString().Contains("true", StringComparison.OrdinalIgnoreCase);
                    var entity = new Cena(id ?? 0, ParseDecimal(form, "Castka"), trofej);
                    if (id.HasValue) await _cenyService.UpdateCena(entity);
                    else await _cenyService.AddCena(entity);
                    break;
                }
                case nameof(Discipliny):
                {
                    var dto = new SportovniDisciplinaDTO { Id = id ?? 0, Nazev = form["Nazev"].ToString() };
                    if (id.HasValue) await _disciplinyService.UpdateDisciplina(dto);
                    else await _disciplinyService.AddDisciplina(dto);
                    break;
                }
                case nameof(Treneri):
                {
                    if (!id.HasValue)
                    {
                        var osobaId = ParseInt(form, "OsobaId");
                        var osoba = (await _osobyService.GetAllOsoby()).First(o => o.OsobaId == osobaId);
                        var dto = new TrenerDTO { Id = osobaId, Osoba = osoba, Zkusenost = ParseInt(form, "Zkusenost") };
                        await _treneriService.AddTrenera(dto);
                    }
                    else
                    {
                        var dto = new TrenerDTO
                        {
                            Id = id.Value,
                            Zkusenost = ParseInt(form, "Zkusenost"),
                            Osoba = new OsobaDTO
                            {
                                OsobaId = id.Value,
                                Jmeno = form["Jmeno"].ToString(),
                                Prijmeni = form["Prijmeni"].ToString(),
                                DatumNarozeni = ParseDate(form, "DatumNarozeni"),
                                Mail = form["Mail"].ToString(),
                                TypOsoby = 'T',
                                SportovniDisciplinaId = ParseInt(form, "SportovniDisciplinaId")
                            }
                        };
                        await _treneriService.UpdateTrenera(dto);
                    }
                    break;
                }
                case nameof(ClenoveKlubu):
                {
                    if (!id.HasValue)
                    {
                        var osobaId = ParseInt(form, "OsobaId");
                        var osoba = (await _osobyService.GetAllOsoby()).First(o => o.OsobaId == osobaId);
                        var dto = new ClenKlubuDTO
                        {
                            Id = osobaId,
                            Osoba = osoba,
                            TymId = ParseNullableInt(form, "TymId"),
                            Body = ParseInt(form, "Body"),
                            DatumRegistrace = ParseDate(form, "DatumRegistrace")
                        };
                        await _clenoveKlubuService.AddClena(dto);
                    }
                    else
                    {
                        var dto = new ClenKlubuDTO
                        {
                            Id = id.Value,
                            TymId = ParseNullableInt(form, "TymId"),
                            Body = ParseInt(form, "Body"),
                            DatumRegistrace = ParseDate(form, "DatumRegistrace"),
                            Osoba = new OsobaDTO
                            {
                                OsobaId = id.Value,
                                Jmeno = form["Jmeno"].ToString(),
                                Prijmeni = form["Prijmeni"].ToString(),
                                DatumNarozeni = ParseDate(form, "DatumNarozeni"),
                                Mail = form["Mail"].ToString(),
                                TypOsoby = 'C',
                                SportovniDisciplinaId = ParseInt(form, "SportovniDisciplinaId")
                            }
                        };
                        await _clenoveKlubuService.UpdateClena(dto);
                    }
                    break;
                }
                case nameof(Uzivatele):
                {
                    var login = form["Login"].ToString();
                    var roleStr = form["Role"].ToString();
                    var osobaId = ParseNullableInt(form, "OsobaId");
                    if (!id.HasValue)
                    {
                        await _uzivateleService.CreateUzivatele(login, form["Password"].ToString(), roleStr, osobaId ?? 0);
                    }
                    else
                    {
                        var existing = (await _uzivateleService.GetAllUzivatele()).First(u => u.Id == id.Value);
                        Enum.TryParse<Role>(roleStr, out var parsedRole);
                        var updated = new Uzivatel(id.Value, login, existing.HashovaneHeslo, existing.SaltHeslo, parsedRole, osobaId);
                        await _uzivateleService.UpdateUzivatele(updated);
                    }
                    break;
                }
            }
        }

        private async Task DeleteEntityAsync(string section, int id)
        {
            switch (section)
            {
                case nameof(Zapasy): await _zapasyService.DeleteZapas(id); break;
                case nameof(Tymy): await _tymyService.DeleteTym(id); break;
                case nameof(Sponzori): await _sponzoriService.DeleteSponzor(id); break;
                case nameof(Treninky): await _treninkyService.DeleteTrenink(id); break;
                case nameof(Souteze): await _soutezeService.DeleteSouteze(id); break;
                case nameof(Osoby): await _osobyService.Delete(id); break;
                case nameof(TypyTreninku): await _typyTreninkuService.DeleteTyp(id); break;
                case nameof(Ceny): await _cenyService.DeleteCena(id); break;
                case nameof(Discipliny): await _disciplinyService.DeleteDisciplina(id); break;
                case nameof(Treneri): await _treneriService.DeleteTrenera(id); break;
                case nameof(ClenoveKlubu): await _clenoveKlubuService.DeleteClena(id); break;
                case nameof(Uzivatele): await _uzivateleService.DeleteUzivatele(id); break;
            }
        }

        #endregion

        #region Soubory & Historie

        public async Task<IActionResult> BinarniObsah()
        {
            var authResult = EnsureAuthenticated(Role.ADMIN);
            if (authResult != null) return authResult;

            var model = new BinarniObsahPageViewModel();
            try
            {
                model.Files = await _binarniObsahService.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při načítání souborů.");
                model.ErrorMessage = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFile(IFormFile? file)
        {
            var authResult = EnsureAuthenticated(Role.ADMIN);
            if (authResult != null) return authResult;

            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Vyberte prosím soubor k nahrání.";
                return RedirectToAction(nameof(BinarniObsah));
            }

            var tempDir = Path.Combine(Path.GetTempPath(), $"upload_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            var tempPath = Path.Combine(tempDir, Path.GetFileName(file.FileName));

            try
            {
                await using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await _binarniObsahService.UploadFileAsync(tempPath, _sessionService.CurrentUser!.PrihlasovaciJmeno);
                TempData["SuccessMessage"] = "Soubor byl úspěšně nahrán.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při nahrávání souboru.");
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, true);
            }

            return RedirectToAction(nameof(BinarniObsah));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var authResult = EnsureAuthenticated(Role.ADMIN);
            if (authResult != null) return authResult;

            try
            {
                await _binarniObsahService.DeleteFileAsync(id, _sessionService.CurrentUser!.PrihlasovaciJmeno);
                TempData["SuccessMessage"] = "Soubor byl smazán.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při mazání souboru ID {FileId}.", id);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }

            return RedirectToAction(nameof(BinarniObsah));
        }

        public async Task<IActionResult> DownloadFile(int id)
        {
            var authResult = EnsureAuthenticated(Role.ADMIN);
            if (authResult != null) return authResult;

            try
            {
                var file = await _binarniObsahService.GetFileAsync(id);
                if (file == null || file.Obsah == null)
                    return NotFound();

                var fileName = string.IsNullOrWhiteSpace(file.PriponaSouboru)
                    ? file.NazevSouboru
                    : $"{file.NazevSouboru}.{file.PriponaSouboru.TrimStart('.')}";

                return File(file.Obsah, string.IsNullOrWhiteSpace(file.MimeTyp) ? "application/octet-stream" : file.MimeTyp, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při stahování souboru ID {FileId}.", id);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return RedirectToAction(nameof(BinarniObsah));
            }
        }

        public async Task<IActionResult> ExportHistorie()
        {
            var authResult = EnsureAuthenticated(Role.ADMIN);
            if (authResult != null) return authResult;

            var tempPath = Path.Combine(Path.GetTempPath(), $"historie_{Guid.NewGuid():N}.xlsx");
            try
            {
                await _historieZmenService.ExportToExcelAsync(tempPath);
                var bytes = await System.IO.File.ReadAllBytesAsync(tempPath);
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "HistorieZmen.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při exportu historie změn.");
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return RedirectToAction(nameof(BinarniObsah));
            }
            finally
            {
                if (System.IO.File.Exists(tempPath))
                    System.IO.File.Delete(tempPath);
            }
        }

        #endregion

        #region Context Menu Actions (Three-Dots)

        public Task<IActionResult> ClenoveTymu(int id) => RenderTableAsync(
            nameof(ClenoveKlubu),
            "Členové týmu",
            new() { "Jméno", "Příjmení", "Tým", "Body", "Datum registrace" },
            async () => (await _clenoveKlubuService.GetClenoveZTymu(id))
                .Select(c => new SectionTableRow
                {
                    Id = c.Id,
                    Cells = new()
                    {
                        c.Osoba?.Jmeno ?? "",
                        c.Osoba?.Prijmeni ?? "",
                        c.TymName ?? "-",
                        c.Body.ToString(),
                        c.DatumRegistrace.ToString("dd.MM.yyyy")
                    }
                }).ToList(),
            Role.ADMIN, Role.TRENER, Role.CLEN_KLUBU);

        public Task<IActionResult> ZapasyTymu(int id) => RenderTableAsync(
            nameof(Zapasy),
            "Zápasy týmu",
            new() { "Datum", "Soupeř", "Tým", "Soutěž" },
            async () => (await _zapasyService.GetZapasyTymu(id))
                .Select(z => new SectionTableRow
                {
                    Id = z.ZapasId,
                    Cells = new()
                    {
                        z.Datum.ToString("dd.MM.yyyy HH:mm"),
                        z.Souper ?? "",
                        z.TymNazev ?? "",
                        z.SoutezNazev ?? ""
                    }
                }).ToList(),
            Role.ADMIN, Role.TRENER, Role.CLEN_KLUBU);

        public async Task<IActionResult> UspesnostTymu(int id)
        {
            var auth = EnsureAuthenticated(Role.ADMIN, Role.TRENER, Role.CLEN_KLUBU);
            if (auth != null) return auth;

            try
            {
                var uspesnost = await _analytikaService.GetUspesnostTymuAsync(id);
                TempData["SuccessMessage"] = $"Úspěšnost týmu podle FN_USPESNOST_TYMU: {uspesnost:N2} %";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při výpočtu úspěšnosti týmu {TymId}.", id);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }

            return RedirectToAction(nameof(Tymy));
        }

        [HttpGet]
        public async Task<IActionResult> AddClenDoTymuForm(int tymId)
        {
            var auth = EnsureAuthenticated(Role.ADMIN);
            if (auth != null) return auth;

            var clenove = await _clenoveKlubuService.GetAllClenove();
            var vm = new CrudFormViewModel
            {
                SectionKey = nameof(Tymy),
                PostAction = nameof(SaveClenDoTymu),
                Title = "Přidat člena do týmu",
                Fields = new()
                {
                    new() { Name = "TymId", Label = "Tým", InputType = "hidden", Value = tymId.ToString() },
                    new()
                    {
                        Name = "ClenId",
                        Label = "Člen klubu",
                        InputType = "select",
                        Options = clenove.Select(c => new SelectOptionItem
                        {
                            Value = c.Id.ToString(),
                            Text = $"{c.Osoba?.Jmeno} {c.Osoba?.Prijmeni} ({c.TymName ?? "Bez týmu"})"
                        }).ToList()
                    }
                }
            };
            return View("EditItem", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveClenDoTymu(int tymId, int clenId)
        {
            var auth = EnsureAuthenticated(Role.ADMIN);
            if (auth != null) return auth;

            try
            {
                var msg = await _analytikaService.PrestupHraceAsync(clenId, tymId);
                TempData["SuccessMessage"] = string.IsNullOrEmpty(msg) ? "Člen byl přidán do týmu." : msg;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při přidání člena {ClenId} do týmu {TymId}.", clenId, tymId);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            return RedirectToAction(nameof(Tymy));
        }

        public Task<IActionResult> UcastniciTreninku(int id) => RenderTableAsync(
            nameof(ClenoveKlubu),
            "Účastníci tréninku",
            new() { "Jméno", "Příjmení", "Tým", "Body", "Datum registrace" },
            async () => (await _clenoveKlubuService.GetClenoveProTrenink(id))
                .Select(c => new SectionTableRow
                {
                    Id = c.Id,
                    Cells = new()
                    {
                        c.Osoba?.Jmeno ?? "",
                        c.Osoba?.Prijmeni ?? "",
                        c.TymName ?? "-",
                        c.Body.ToString(),
                        c.DatumRegistrace.ToString("dd.MM.yyyy")
                    }
                }).ToList(),
            Role.ADMIN, Role.TRENER, Role.CLEN_KLUBU);

        [HttpGet]
        public async Task<IActionResult> AddTreninkProClenaForm(int treninkId)
        {
            var auth = EnsureAuthenticated(Role.ADMIN, Role.TRENER);
            if (auth != null) return auth;

            var clenove = await _clenoveKlubuService.GetAllClenove();
            var vm = new CrudFormViewModel
            {
                SectionKey = nameof(Treninky),
                PostAction = nameof(SaveTreninkProClena),
                Title = "Naplánovat trénink pro člena",
                Fields = new()
                {
                    new() { Name = "TreninkId", Label = "Trénink", InputType = "hidden", Value = treninkId.ToString() },
                    new()
                    {
                        Name = "ClenId",
                        Label = "Člen klubu",
                        InputType = "select",
                        Options = clenove.Select(c => new SelectOptionItem
                        {
                            Value = c.Id.ToString(),
                            Text = $"{c.Osoba?.Jmeno} {c.Osoba?.Prijmeni}"
                        }).ToList()
                    },
                    new() { Name = "Body", Label = "Body", InputType = "number", Value = "10" }
                }
            };
            return View("EditItem", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTreninkProClena(int treninkId, int clenId, int body)
        {
            var auth = EnsureAuthenticated(Role.ADMIN, Role.TRENER);
            if (auth != null) return auth;

            try
            {
                await _treninkyClenaService.AddTreninkClenaAsync(new TreninkClenaKlubu(treninkId, clenId, body));
                TempData["SuccessMessage"] = "Trénink byl úspěšně naplánován pro člena.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při plánování tréninku {TreninkId} pro člena {ClenId}.", treninkId, clenId);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            return RedirectToAction(nameof(Treninky));
        }

        public Task<IActionResult> SoutezniZapasy(int id) => RenderTableAsync(
            nameof(Zapasy),
            "Soutěžní zápasy",
            new() { "Datum", "Soupeř", "Tým", "Soutěž" },
            async () => (await _zapasyService.GetSoutezniZapasy(id))
                .Select(z => new SectionTableRow
                {
                    Id = z.ZapasId,
                    Cells = new()
                    {
                        z.Datum.ToString("dd.MM.yyyy HH:mm"),
                        z.Souper ?? "",
                        z.TymNazev ?? "",
                        z.SoutezNazev ?? ""
                    }
                }).ToList(),
            Role.ADMIN, Role.NEOVERENY);

        public Task<IActionResult> VysledkySouteze(int id) => RenderTableAsync(
            nameof(Souteze),
            "Výsledky soutěže",
            new() { "Název týmu", "Místo" },
            async () => (await _vysledkySouteziService.GetVysledky(id))
                .Select(v => new SectionTableRow
                {
                    Id = v.TymId,
                    Cells = new()
                    {
                        v.NazevTymu ?? "",
                        v.Misto.ToString()
                    }
                }).ToList(),
            Role.ADMIN, Role.NEOVERENY);

        public Task<IActionResult> TreninkyClena(int id) => RenderTableAsync(
            nameof(ClenoveKlubu),
            "Tréninky člena",
            new() { "Datum tréninku", "Typ tréninku", "Trenér", "Body" },
            async () => (await _treninkyClenaService.GetRozvrhClenaKlubuViewAsync(id))
                .Select(t => new SectionTableRow
                {
                    Id = t.Id,
                    Cells = new()
                    {
                        t.DatumTreninku.ToString("dd.MM.yyyy HH:mm"),
                        t.TypTreninku ?? "",
                        $"{t.TrenerJmeno} {t.TrenerPrijmeni}",
                        t.Body.ToString()
                    }
                }).ToList(),
            Role.ADMIN, Role.NEOVERENY, Role.TRENER, Role.CLEN_KLUBU);

        public async Task<IActionResult> VysledekZapasu(int id)
        {
            var auth = EnsureAuthenticated(Role.ADMIN, Role.NEOVERENY);
            if (auth != null) return auth;

            try
            {
                var v = await _vysledkyZapasuService.GetVysledekZapasu(id);
                if (v == null)
                {
                    TempData["ErrorMessage"] = "Pro vybraný zápas zatím není zadaný výsledek.";
                }
                else
                {
                    TempData["SuccessMessage"] = $"Výsledek zápasu: {v.KonecnyVysledek} ({v.SkoreTym1 ?? "-"} : {v.SkoreTym2 ?? "-"})";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při načítání výsledku zápasu {ZapasId}.", id);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }

            return RedirectToAction(nameof(Zapasy));
        }

        #endregion

        #region Žebříček & DB3-DB5 Akce

        public async Task<IActionResult> Zebrek(int? clenId)
        {
            var auth = EnsureAuthenticated(Role.ADMIN, Role.TRENER);
            if (auth != null) return auth;

            var vm = new ZebrekPageViewModel
            {
                SuccessMessage = TempData["SuccessMessage"] as string,
                ErrorMessage = TempData["ErrorMessage"] as string,
                SelectedClenId = clenId
            };

            try
            {
                vm.Zebrek = await _analytikaService.GetZebrekClenuAsync();

                var role = _sessionService.CurrentUser!.Role;
                if (role == Role.ADMIN || role == Role.TRENER)
                {
                    vm.Tymy = await _tymyService.GetTymy(null);
                    vm.Treninky = await _treninkyService.GetAllTreninkyAsync();
                }
                if (role == Role.ADMIN)
                {
                    vm.Clenove = await _clenoveKlubuService.GetAllClenove();
                    vm.Souteze = await _soutezeService.GetAllSouteze();
                }

                if (clenId.HasValue)
                {
                    vm.SelectedClenName = vm.Zebrek.FirstOrDefault(z => z.ClenKlubuId == clenId.Value)?.CeleJmeno ?? $"ID {clenId.Value}";
                    vm.SouhrnAktivity = await _analytikaService.GetSouhrnAktivityClenaAsync(clenId.Value);
                    vm.DoporuceneTreninky = await _analytikaService.GetDoporuceneTreninkyAsync(clenId.Value);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při načítání žebříčku.");
                vm.ErrorMessage = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunPrepocetBonusu(DateTime datumOd, DateTime datumDo, int minTreninku)
        {
            var auth = EnsureAuthenticated(Role.ADMIN);
            if (auth != null) return auth;

            try
            {
                var count = await _analytikaService.PrepocetBonusuZaObdobiAsync(datumOd, datumDo, minTreninku);
                TempData["SuccessMessage"] = $"Bonusové body byly přepočítány. Aktualizováno členů: {count}.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při přepočtu bonusů.");
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            return RedirectToAction(nameof(Zebrek));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunPrestupHrace(int clenId, int novyTymId)
        {
            var auth = EnsureAuthenticated(Role.ADMIN);
            if (auth != null) return auth;

            try
            {
                var msg = await _analytikaService.PrestupHraceAsync(clenId, novyTymId);
                TempData["SuccessMessage"] = msg;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při přestupu hráče.");
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            return RedirectToAction(nameof(Zebrek));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunHromadnaRegistrace(int treninkId, int tymId, int vychoziBody)
        {
            var auth = EnsureAuthenticated(Role.ADMIN, Role.TRENER);
            if (auth != null) return auth;

            try
            {
                var count = await _analytikaService.HromadnaRegistraceNaTreninkAsync(treninkId, tymId, vychoziBody);
                TempData["SuccessMessage"] = $"Hromadná registrace dokončena. Zapsáno hráčů: {count}.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při hromadné registraci týmu na trénink.");
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            return RedirectToAction(nameof(Zebrek));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunGenerovatRozpis(int soutezId, DateTime prvniDatum, int intervalDny)
        {
            var auth = EnsureAuthenticated(Role.ADMIN);
            if (auth != null) return auth;

            try
            {
                var count = await _analytikaService.GenerovatRozpisZapasuAsync(soutezId, prvniDatum, intervalDny);
                TempData["SuccessMessage"] = $"Rozpis zápasů vygenerován. Vytvořeno zápasů: {count}.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při generování rozpisu zápasů.");
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            return RedirectToAction(nameof(Zebrek));
        }

        #endregion

        #region RO4 (Emulace), DV7 (Katalog DB) a UI5 (UpdateFile)

        [HttpGet]
        public async Task<IActionResult> EmulateUser(int id)
        {
            var current = _sessionService.CurrentUser;
            if (current == null || current.Role != Role.ADMIN)
            {
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var target = (await _uzivateleService.GetAllUzivatele()).FirstOrDefault(u => u.Id == id);
                if (target == null)
                {
                    TempData["ErrorMessage"] = "Uživatel nenalezen.";
                    return RedirectToAction(nameof(Uzivatele));
                }

                if ((target.Role == Role.CLEN_KLUBU || target.Role == Role.TRENER) && target.OsobaId == null)
                {
                    TempData["ErrorMessage"] = "Nelze emulovat uživatele bez přiřazeného OSOBA_ID.";
                    return RedirectToAction(nameof(Uzivatele));
                }

                var admin = _sessionService.OriginalAdminUser ?? current;
                _sessionService.OriginalAdminUser = admin;
                _sessionService.CurrentUser = target;

                _logger.LogInformation("Admin {Admin} zahájil emulaci uživatele {Target} ({Role}).",
                    admin.PrihlasovaciJmeno, target.PrihlasovaciJmeno, target.Role);

                try
                {
                    await _historieZmenService.AddZaznam(new HistorieZmen(
                        0,
                        "UZIVATELE",
                        "EMULACE",
                        DateTime.Now,
                        admin.PrihlasovaciJmeno,
                        $"Admin: {admin.PrihlasovaciJmeno}",
                        $"Emulace uživatele: {target.PrihlasovaciJmeno} ({target.Role})"
                    ));
                }
                catch (Exception logEx)
                {
                    _logger.LogWarning(logEx, "Nepodařilo se zapsat zahájení emulace do HISTORIE_ZMEN.");
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při emulaci uživatele {UserId}.", id);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return RedirectToAction(nameof(Uzivatele));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StopEmulation()
        {
            var original = _sessionService.OriginalAdminUser;
            if (original == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var emulated = _sessionService.CurrentUser;
            _sessionService.CurrentUser = original;
            _sessionService.OriginalAdminUser = null;

            _logger.LogInformation("Admin {Admin} ukončil emulaci uživatele {Emulated}.",
                original.PrihlasovaciJmeno, emulated?.PrihlasovaciJmeno);

            try
            {
                await _historieZmenService.AddZaznam(new HistorieZmen(
                    0,
                    "UZIVATELE",
                    "EMUL_END",
                    DateTime.Now,
                    original.PrihlasovaciJmeno,
                    $"Emulovaný: {emulated?.PrihlasovaciJmeno}",
                    $"Návrat na admina: {original.PrihlasovaciJmeno}"
                ));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Nepodařilo se zapsat ukončení emulace do HISTORIE_ZMEN.");
            }

            return RedirectToAction(nameof(Uzivatele));
        }

        public Task<IActionResult> KatalogDb() => RenderTableAsync(
            nameof(KatalogDb),
            "Katalog databázových objektů (USER_OBJECTS)",
            new() { "Typ objektu", "Název objektu", "Stav", "Vytvořeno" },
            async () => (await _analytikaService.GetUserObjectsAsync())
                .Select((o, idx) => new SectionTableRow
                {
                    Id = idx + 1,
                    Cells = new()
                    {
                        o.ObjectType,
                        o.ObjectName,
                        o.Status,
                        o.Created.ToString("dd.MM.yyyy HH:mm")
                    }
                }).ToList(),
            Role.ADMIN);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFile(int id, IFormFile? file)
        {
            var authResult = EnsureAuthenticated(Role.ADMIN);
            if (authResult != null) return authResult;

            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Vyberte prosím nový soubor pro nahrazení.";
                return RedirectToAction(nameof(BinarniObsah));
            }

            var tempDir = Path.Combine(Path.GetTempPath(), $"upload_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            var tempPath = Path.Combine(tempDir, Path.GetFileName(file.FileName));

            try
            {
                await using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await _binarniObsahService.UpdateFileAsync(id, tempPath, _sessionService.CurrentUser!.PrihlasovaciJmeno);
                TempData["SuccessMessage"] = "Soubor byl úspěšně aktualizován.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při aktualizaci souboru ID {FileId}.", id);
                TempData["ErrorMessage"] = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, true);
            }

            return RedirectToAction(nameof(BinarniObsah));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TogglePrivacy()
        {
            var auth = EnsureAuthenticated(Role.ADMIN);
            if (auth != null) return auth;

            _sessionService.HidePersonalData = !_sessionService.HidePersonalData;
            return RedirectToAction("Index", "Home");
        }

        public Task<IActionResult> ErrorLog() => RenderTableAsync(
            nameof(ErrorLog),
            "Log chyb aplikace",
            new() { "Čas", "Uživatel", "Operace", "Chybová zpráva" },
            () => Task.FromResult(_errorLogger.GetLogs()
                .Select((e, idx) => new SectionTableRow
                {
                    Id = idx + 1,
                    Cells = new()
                    {
                        e.Timestamp.ToString("dd.MM.yyyy HH:mm:ss"),
                        e.User,
                        e.Operation,
                        e.Message
                    }
                }).ToList()),
            Role.ADMIN);

        #endregion
    }
}
