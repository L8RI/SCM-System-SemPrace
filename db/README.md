Datová část dokumentace

1. Analýza zadání a domény

Databázové schéma slouží k evidenci chodu sportovního klubu v databázi Oracle. Pokrývá správu osob (členů klubu a trenérů), týmů, sportovních disciplín, sponzorů, tréninků a docházky, soutěží, zápasů a jejich výsledků. Pro potřeby semestrální práce BDAS2 je schéma doplněno o správu uživatelských účtů, ukládání binárních souborů a auditní stopu změn.

Číselníky (DB1)
Jako číselníky byly zvoleny tabulky s malou, relativně stabilní množinou hodnot, na které se opakovaně odkazují hlavní entity:
- "SPORTOVNI_DISCIPLINY" — seznam sportovních odvětví klubu (přiřazuje se osobám, týmům, tréninkům i soutěžím).
- "TYPY_TRENINKU" — klasifikace tréninkových jednotek (např. kondiční, taktický, herní).
- "CENY" — definice odměn a příznaku trofeje pro jednotlivé soutěže.

---

2. Datové modely a datový slovník

Obrázky a exporty modelů z Oracle SQL Developer Data Modeleru jsou uloženy ve složce "db/modely/":
- Konceptuální datový model (ERD): ["db/modely/erd.png"](modely/erd.png)
- Logický datový model (LDM): ["db/modely/logicky_model.png"](modely/logicky_model.png)
- Fyzický datový model (PDM) a datový slovník: ["db/modely/datovy_slovnik.pdf"](modely/datovy_slovnik.pdf)

---

3. Strukturální a procedurální pravidla z BDAS1

Strukturální pravidla (SP)

- SP1: Musíme registrovat počet bodů každého jednotlivého člena klubu, a proto v tabulce "TRENINKY_CLENU_KLUBU" je využit složený primární klíč z "TRENINK_ID" a "CLEN_KLUBU_ID". (Řešeno na datové vrstvě — složený PK v "myDBActualV.sql".)
- SP2: Pro sledování výsledků týmů na jednotlivých soutěžích bude použita tabulka "VYSLEDKY_SOUTEZI", která má složený primární klíč z "SOUTEZ_ID" a "TYM_ID". (Řešeno na datové vrstvě — složený PK.)
- SP3: Týmy nemohou mít stejného trenéra, a proto v tabulce "TYMY" má "TRENER_ID" "UNIQUE CONSTRAINT". (Řešeno na datové vrstvě — "UNIQUE" omezení.)
- SP4: Tabulky "CLENOVE_KLUBU" a "TRENERI" dědí svá data z tabulky "OSOBY", k tomu byl v tabulce "OSOBY" vytvořen diskriminační sloupec "TYPOSOBY". (Řešeno na datové vrstvě — supertype/subtype dědičnost + arc triggery "ARC_FKARC_3_CLENOVE_KLUBU" a "ARC_FKARC_3_TRENERI".)
- SP5: "CENY": "cena_id" (PK), Check: "CASTKA IS NOT NULL", "TROFEJ_FLAG IS NOT NULL". (Řešeno na datové vrstvě — PK a "NOT NULL" / "CHECK" omezení.)
- SP6: "CLENOVE_KLUBU": "clen_klubu_id" (PK), "tym_id" (FK), Check: "DATUM_REGISTRACE IS NOT NULL", "BODY IS NOT NULL". (Řešeno na datové vrstvě — PK, FK a "NOT NULL" omezení.)
- SP7: "OSOBY": "osoba_id" (PK), "mail" (UNIQUE), "sportovni_disciplina_id" (FK), Check: "JMENO", "PRIJMENI", "DATUM_NAROZENI", "MAIL", "TYPOSOBY", "SPORTOVNI_DISCIPLINA_ID" "IS NOT NULL". (Řešeno na datové vrstvě — PK, UNIQUE, FK a "NOT NULL" omezení.)
- SP8: "TYPY_TRENINKU": "TYP_TRENINKU_ID" (PK), Check: "NAZEV IS NOT NULL". (Řešeno na datové vrstvě — PK a "NOT NULL" omezení.)
- SP9: "SOUTEZE": "soutez_id" (PK), "nazev" (UNIQUE), "cena_id" (FK), "sportovni_disciplina_id" (FK), Check: "NAZEV", "CENA_ID", "SPORTOVNI_DISCIPLINA_ID" "IS NOT NULL". (Řešeno na datové vrstvě — PK, UNIQUE, FK a "NOT NULL" omezení.)
- SP10: "SPONZORI": "sponzor_id" (PK), "nazev" (UNIQUE), Check: "NAZEV IS NOT NULL". (Řešeno na datové vrstvě — PK, UNIQUE a "NOT NULL" omezení.)
- SP11: "SPORTOVNI_DISCIPLINY": "sportovni_disciplina_id" (PK), "nazev" (UNIQUE), Check: "NAZEV IS NOT NULL". (Řešeno na datové vrstvě — PK, UNIQUE a "NOT NULL" omezení.)
- SP12: "TRENERI": "trener_id" (PK), Check: "ZKUSENOST IS NOT NULL". (Řešeno na datové vrstvě — PK a "NOT NULL" omezení.)
- SP13: "TRENINKY": "trenink_id" (PK), "trener_id" (FK), "typ_treninku_id" (FK), Check: "TRENER_ID", "SPORTOVNI_DISCIPLINA_ID", "TYP_TRENINKU_ID" "IS NOT NULL". (Řešeno na datové vrstvě — PK, FK a "NOT NULL" omezení.)
- SP14: "TYMY": "tym_id" (PK), "nazev_tymu" (UNIQUE), "sportovni_disciplina_id" (FK), "sponzor_id" (FK), "trener_id" (FK, UNIQUE), Check: "NAZEV_TYMU", "POCET_HRACU", "PLAT", "POCET_TROFEJU", "VYSE_ODMEN", "SPORTOVNI_DISCIPLINA_ID", "TRENER_ID" "IS NOT NULL". (Řešeno na datové vrstvě — PK, UNIQUE, FK a "NOT NULL" omezení.)
- SP15: "VYSLEDKY_ZAPASU": "zapas_id" (FK), Check: "KONECNY_VYSLEDEK IN ('Vyhra', 'Porazka', 'Remiza', 'Zruseno')", "ZAPAS_ID", "KONECNY_VYSLEDEK", "SKORE" "IS NOT NULL". (Řešeno na datové vrstvě — FK a "CHECK" omezení.)
- SP16: "ZAPASY": "zapas_id" (PK), "tym_id" (FK), "soutez_id" (FK), Check: "SOUPER", "DATUM", "TYM_ID", "SOUTEZ_ID" "IS NOT NULL". (Řešeno na datové vrstvě — PK, FK a "NOT NULL" omezení.)

