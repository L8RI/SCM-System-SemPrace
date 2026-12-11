using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using SportovniKlub.Enums;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.ViewModels;
using SportovniKlub.Views;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SportovniKlub.Interfaces.Services
{
    public interface INavigationService
    {
        Task<UserControl> ShowBinarniObsahWindow();
        void CloseCurrentWindow();
        void CloseLoginWindow();
        void CloseRegistrationWindow();
        void CloseZapasyWindow();
        void CloseMainWindow();

        void ShowRegistrationWindow();
        void ShowLoginWindow();

        //Main Window:
        Task ShowMainWindow();

        //Treninky:
        Task<UserControl> ShowTreninkyWindow();
        Task ShowAddTreninkWindow(Func<Task> onClosed);
        Task ShowEditTreninkWindow(TreninkDTO trenink, Func<Task> onClosed);

        //Typy Treninku:
        Task<UserControl> ShowTypyTreninkuWindow();
        Task ShowAddTypTreninkuWindow(Func<Task> onClosed);
        Task ShowEditTypTreninkuWindow(TypTreninku typTreninku, Func<Task> onClosed);

        //Tymy:
        Task<UserControl> ShowTymyWindow();
        Task ShowAddTymWindow(Func<Task> onClosed);
        Task ShowEditTymWindow(TymDTO tym, Func<Task> onClosed);

        //Osoby:
        Task<UserControl> ShowOsobyWindow();
        Task ShowAddOsobaWindow(Func<Task> onClosed);
        Task ShowEditOsobaWindow(OsobaDTO osoba, Func<Task> onClosed);

        //Souteze:
        Task<UserControl> ShowSoutezeWindow();
        Task ShowAddSoutezWindow(Func<Task> onClosed);
        Task ShowEditSoutezWindow(SoutezDTO soutez, Func<Task> onClosed);

        //Vysledky:
        Task ShowVysledkySoutezeWindow(SoutezDTO soutez);
        Task ShowAddVysledekWindow(SoutezDTO soutez);
        Task ShowEditVysledekWindow(VysledekSoutezeDTO vysledek, Func<Task> onClosed);

        //Zapasy:
        Task<UserControl> ShowZapasyWindow();
        Task ShowZapasyWindow(ZapasyLoadMode mode, int filterId);
        Task<UserControl> ShowZapasyTymuWindow(int tymId);
        Task ShowSoutezniZapasyWindow(int soutezId);
        Task ShowAddZapasWindow(Func<Task> onClosed);
        Task ShowEditZapasWindow(ZapasDTO zapas, Func<Task> onClosed);

        //Vysledky Zapasu:
        Task<UserControl> ShowVysledkyZapasuWindow();
        Task ShowVysledekZapasuWindow(ZapasDTO zapas);
        Task ShowAddVysledekZapasuWindow(ZapasDTO zapas);
        Task ShowEditVysledekZapasuWindow(VysledekZapasu vysledekZapasu, Func<Task> onClosed);

        //Treneri:
        Task<UserControl> ShowTreneriWindow();
        Task ShowAddTrenerWindow(Func<Task> onClosed);
        Task ShowEditTrenerWindow(TrenerDTO trener, Func<Task> onClosed);

        //Clenove Klubu:
        Task<UserControl> ShowClenoveKlubuWindow();
        Task ShowClenoveKlubuForTreninkWindow(int idTreninku);
        Task ShowClenoveKlubuZTymuWindow(int idTymu);
        Task ShowAddClenKlubuWindow(Func<Task> onClosed);
        Task ShowAddClenKlubuDoTymuWindow(int tymId, Func<Task> onClosed);
        Task ShowEditClenKlubuWindow(ClenKlubuDTO clenKlubu, Func<Task> onClosed);

        //Ceny:
        Task<UserControl> ShowCenyWindow();
        Task ShowAddCenaWindow(Func<Task> onClosed);
        Task ShowEditCenaWindow(Cena cena, Func<Task> onClosed);

        //Sportovni discipliny:
        Task<UserControl> ShowDisciplinyWindow();
        Task ShowAddDisciplinaWindow(Func<Task> onClosed);
        Task ShowEditDisciplinaWindow(SportovniDisciplinaDTO sportovniDisciplina, Func<Task> onClosed);

        //Sponzori:
        Task<UserControl> ShowSponzoriWindow();
        Task ShowAddSponzorWindow(Func<Task> onClosed);
        Task ShowEditSponzorWindow(SponzorDTO sponzor, Func<Task> onClosed);

        //Treninky Clena Klubu:
        Task ShowTreninkyClenaKlubuWindow(ClenKlubuDTO clen);
        Task ShowAddTreninkClenaKlubuWindow(int clenKlubuId, int treninkId);
        Task ShowAddTreninkProClenaKlubuWindow(int treninkId);

        //Uzivatele:
        Task<UserControl> ShowUzivateleWindow();
        Task ShowAddUzivateleWindow(Func<Task> onClosed);
        Task ShowEditUzivateleWindow(Uzivatel uzivatel, Func<Task> onClosed);

        //Zebrek:
        Task<UserControl> ShowZebrekWindow();

        //Katalog DB:
        Task<UserControl> ShowKatalogDbWindow();

        //Error Log:
        Task<UserControl> ShowErrorLogWindow();
    }
}
