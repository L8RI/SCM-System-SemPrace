Sportovní Klub – Informační systém

Semestrální práce z předmětu Databázové systémy 2 (BDAS2).

- Autor: Anton B. I23120
- Akademický rok: 2026/2027
- Návaznost na BDAS1: Aplikace rozšiřuje původní datový model sportovního klubu z předmětu BDAS1 o správu uživatelských účtů a rolí, ukládání souborů ("BINARNI_OBSAH"), auditní historii změn ("HISTORIE_ZMEN"), analytické pohledy, PL/SQL funkce, dávkové procedury a webové rozhraní v ASP.NET Core MVC.

---

Spuštění aplikace v Dockeru

Požadavky
- Nainstalovaný Docker a Docker Compose
- Připojení k univerzitní síti nebo VPN — školní databázový server Oracle je dostupný pouze z fakultní sítě. Bez aktivní VPN aplikace databázi nenajde a zobrazí uživateli srozumitelnou chybovou hlášku.

Postup spuštění
1. Naklonujte repozitář a přejděte do kořenové složky projektu:
   bash
   git clone https://github.com/L8RI/SCM-System-SemPrace.git
   cd SportovniKlub

2. Vytvořte konfigurační soubor ".env" ze šablony ".env.example":
   bash
   cp .env.example .env

3. V souboru ".env" vyplňte přihlašovací údaje a adresu školního Oracle serveru ("DB_HOST", "DB_PORT", "DB_SERVICE", "DB_USER", "DB_PASSWORD"). Soubor ".env" je uveden v ".gitignore" a do repozitáře se neukládá.
4. Spusťte aplikaci jedním příkazem:
   docker compose up --build
5. Po spuštění otevřete v prohlížeči adresu http://localhost:8080.

---

Testovací účty

| Role | Přihlašovací jméno | Heslo | Poznámka |
| :--- | :--- | :--- | :--- |
| Administrátor ("ADMIN") | "ADMIN" | "123" | Plný přístup ke všem funkcím |
| Trenér ("TRENER") | "[TRENER]" | "[123]" | Účet musí mít přiřazenu osobu ("OSOBA_ID") |
| Člen klubu ("CLEN_KLUBU") | "[CK]" | "[123]" | Účet musí mít přiřazenu osobu ("OSOBA_ID") |
| Neověřený ("NEOVERENY") | "[NEOV]" | "[123]" | Vzniká automaticky při nové registraci |

---

Přehled obrazovek a scénářů podle rolí

Nepřihlášený uživatel a role "NEOVERENY"
Po spuštění se zobrazí přihlašovací obrazovka s možností registrace nového účtu. Nově registrovaný uživatel vždy obdrží nejnižší roli "NEOVERENY". Po přihlášení má přístup pouze ke čtení veřejných přehledů (Zápasy, Soutěže, Členové) bez možnosti cokoliv měnit.

Člen klubu ("CLEN_KLUBU")
Po přihlášení vidí pouze své vlastní údaje v sekcích Můj tým a Moje tréninky. Všechny tabulky jsou pro něj pouze ke čtení — nemůže záznamy přidávat, upravovat ani mazat

Trenér ("TRENER")
Kromě sekcí Můj tým a Moje tréninky (kde může tréninky přidávat, upravovat, mazat a přes kontextové menu "⋮" zobrazit účastníky či naplánovat trénink pro člena) má přístup také do sekce Žebříček & Akce. Zde si může prohlížet žebříček aktivity ("V_ZEBREK_CLENU"), detailní profil člena a hromadně přihlásit celý tým na trénink.

Administrátor ("ADMIN")
Má plný přístup ke všem 14 sekcím aplikace.

Může vytvářet, upravovat a mazat záznamy, používat kontextové akce pod tlačítkem "⋮" (členové týmu, zápasy týmu, úspěšnost týmu, výsledky soutěže či zápasu, tréninky člena), nahrávat a stahovat soubory, exportovat historii změn do Excelu (".xlsx") a spouštět všechny dávkové procedury.

---

Kontrolní seznam požadavků (kapitola 4)

4.1 Databázové objekty (DB)
- DB1 (min. 10 tabulek, 2 číselníky): Splněno — schéma obsahuje 17 tabulek včetně číselníků "SPORTOVNI_DISCIPLINY", "TYPY_TRENINKU" a "CENY".
- DB2 (sekvence pro umělé PK): Splněno — 15 sekvencí "SEQ_*_ID" v ["myDBActualV.sql"](myDBActualV.sql) napojených přes "TRG_BEFORE_INSERT_*" triggery.
- DB3 (min. 3 pohledy různého typu): Splněno — "PLAYER_TEAM_VIEW", "V_TRENINKY_CLENU_INFO", "V_ZEBREK_CLENU" (["myDBActualV.sql"](myDBActualV.sql), ["sql/01_views.sql"](sql/01_views.sql)).
- DB4 (min. 3 funkce s různým výstupem): Splněno — "FN_USPESNOST_TYMU" ("NUMBER"), "FN_SOUHRN_AKTIVITY_CLENA" ("VARCHAR2"), "FN_DOPORUCENE_TRENINKY" ("SYS_REFCURSOR") (["sql/02_functions.sql"](sql/02_functions.sql)).
- DB5 (min. 4 netriviální procedury): Splněno — "PR_PREPOCET_BONUSU_ZA_OBDOBI", "PR_PRESTUP_HRACE", "PR_HROMADNA_REGISTRACE_NA_TRENINK", "PR_GENEROVAT_ROZPIS_ZAPASU" (["sql/03_procedures.sql"](sql/03_procedures.sql)).
- DB6 (min. 2 triggery různého typu): Splněno — 10+ netriviálních triggerů v ["myDBActualV.sql"](myDBActualV.sql) (např. "CHECK_PLAT", "CHECK_TRENER_ZKUSENOST", "SPOCITAT_A_ZVYSIT_CENU", "UPDATE_CLEN_KLUBU_BODY", "UPDATE_POCET_HRACU", "ZVYSIT_PLAT_PO_TROFEJI") + logovací triggery "TRG_HIST_*".
- DB7 (tabulka pro BLOB s metadaty): Splněno — tabulka "BINARNI_OBSAH".
- DB8 (pravidla z BDAS1): Splněno — všechna pravidla SP1–SP16 a PP1–PP10 jsou implementována v ["myDBActualV.sql"](myDBActualV.sql).
- DB9 (řádná data): Splněno — kompletní export schématu v ["myDBActualV.sql"](myDBActualV.sql).