Procedurální pravidla (PP)

- PP1: Před vložením nebo aktualizací údajů o týmech v tabulce "TYMY" se ověřuje, že hodnota plat není menší než 500. (Řešeno na datové vrstvě — trigger "CHECK_PLAT".)
- PP2: Před vložením nebo aktualizací údajů o trénincích v tabulce "TRENINKY" se ověřuje, že sportovní disciplína trenéra odpovídá sportovní disciplíně člena klubu. (Řešeno na datové vrstvě — trigger "CHECK_SPORTOVNI_DISCIPLINA_TRENER_A_CLEN_KLUBU".)
- PP3: Před vložením údajů o výsledcích soutěží v tabulce "VYSLEDKY_SOUTEZI" se ověřuje, že sportovní disciplína týmu odpovídá sportovní disciplíně soutěže. (Řešeno na datové vrstvě — trigger "CHECK_SPORTOVNI_DISCIPLINU_TYMU".)
- PP4: Před vložením nebo aktualizací údajů o týmech v tabulce "TYMY" se ověřuje, že trenér má alespoň 5 let zkušeností. (Řešeno na datové vrstvě — trigger "CHECK_TRENER_ZKUSENOST".)
- PP5: Po vložení údajů o výsledcích soutěží do tabulky "VYSLEDKY_SOUTEZI" probíhá výpočet a zvýšení odměny týmu na základě místa, které tým obsadil v soutěži, a přítomnosti sponzora. (Řešeno na datové vrstvě — trigger "SPOCITAT_A_ZVYSIT_CENU".)
- PP6: Před vložením nebo aktualizací údajů o členech klubu v tabulce "CLENOVE_KLUBU" se ověřuje, že členové klubu mladší 16 let nemohou být členy týmu. (Řešeno na datové vrstvě — trigger "TRG_CHECK_DATUM_NAROZENI_BEFORE_INSERT".)
- PP7: Po vložení nebo aktualizaci údajů o trénincích členů klubu v tabulce "TRENINKY_CLENU_KLUBU" probíhá aktualizace bodů v tabulce "CLENOVE_KLUBU". (Řešeno na datové vrstvě — trigger "UPDATE_CLEN_KLUBU_BODY".)
- PP8: Po aktualizaci údajů o členech klubu v tabulce "CLENOVE_KLUBU" probíhá aktualizace počtu hráčů v příslušných týmech v tabulce "TYMY". (Řešeno na datové vrstvě — triggery "UPDATE_POCET_HRACU" a "ZVYSIT_POCET_HRACU".)
- PP9: Po vložení údajů o výsledcích soutěží do tabulky "VYSLEDKY_SOUTEZI" probíhá aktualizace počtu trofejí týmu v tabulce "TYMY". (Řešeno na datové vrstvě — trigger "UPDATE_TYM_POCET_TROFEJU_AFTER_INSERT".)
- PP10: Po vložení údajů o výsledcích soutěží do tabulky "VYSLEDKY_SOUTEZI" probíhá zvýšení platu týmu v tabulce "TYMY", pokud tým získal trofej. (Řešeno na datové vrstvě — trigger "ZVYSIT_PLAT_PO_TROFEJI".)
- Pravidlo navíc v aplikaci: Trenér a člen klubu musí mít při přihlášení přiřazeno "OSOBA_ID" (řešeno na aplikační vrstvě — ověření v "AccountController.Login" a "LoginViewModel"), a při přestupu hráče či hromadné registraci se disciplína kontroluje také v procedurách "PR_PRESTUP_HRACE" a "PR_HROMADNA_REGISTRACE_NA_TRENINK".

