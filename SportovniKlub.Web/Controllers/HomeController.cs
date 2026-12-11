using Microsoft.AspNetCore.Mvc;
using SportovniKlub.Interfaces.Services;

namespace SportovniKlub.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISessionService _sessionService;

        public HomeController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public IActionResult Index()
        {
            if (_sessionService.CurrentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(_sessionService.CurrentUser);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