4.2 Datová vrstva aplikace (DV)
- DV1 (implicitní a explicitní kurzor): Splněno — implicitní "FOR" kurzory v procedurách, explicitní "SYS_REFCURSOR" v "FN_DOPORUCENE_TRENINKY" a výběrových procedurách.
- DV2 (CRUD procedurami u min. 5 tabulek): Splněno — více než 10 tabulek používá pro zápisové i výběrové operace uložené procedury ("INSERT_*", "UPDATE_*", "DELETE_*", "ADD_*", "GET*").
- DV3 (hierarchický dotaz): Nepodařilo se mi najít způsob, jak to implementovat tak, aby to v rámci programu      dávalo smysl.
- DV4 (transakce a rollback): Splněno — zajištěno třídou "OracleUnitOfWork".
- DV5 (serverové ověření pravidel): Splněno — validace probíhají v kontrolerech i v databázových procedurách.
- DV6 (parametrizované dotazy): Splněno — všechny dotazy používají "OracleParameter".
- DV7 (výpis z "USER_OBJECTS"): Splněno — sekce "Katalog DB" v levém menu pro "ADMIN" ("AnalytikaRepository.GetUserObjectsAsync").
- DV8 (ošetření chyb DB a logování): Splněno — "DatabaseExceptionHelper" zobrazí srozumitelnou hlášku a chybu zapíše přes "ILogger".

4.3 Uživatelské rozhraní a použitelnost (UI)
- UI1 (zobrazení, přidání, úprava, mazání): Splněno pro CRUD operace.
- UI2 (min. 3 formuláře s validací): Splněno — formuláře pro přihlášení, registraci, CRUD entit a spouštění procedur.
- UI3 (skrytá ID): Splněno — veškerá ID jsou v tabulkách i formulářích skryta a nahrazena čitelnými názvy a výběrovými seznamy.
- UI4 (číselníky jako výběrový seznam): Splněno — řešeno pomocí "<select>" seznamů.
- UI5 (práce s BLOBem): Splněno — nahrání, nahrazení, stažení, smazání, přímý náhled obrázku a navázané údaje ze dvou tabulek ("UZIVATELE" a "OSOBY") v sekci *Soubory*.
- UI6 (navigace z hlavního okna): Splněno — levé menu v "_Layout.cshtml".
- UI7 (české hlášky a zachování hodnot): Splněno.
- UI8 (responzivita a přístupnost): Splněno — layout ve Flexboxu/Gridu a popisky "<label for="...">".

4.4 Role, oprávnění a ochrana údajů (RO)
- RO1 (omezený přístup pro "NEOVERENY", registrace): Splněno.
- RO2 (nejnižší role při registraci): Splněno — registrace vždy nastaví "NEOVERENY".
- RO3 (správa uživatelů): Splněno — sekce *Uživatelé*.
- RO4 (emulace uživatele): Splněno — administrátor může v sekci *Uživatelé* emulovat jiného uživatele (s návratem přes tlačítko "Ukončit emulaci"); přepnutí se zapisuje do aplikačního logu i do "HISTORIE_ZMEN".
- RO5 (skrytí osobních údajů): Splněno — "PersonalDataMasker" maskuje e-mail, datum narození a plat pro neadministrátory; administrátor má volitelný přepínač "Skrýt osobní údaje".
- RO6 (hashovaná hesla se solí): Splněno — "PasswordHasher" (PBKDF2, SHA-256, 100 000 iterací).
- RO7 (serverová kontrola oprávnění): Splněno — "EnsureAuthenticated" a "CanModifySection" v "ClubController".
- RO8 (přístupové údaje mimo repozitář): Splněno — načítání z ".env" přes "DatabaseConfig".

4.5 Data, historie a auditní stopa (DA)
- DA1 (triggery pro logování): Splněno — zápis do "HISTORIE_ZMEN" s využitím "CLIENT_IDENTIFIER".
- DA2 (historie pouze pro administrátora): Splněno — export historie v "ClubController" je dostupný jen pro "ADMIN".
- DA3 (logické mazání): Splněno — tabulky "OSOBY" a "TYMY" používají příznak "AKTIVNI = 0" ("sql/04_soft_delete.sql") a "BINARNI_OBSAH" používá "OPERACE_POSLEDNI = 'DELETE'", aby nedošlo ke ztrátě historie zápasů, výsledků a auditní stopy; běžné číselníky bez vazeb se mažou fyzicky.
- DA4 (zobrazení logu chyb adminovi): Splněno — "FileAppErrorLogger" zapisuje čas, uživatele, operaci a zprávu do "logs/app-errors.log" a administrátor má v menu sekci "Log chyb".
