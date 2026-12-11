using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Services
{
    public class SessionService : ISessionService
    {
        public Uzivatel? CurrentUser { get; set; }
        public Uzivatel? OriginalAdminUser { get; set; }
        public bool HidePersonalData { get; set; }
    }
}
