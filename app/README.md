Programová dokumentace aplikace

1. Použité prostředí a knihovny

- Jazyk a platforma: C# 12 na .NET 8 ("net8.0" pro webovou aplikaci v Dockeru, "net8.0-windows" pro původní desktopovou WPF část).
- Webový framework a server: ASP.NET Core MVC s vestavěným webovým serverem Kestrel (v kontejneru naslouchá na portu "8080").
- Použité knihovny:
  - "Oracle.ManagedDataAccess.Core" ("23.26.0") — nativní spravovaný ovladač pro Oracle Database (běží v Linuxovém kontejneru bez instalace Oracle Instant Client).
  - "ClosedXML" ("0.105.0") — export auditní historie ("HISTORIE_ZMEN") do souboru ".xlsx".
  - Vestavěný DI kontejner ASP.NET Core ("Microsoft.Extensions.DependencyInjection") — správa životního cyklu služeb, repozitářů a "IUnitOfWork".

---

2. Architektura aplikace

Projekt má dvě prezentační vrstvy (webovou "SportovniKlub.Web" a desktopovou "SportovniKlub"), které sdílejí společnou aplikační a datovou logiku:

1. Prezentační vrstva ("SportovniKlub.Web")
   - "Controllers/" ("AccountController", "HomeController", "ClubController") přijímají HTTP požadavky, ověřují oprávnění uživatele na serveru a předávají data do Razor šablon.
   - "Views/" a "wwwroot/css/site.css" zajišťují uživatelské rozhraní, formuláře a kontextové akce ("⋮").
2. Aplikační vrstva ("Services/", "Mappers/", "ModelsDTO/")
   - Služby ("*Service.cs") zapouzdřují business logiku, mapování entit na DTO ("*Mapper.cs") a spouštění operací v rámci transakce přes "IUnitOfWork".
   - "WebSessionService" implementuje "ISessionService" nad "HttpContext.Session".
3. Datová vrstva ("Repositories/", "OracleUnitOfWork.cs", "Models/")
   - ["OracleUnitOfWork.cs"](../SportovniKlub/OracleUnitOfWork.cs) otevírá a uzavírá spojení k Oracle, řídí transakce a při každém připojení nastaví "DBMS_SESSION.SET_IDENTIFIER" podle přihlášeného uživatele.
   - Repozitáře ("*Repository.cs") provádějí SQL dotazy a volají uložené procedury a funkce.

---

3. Spouštění SQL, uložených procedur a parametrizace

Aplikace nepoužívá ORM (např. Entity Framework), ale přímou vrstvu ADO.NET ("OracleCommand", "OracleDataReader"):
- Ochrana proti SQL injection (DV6): Všechny SQL příkazy i volání procedur používají bind proměnné ("OracleParameter"). Skládání SQL z uživatelského vstupu se nikde nepoužívá.
- Uložené procedury a funkce: Spouštěny pomocí "CommandType.StoredProcedure" s "OracleParameter" pro vstupní i výstupní parametry ("Output", "ReturnValue" pro "SYS_REFCURSOR"), případně pomocí "SELECT FN_...(:param) FROM DUAL" u skalárních funkcí.

---

4. Rozdělení přístupu k datům (CRUD)

Aplikace nepoužívá ORM. Čtení probíhá přes parametrizované "SELECT" dotazy nebo "RefCursor" procedury, zápisové operace převážně přes uložené procedury:

