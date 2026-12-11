using Microsoft.Extensions.DependencyInjection;
using SportovniKlub.Configuration;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Mappers;
using SportovniKlub.Models;
using SportovniKlub.Repositories;
using SportovniKlub.Services;
using SportovniKlub.ViewModels;
using SportovniKlub.ViewModels.AddViewModel;
using SportovniKlub.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace SportovniKlub
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string connectionString;
            try
            {
                connectionString = EnvConnectionStringBuilder.BuildConnectionString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Chyba konfigurace", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            var services = new ServiceCollection();

            services.AddSingleton<ISessionService, SessionService>();
            services.AddSingleton<IAppErrorLogger, FileAppErrorLogger>();

            services.AddScoped<IUnitOfWork>(provider =>
            {
                var sessionService = provider.GetRequiredService<ISessionService>();
                return new OracleUnitOfWork(connectionString, sessionService);
            });

            #region Repositories

            services.AddScoped<TreninkyRepository>();
            services.AddScoped<TymyRepository>();
            services.AddScoped<SportovniDisciplinyRepository>();
            services.AddScoped<SponzoriRepository>();
            services.AddScoped<TreneriRepository>();
            services.AddScoped<OsobyRepository>();
            services.AddScoped<TypyTreninkuRepository>();
            services.AddScoped<CenyRepository>();
            services.AddScoped<SoutezeRepository>();
            services.AddScoped<ZapasyRepository>();
            services.AddScoped<VysledkyZapasuRepository>();
            services.AddScoped<ClenoveKlubuRepository>();
            services.AddScoped<TreninkyClenaRepository>();
            services.AddScoped<UzivateleRepository>();
            services.AddScoped<VysledkySouteziRepository>();
            services.AddScoped<UzivateleRepository>();
            services.AddScoped<BinarniObsahRepository>();
            services.AddScoped<HistorieZmenRepository>();
            services.AddScoped<AnalytikaRepository>();

            #endregion

            #region Services

            services.AddScoped<INavigationService, NavigationService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<ITreninkyService, TreninkyService>();
            services.AddScoped<ITreneriService, TreneriService>();
            services.AddScoped<ITymyService, TymyService>();
            services.AddScoped<ISportovniDisciplinaService, DisciplinyService>();
            services.AddScoped<IOsobyService, OsobyService>();
            services.AddScoped<ITypyTreninkuService, TypyTreninkuService>();
            services.AddScoped<ISponzoriService, SponzoriService>();
            services.AddScoped<ICenyService, CenyService>();
            services.AddScoped<ISoutezeService, SoutezeService>();
            services.AddScoped<IZapasyService, ZapasyService>();
            services.AddScoped<IVysledkyZapasuService, VysledkyZapasuService>();
            services.AddScoped<IClenoveKlubuService, ClenoveKlubuService>();
            services.AddScoped<ITreninkyClenaService, TreninkyClenaService>();
            services.AddScoped<IUzivateleService, UzivateleService>();
            services.AddScoped<IVysledkySouteziService, VysledkySouteziService>();
            services.AddScoped<IBinarniObsahService, BinarniObsahService>();
            services.AddScoped<IHistorieZmenService, HistorieZmenService>();
            services.AddScoped<IAnalytikaService, AnalytikaService>();

            #endregion

            #region ViewModels

            services.AddTransient<TypyTreninkuViewModel>();
            services.AddTransient<AddOrEditTypTreninkuViewModel>();
            services.AddTransient<TreninkyViewModel>();
            services.AddTransient<TymyViewModel>();
            services.AddTransient<AddOrEditTymyViewModel>();
            services.AddTransient<OsobyViewModel>();
            services.AddTransient<AddOrEditOsobaViewModel>();
            services.AddTransient<AddOrEditTreninkViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddTransient<SoutezeViewModel>();
            services.AddTransient<AddOrEditSoutezViewModel>();
            services.AddTransient<ZapasyViewModel>();
            services.AddTransient<AddOrEditZapasViewModel>();
            services.AddTransient<TreneriViewModel>();
            services.AddTransient<AddOrEditTrenerViewModel>();
            services.AddTransient<CenyViewModel>();
            services.AddTransient<AddOrEditCenaViewModel>();
            services.AddTransient<SportovniDisciplinyViewModel>();
            services.AddTransient<AddOrEditSportovniDisciplinaViewModel>();
            services.AddTransient<SponzoriViewModel>();
            services.AddTransient<AddOrEditSponzorViewModel>();
            services.AddTransient<ClenoveKlubuViewModel>();
            services.AddTransient<AddOrEditClenKlubuViewModel>();
            services.AddTransient<TreninkyClenaKlubuViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<RegistrationViewModel>();
            services.AddTransient<VysledkyZapasuViewModel>();
            services.AddTransient<AddOrEditVysledekZapasuViewModel>();
            services.AddTransient<AddOrEditTreninkClenaKlubuViewModel>();
            services.AddTransient<AddOrEditVysledekSouteziViewModel>();
            services.AddTransient<VysledkySouteziViewModel>();
            services.AddTransient<UzivateleViewModel>();
            services.AddTransient<AddOrEditUzivateleViewModel>();
            services.AddTransient<BinarniObsahViewModel>();
            services.AddTransient<AddClenaKlubuDoTymuViewModel>();
            services.AddTransient<AddTreninkProClenaKlubuViewModel>();
            services.AddTransient<ZebrekViewModel>();
            services.AddTransient<KatalogDbViewModel>();
            services.AddTransient<ErrorLogViewModel>();

            #endregion

            #region Views

            services.AddTransient<TymyWindow>();
            services.AddTransient<TypyTreninkuWindow>();
            services.AddTransient<AddOrEditTypTreninkuWindow>();
            services.AddTransient<TreninkyWindow>();
            services.AddTransient<OsobyWindow>();
            services.AddTransient<AddOrEditOsobaWindow>();
            services.AddTransient<SoutezeWindow>();
            services.AddTransient<AddOrEditTreninkWindow>();
            services.AddTransient<AddOrEditTymyWindow>();
            services.AddTransient<AddOrEditSoutezWindow>();
            services.AddTransient<ZapasyWindow>();
            services.AddTransient<AddOrEditZapasWindow>();
            services.AddTransient<TreneriWindow>();
            services.AddTransient<AddOrEditTrenerWindow>();
            services.AddTransient<CenyWindow>();
            services.AddTransient<AddOrEditCenaWindow>();
            services.AddTransient<SportovniDisciplinyWindow>();
            services.AddTransient<AddOrEditSportovniDisciplinaWindow>();
            services.AddTransient<SponzoriWindow>();
            services.AddTransient<AddOrEditSponzorWindow>();
            services.AddTransient<ClenoveKlubuWindow>();
            services.AddTransient<AddOrEditClenKlubuWindow>();
            services.AddTransient<TreninkyClenaKlubuWindow>();
            services.AddTransient<LoginWindow>();
            services.AddTransient<MainWindow>();
            services.AddTransient<RegistrationWindow>();
            services.AddTransient<VysledkyZapasuWindow>();
            services.AddTransient<AddOrEditVysledekZapasuWindow>();
            services.AddTransient<AddOrEditTreninkClenaKlubuWindow>();
            services.AddTransient<VysledkySouteziWindow>();
            services.AddTransient<AddOrEditVysledekSouteziWindow>();
            services.AddTransient<UzivateleWindow>();
            services.AddTransient<AddOrEditUzivateleWindow>();
            services.AddTransient<BinarniObsahWindow>();
            services.AddTransient<AddClenaKlubuDoTymuWindow>();
            services.AddTransient<AddTreninkProClenaKlubuWindow>();

            #endregion

            #region Mappers

            services.AddScoped<ITreninkyMapper, TreninkyMapper>();
            services.AddScoped<ITymyMapper, TymyMapper>();
            services.AddScoped<IOsobyMapper, OsobyMapper>();
            services.AddScoped<ITreneriMapper, TreneriMapper>();
            services.AddScoped<ISportovniDisciplinyMapper, SportovniDisciplinyMapper>();
            services.AddScoped<ISponzoriMapper, SponzoriMapper>();
            services.AddScoped<ISoutezeMapper, SoutezeMapper>();
            services.AddScoped<IZapasyMapper, ZapasyMapper>();
            services.AddScoped<IClenoveKlubuMapper, ClenoveKlubuMapper>();

            #endregion

            ServiceProvider = services.BuildServiceProvider();

            var navigationService = ServiceProvider.GetRequiredService<INavigationService>();
            navigationService.ShowLoginWindow();
        }
    }
}