---

4. Rozdíly a rozšíření oproti BDAS1

Oproti původní databázi z BDAS1 bylo schéma rozšířeno o:
1. "UZIVATELE" — evidence přihlašovacích jmen, hashovaných hesel se solí, rolí a vazby na "OSOBY".
2. "BINARNI_OBSAH" — ukládání souborů ("BLOB") včetně metadat (název, přípona, MIME typ, data nahrání/úpravy a uživatel).
3. "HISTORIE_ZMEN" — auditní záznamy o provedených operacích ("TABULKA", "OPERACE", "DATUM", "UZIVATEL", staré a nové hodnoty).
4. Analytické a dávkové PL/SQL objekty — pohled "V_ZEBREK_CLENU", tři funkce a čtyři netriviální uložené procedury ve složce "sql/".

---

5. Přehledová tabulka databázových objektů

| Typ objektu | Název / Rozsah | Účel | Využití v aplikaci |
| :--- | :--- | :--- | :--- |
| Pohled (DB3) | "PLAYER_TEAM_VIEW" | Spojovací pohled s přehledem hráčů a jejich týmů | "ClenoveKlubuRepository" |
| Pohled (DB3) | "V_TRENINKY_CLENU_INFO" | Spojovací pohled rozvrhu tréninků konkrétního člena | "TreninkyClenaRepository" (kontextové menu "⋮" → Tréninky člena) |
| Pohled (DB3) | "V_ZEBREK_CLENU" | Agregační žebříček aktivity členů ("BODY", počet tréninků, "RANK()") | Sekce *Žebříček & Akce* ("AnalytikaRepository") |
| Funkce (DB4) | "FN_USPESNOST_TYMU" ("NUMBER") | Výpočet procenta výher týmu ze všech odehraných zápasů | Kontextové menu "⋮" → *Úspěšnost týmu (%)* |
| Funkce (DB4) | "FN_SOUHRN_AKTIVITY_CLENA" ("VARCHAR2") | Výpočet věku, aktivity za 30 dnů ("CASE") a typů tréninků ("LISTAGG") | Detail člena v sekci *Žebříček & Akce* |
| Funkce (DB4) | "FN_DOPORUCENE_TRENINKY" ("SYS_REFCURSOR") | Výběr nadcházejících tréninků dle disciplíny, kde člen není zapsán | Detail člena v sekci *Žebříček & Akce* |
| Procedura (DB5) | "PR_PREPOCET_BONUSU_ZA_OBDOBI" | Dávkový přepočet bonusových bodů za docházku v období + audit | Karta *Přepočet bonusů* v *Žebříček & Akce* |
| Procedura (DB5) | "PR_PRESTUP_HRACE" | Přestup hráče s kontrolou disciplíny a přepočtem "POCET_HRACU" | Karta *Přestup hráče* a přidání člena do týmu |
| Procedura (DB5) | "PR_HROMADNA_REGISTRACE_NA_TRENINK" | Dávkové přihlášení nezapsaných hráčů týmu na trénink | Karta *Hromadná registrace* v *Žebříček & Akce* |
| Procedura (DB5) | "PR_GENEROVAT_ROZPIS_ZAPASU" | Automatická generace zápasů pro soutěž podle disciplíny | Karta *Generovat rozpis* v *Žebříček & Akce* |
| Procedury (CRUD / výběry) | "INSERT_*", "UPDATE_*", "DELETE_*", "ADD_*", "GET*" | Standardní zápisové a výběrové operace nad tabulkami | Příslušné repozitáře ("*Repository.cs") |
| Triggery – business (DB6) | "CHECK_PLAT", "CHECK_SPORTOVNI_DISCIPLINA_TRENER_A_CLEN_KLUBU", "CHECK_SPORTOVNI_DISCIPLINU_TYMU", "CHECK_TRENER_ZKUSENOST", "SPOCITAT_A_ZVYSIT_CENU", "TRG_CHECK_DATUM_NAROZENI_BEFORE_INSERT", "UPDATE_CLEN_KLUBU_BODY", "UPDATE_POCET_HRACU", "ZVYSIT_POCET_HRACU", "UPDATE_TYM_POCET_TROFEJU_AFTER_INSERT", "ZVYSIT_PLAT_PO_TROFEJI" | Vynucení procedurálních pravidel PP1–PP10 (validace platu, věku, disciplín, zkušeností, přepočty odměn, trofejí, bodů a počtu hráčů) | Spouští se automaticky v DB při "INSERT"/"UPDATE" operacích z aplikace |
| Triggery – ostatní a audit (DB6, DA1) | "ARC_FKARC_3_CLENOVE_KLUBU", "ARC_FKARC_3_TRENERI", "TRG_CLEN_KLUBU_TYM_NULL", "TRG_BEFORE_INSERT_*", "TRG_HIST_*" | Kontrola dědičnosti "OSOBY", ošetření "TYM_ID", generování PK ze sekvencí a logování změn do "HISTORIE_ZMEN" | Automaticky při každé změně dat; logy exportuje "HistorieZmenService" |
| Sekvence (DB2) | "SEQ_BINARNI_OBSAH_ID", "SEQ_HISTORIE_ZMEN_ID", "SEQ_OSOBA_ID", "SEQ_PRIZE_ID", "SEQ_SOUTEZ_ID", "SEQ_SPONZOR_ID", "SEQ_SPORTOVNI_DISCIPLINA_ID", "SEQ_TRENINK_ID", "SEQ_TYM_ID", "SEQ_TYP_TRENINKU_ID", "SEQ_UNIVERSAL_ID", "SEQ_UZIVATEL_ID", "SEQ_VYSLEDEK_SOUTEZ_ID", "SEQ_VYSLEDKY_ZAPASU_ID", "SEQ_ZAPAS_ID" | Generování unikátních umělých primárních klíčů | Využívají triggery "TRG_BEFORE_INSERT_*" při vkládání záznamů |
| Kurzory (DV1) | Implicitní "FOR rec IN (...)" a explicitní "SYS_REFCURSOR" | Dávkové zpracování řádků v procedurách a předávání výsledkových sad do aplikace | "PR_PREPOCET_BONUSU_ZA_OBDOBI", "PR_HROMADNA_REGISTRACE_NA_TRENINK", "PR_GENEROVAT_ROZPIS_ZAPASU", "FN_DOPORUCENE_TRENINKY", "GET*" |
| Hierarchický dotaz (DV3) | — | Zatím není implementováno | Chybí (plánováno pro další rozvoj) |
| Tabulka s BLOBem (DB7) | "BINARNI_OBSAH" | Uložení binárních souborů ("OBSAH BLOB") včetně metadat (název, přípona, MIME, data a uživatel) | Sekce *Soubory* ("BinarniObsahRepository", nahrání, stažení a smazání) |