| Tabulka | Create | Read | Update | Delete |
| :--- | :--- | :--- | :--- | :--- |
| "CENY" | "ADD_CENA" | "SELECT" | "UPDATE_CENA" | "DELETE_CENA" |
| "CLENOVE_KLUBU" | "ADD_CLEN" | "SELECT" / "GetClenoveKlubuZTymu", "GetClenoveProTrenink" | "UPDATE_CLEN" | "DELETE_CLEN" |
| "OSOBY" | "INSERT_OSOBA" | "SELECT" | "UPDATE_OSOBA" | "DELETE_OSOBA" |
| "SOUTEZE" | "INSERT_SOUTEZ" | "SELECT" | "UPDATE_SOUTEZ" | "DELETE_SOUTEZ" |
| "SPONZORI" | "INSERT_SPONZOR" | "SELECT" | "UPDATE_SPONZOR" | "DELETE_SPONZOR" |
| "SPORTOVNI_DISCIPLINY" | "INSERT_SPORTOVNI_DISCIPLINA" | "SELECT" | "UPDATE_SPORTOVNI_DISCIPLINA" | "DELETE_SPORTOVNI_DISCIPLINA" |
| "TRENERI" | "INSERT_TRENER" | "SELECT" ("JOIN OSOBY") | "UPDATE_TRENER" | "DELETE_TRENER" |
| "TRENINKY" | "INSERT_TRENINK" | "SELECT" / "GetTreninkyForTrener", "GetTreninkyForClen" | "UPDATE_TRENINK" | "DELETE_TRENINK" |
| "TRENINKY_CLENU" | "INSERT_TRENINK_CLENU" | "SELECT" ("V_TRENINKY_CLENU_VIEW") | "UPDATE_TRENINK_CLENU" | "DELETE_TRENINK_CLENU" |
| "TYMY" | "INSERT_TYM" | "SELECT" | "UPDATE_TYM" | "DELETE_TYM" |
| "TYPY_TRENINKU" | "INSERT_TYP_TRENINKU" | "SELECT" | "UPDATE_TYP_TRENINKU" | "DELETE_TYP_TRENINKU" |
| "UZIVATELE" | "INSERT" / "ADD_UZIVATEL" | "SELECT" | "UPDATE_UZIVATEL" | "DELETE_UZIVATEL" |
| "VYSLEDKY_SOUTEZI" | "INSERT_VYSLEDEK_SOUTEZE" | "SELECT" / "GETVYSLEDKYSOUTEZI" | "UPDATE_VYSLEDEK_SOUTEZE" | "DELETE_VYSLEDEK_SOUTEZE" |
| "VYSLEDKY_ZAPASU" | "INSERT_VYSLEDEK_ZAPASU" | "SELECT" | "UPDATE_VYSLEDEK_ZAPASU" | "DELETE_VYSLEDEK_ZAPASU" |
| "ZAPASY" | "INSERT_ZAPAS" | "SELECT" / "GETZAPASYTYMU", "GETSOUTEZNIZAPASY" | "UPDATE_ZAPAS" | "DELETE_ZAPAS" |
| "BINARNI_OBSAH" | Parametrizované SQL | Parametrizované SQL | Parametrizované SQL | Parametrizované SQL |
| "HISTORIE_ZMEN" | Parametrizované SQL | Parametrizované SQL | — | — |

---

5. Autentizace a autorizace

- Uložení hesel: Třída ["PasswordHasher.cs"](../SportovniKlub/PasswordHasher.cs) používá algoritmus PBKDF2 ("Rfc2898DeriveBytes", "SHA256", 100 000 iterací) se 16bajtovou náhodnou solí a porovnání v konstantním čase.
- Kontrola oprávnění: Menu v "_Layout.cshtml" zobrazuje položky podle role, ale hlavní kontrola probíhá na serveru v "ClubController" pomocí metod "EnsureAuthenticated(...)" a "CanModifySection(...)". Přímé zadání adresy nepovolené sekce uživatele přesměruje.
- Emulace a skrytí osobních údajů: Administrátor může v sekci *Uživatelé* přepnout svou relaci na jiného uživatele ("EmulateUser" / "EmulateUserCommand") a kdykoli se vrátit zpět ("StopEmulation"); každé přepnutí se zapisuje do aplikačního logu i do tabulky "HISTORIE_ZMEN". Osobní údaje (e-mail, datum narození, plat) jsou pro běžné uživatele automaticky maskovány třídou "PersonalDataMasker", zatímco administrátor vidí plné údaje (a může si režim skrytí přepínat).

---

6. Obsluha chyb, logování a transakce

- Transakce: "OracleUnitOfWork.Execute(...)" automaticky otevře transakci ("BeginTransaction"), po úspěšném dokončení provede "Commit()" a při jakékoli výjimce "Rollback()".
- Nedostupná databáze a logování: ["DatabaseExceptionHelper.cs"](../SportovniKlub.Web/Infrastructure/DatabaseExceptionHelper.cs) zachytává síťové a databázové výjimky ("OracleException", "TimeoutException", "SocketException"). Uživateli zobrazí srozumitelnou českou hlášku (např. upozornění na chybějící VPN) bez technických detailů, zatímco úplná výjimka se zapíše do logu přes "ILogger".

---

7. Známá omezení a možnosti dalšího rozvoje

Všechny klíčové funkční požadavky jsou implementovány; v dalším rozvoji lze doplnit např. fulltextové vyhledávání v tabulkách nebo archivaci logů.
3. Uživatelské rozhraní vyžaduje výrazná vylepšení.
