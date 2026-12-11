using Microsoft.AspNetCore.Mvc;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Security;
using SportovniKlub.Web.Infrastructure;
using SportovniKlub.Web.Models;

namespace SportovniKlub.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUzivateleService _uzivateleService;
        private readonly ISessionService _sessionService;
        private readonly ILogger<AccountController> _logger;
        private readonly IAppErrorLogger _errorLogger;

        public AccountController(
            IUzivateleService uzivateleService,
            ISessionService sessionService,
            ILogger<AccountController> logger,
            IAppErrorLogger errorLogger)
        {
            _uzivateleService = uzivateleService;
            _sessionService = sessionService;
            _logger = logger;
            _errorLogger = errorLogger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (_sessionService.CurrentUser != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Login) || string.IsNullOrWhiteSpace(model.Heslo))
            {
                model.ErrorMessage = "Zadejte prosím přihlašovací jméno i heslo.";
                return View(model);
            }

            try
            {
                var uzivatel = await _uzivateleService.GetUzivatelByLogin(model.Login.Trim());
                if (uzivatel == null)
                {
                    model.ErrorMessage = "Uživatel nenalezen.";
                    return View(model);
                }

                if (!PasswordHasher.Verify(model.Heslo, uzivatel.HashovaneHeslo, uzivatel.SaltHeslo))
                {
                    model.ErrorMessage = "Špatné heslo.";
                    return View(model);
                }

                if ((uzivatel.Role == Role.CLEN_KLUBU || uzivatel.Role == Role.TRENER) && uzivatel.OsobaId == null)
                {
                    model.ErrorMessage = "Osoba nezjištěna (OsobaId je null).";
                    return View(model);
                }

                _sessionService.CurrentUser = uzivatel;
                _logger.LogInformation("User {Login} logged in with role {Role}.", uzivatel.PrihlasovaciJmeno, uzivatel.Role);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při přihlášení uživatele {Login}.", model.Login);
                _errorLogger.LogError(model.Login, "Přihlášení", ex);
                model.ErrorMessage = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Login) || string.IsNullOrWhiteSpace(model.Heslo))
            {
                model.ErrorMessage = "Vyplňte prosím přihlašovací jméno a heslo.";
                return View(model);
            }

            if (model.Heslo != model.PotvrzeniHesla)
            {
                model.ErrorMessage = "Hesla se neshodují.";
                return View(model);
            }

            try
            {
                await _uzivateleService.CreateUzivatele(model.Login.Trim(), model.Heslo);
                model.SuccessMessage = "Registrace proběhla úspěšně. Nyní se můžete přihlásit.";
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chyba při registraci uživatele {Login}.", model.Login);
                _errorLogger.LogError(model.Login, "Registrace", ex);
                model.ErrorMessage = DatabaseExceptionHelper.GetUserFriendlyMessage(ex);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _sessionService.CurrentUser = null;
            return RedirectToAction(nameof(Login));
        }
    }
}