---

6. Pořadí spuštění SQL skriptů

Skripty se spouštějí ručně v Oracle SQL Developeru (Docker je nespouští):
1. ["db/01_ddl.sql"](01_ddl.sql) — sekvence, tabulky, indexy, primární/cizí klíče a omezení (včetně "AKTIVNI" pro DA3).
2. ["db/03_dml.sql"](03_dml.sql) — naplnění všech tabulek počátečními daty.
3. ["db/02_objekty.sql"](02_objekty.sql) — pohledy ("PLAYER_TEAM_VIEW", "V_TRENINKY_CLENU_INFO", "V_ZEBREK_CLENU"), triggery, uložené procedury (CRUD + DB5) a funkce (DB4).
*(Alternativně jsou analytické/rozšiřující skripty uloženy také samostatně ve složce "sql/".)*

Odůvodnění logického mazání (DA3):
Tabulky "OSOBY" a "TYMY" mají rozsáhlé vazby na podřízené entity ("CLENOVE_KLUBU", "TRENERI", "ZAPASY", "VYSLEDKY_SOUTEZI", "UZIVATELE"). Fyzický výmaz by vedl k chybám referenční integrity nebo ke ztrátě historických záznamů o zápasech a soutěžích, proto se záznamy pouze zneplatňují ("AKTIVNI = 0") a zůstávají v auditní stopě "HISTORIE_ZMEN". Obdobně tabulka "BINARNI_OBSAH" označuje smazané soubory hodnotou "OPERACE_POSLEDNI = 'DELETE'".
