using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Services
{
    public interface ISessionService
    {
        Uzivatel? CurrentUser { get; set; }
        Uzivatel? OriginalAdminUser { get; set; }
        bool IsEmulating => OriginalAdminUser != null;
        bool HidePersonalData { get; set; }
    }
}
