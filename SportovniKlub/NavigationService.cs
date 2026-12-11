using Microsoft.Extensions.DependencyInjection;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Enums;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.Services;
using SportovniKlub.ViewModels;
using SportovniKlub.ViewModels.AddViewModel;
using SportovniKlub.Views;
using SportovniKlub.Views.ViewsControl;
using SportovniKlub.Views.ViewsControls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace SportovniKlub
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IMessageService _messageService;

        public NavigationService(IServiceProvider serviceProvider, IMessageService messageService) 
        {
            _serviceProvider = serviceProvider;
            _messageService = messageService;
        }

        public Task<UserControl> ShowErrorLogWindow()
        {
            var scope = App.ServiceProvider.CreateScope();
            var viewModel = scope.ServiceProvider.GetRequiredService<ErrorLogViewModel>();
            return Task.FromResult<UserControl>(new ErrorLogViews
            {
                DataContext = viewModel
            });
        }

        public async Task<UserControl> ShowKatalogDbWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();
                var viewModel = scope.ServiceProvider.GetRequiredService<KatalogDbViewModel>();
                await viewModel.LoadAsync();

                return new KatalogDbViews
                {
                    DataContext = viewModel
                };
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
            }
            return null;
        }

        public async Task<UserControl> ShowZebrekWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();
                var viewModel = scope.ServiceProvider.GetRequiredService<ZebrekViewModel>();
                await viewModel.LoadAsync();

                return new ZebrekViews
                {
                    DataContext = viewModel
                };
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
            }
            return null;
        }

        public async Task<UserControl> ShowBinarniObsahWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<BinarniObsahViewModel>();
                await viewModel.LoadList();

                var view = new BinarniObsahViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public void ShowRegistrationWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<RegistrationViewModel>();

                var window = scope.ServiceProvider.GetRequiredService<RegistrationWindow>();
                window.DataContext = viewModel;

                window.Closed += (s, e) => scope.Dispose();

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public void ShowLoginWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<LoginViewModel>();

                var window = scope.ServiceProvider.GetRequiredService<LoginWindow>();
                window.DataContext = viewModel;

                window.Closed += (s, e) => scope.Dispose();

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        #region Close windows

        private void CloseWindow<T>() where T : Window
        {
            var window = Application.Current.Windows.OfType<T>().FirstOrDefault();
            window.Close();
        }

        public void CloseLoginWindow()
        {
            CloseWindow<LoginWindow>();
        }

        public void CloseZapasyWindow()
        {
            CloseWindow<ZapasyWindow>();
        }

        public void CloseMainWindow()
        {
            CloseWindow<MainWindow>();
        }

        public void CloseRegistrationWindow()
        {
            CloseWindow<RegistrationWindow>();
        }

        public void CloseCurrentWindow()
        {
            Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive)
                ?.Close();
        }

        #endregion

        #region Main Window

        public async Task ShowMainWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = App.ServiceProvider.GetRequiredService<MainViewModel>();

                viewModel.InitializeMenu();

                var window = scope.ServiceProvider.GetRequiredService<MainWindow>();
                window.DataContext = viewModel;

                window.Closed += (s, e) => scope.Dispose();

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        #endregion

        #region Osoby

        public async Task<UserControl> ShowOsobyWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<OsobyViewModel>();
                await viewModel.LoadOsobyAsync();

                var view = new OsobyViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddOsobaWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditOsobaViewModel>();
                await viewModel.LoadDisciplinyAsync();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditOsobaWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public async Task ShowEditOsobaWindow(OsobaDTO osoba, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditOsobaViewModel>();
                await viewModel.LoadDisciplinyAsync();

                viewModel.SetOsoba(osoba);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditOsobaWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        #endregion

        #region Treninky

        public async Task<UserControl> ShowTreninkyWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<TreninkyViewModel>();
                await viewModel.InitializeAsync();

                var view = new TreninkyViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddTreninkWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTreninkViewModel>();
                await viewModel.LoadTreneriAsync();
                await viewModel.LoadDisciplinyAsync();
                await viewModel.LoadTypyAsync();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTreninkWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public async Task ShowEditTreninkWindow(TreninkDTO vybranyTrenink, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTreninkViewModel>();
                await viewModel.LoadTreneriAsync();
                await viewModel.LoadDisciplinyAsync();
                await viewModel.LoadTypyAsync();

                viewModel.SetTrenink(vybranyTrenink);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTreninkWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        #endregion

        #region Tymy

        public async Task<UserControl> ShowTymyWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<TymyViewModel>();
                await viewModel.LoadTymyAsync();

                var view = new TymyViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowEditTymWindow(TymDTO vybranyTym, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTymyViewModel>();
                await viewModel.LoadTreneriAsync();
                await viewModel.LoadDisciplinyAsync();
                await viewModel.LoadSponzoriAsync();

                viewModel.SetTym(vybranyTym);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTymyWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowAddTymWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTymyViewModel>();
                await viewModel.LoadTreneriAsync();
                await viewModel.LoadDisciplinyAsync();
                await viewModel.LoadSponzoriAsync();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTymyWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Souteze

        public async Task<UserControl> ShowSoutezeWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<SoutezeViewModel>();
                await viewModel.InitializeAsync();

                var view = new SoutezeViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddSoutezWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditSoutezViewModel>();
                await viewModel.LoadDisciplinyAsync();
                await viewModel.LoadCenyAsync();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditSoutezWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public async Task ShowEditSoutezWindow(SoutezDTO soutez, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditSoutezViewModel>();
                await viewModel.LoadDisciplinyAsync();
                await viewModel.LoadCenyAsync();

                viewModel.SetSoutez(soutez);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditSoutezWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        #endregion

        #region Vysledky

        public async Task ShowVysledkySoutezeWindow(SoutezDTO soutez)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<VysledkySouteziViewModel>();
                if (await viewModel.LoadAsync(soutez) == true)
                {
                    var window = scope.ServiceProvider.GetRequiredService<VysledkySouteziWindow>();
                    window.DataContext = viewModel;

                    window.Closed += (s, e) => scope.Dispose();
                    window.Show();
                }
                else
                {
                    Debug.WriteLine($"[NavigationService: ShowVysledkySoutezeWindow] VysledkySouteziWindow: false");
                    scope.Dispose();
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
            }
        }

        public async Task ShowAddVysledekWindow(SoutezDTO soutez)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekSouteziViewModel>();
                await viewModel.LoadTymy();
                viewModel.SetSoutez(soutez); 

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekSouteziWindow>();
                window.DataContext = viewModel;

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditVysledekWindow(VysledekSoutezeDTO vysledek, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekSouteziViewModel>();
                await viewModel.LoadTymy();
                viewModel.SetVysledek(vysledek);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekSouteziWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Zapasy

        public async Task<UserControl> ShowZapasyWindow()
        {
            var scope = App.ServiceProvider.CreateScope();

            var vm = scope.ServiceProvider.GetRequiredService<ZapasyViewModel>();

            await vm.LoadZapasyAsync();


            var view = new ZapasyViews
            {
                DataContext = vm
            };
            return view;
        }

        public async Task ShowZapasyWindow(ZapasyLoadMode mode, int filterId)
        {
            var scope = App.ServiceProvider.CreateScope();

            var vm = scope.ServiceProvider.GetRequiredService<ZapasyViewModel>();

            switch (mode)
            {
                case ZapasyLoadMode.Tym:
                    vm.SetZapasyTymu(filterId);
                    break;

                case ZapasyLoadMode.Soutez:
                    vm.SetSoutezniZapasy(filterId);
                    break;
            }

            await vm.LoadZapasyAsync();

            var window = scope.ServiceProvider.GetRequiredService<ZapasyWindow>();
            window.DataContext = vm;
            window.Closed += (_, __) => scope.Dispose();
            window.Show();
        }

        public async Task<UserControl> ShowZapasyTymuWindow(int tymId)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<ZapasyViewModel>();

                viewModel.SetZapasyTymu(tymId);
                await viewModel.LoadZapasyAsync();

                var view = new ZapasyViews
                {
                    DataContext = viewModel
                };
                SetCurrentView(view);
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowSoutezniZapasyWindow(int tymId)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<ZapasyViewModel>();

                viewModel.SetSoutezniZapasy(tymId);
                await viewModel.LoadZapasyAsync();

                var view = new ZapasyViews
                {
                    DataContext = viewModel
                };
                SetCurrentView(view);
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public async Task ShowAddZapasWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditZapasViewModel>();
                await viewModel.LoadTymyAsync();
                await viewModel.LoadSoutezeAsync();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditZapasWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditZapasWindow(ZapasDTO zapas, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditZapasViewModel>();
                await viewModel.LoadTymyAsync();
                await viewModel.LoadSoutezeAsync();

                viewModel.SetZapas(zapas);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditZapasWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Treneri

        public async Task<UserControl> ShowTreneriWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<TreneriViewModel>();
                await viewModel.LoadTreneriAsync();

                var view = new TreneriViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddTrenerWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTrenerViewModel>();
                await viewModel.LoadOsobyAsync();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTrenerWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditTrenerWindow(TrenerDTO trener, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTrenerViewModel>();
                await viewModel.LoadOsobyAsync();

                viewModel.SetTrener(trener);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTrenerWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Typy treninku

        public async Task<UserControl> ShowTypyTreninkuWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<TypyTreninkuViewModel>();
                await viewModel.LoadTypyAsync();

                var view = new TypyTreninkuViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddTypTreninkuWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTypTreninkuViewModel>();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTypTreninkuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditTypTreninkuWindow(TypTreninku typTreninku, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTypTreninkuViewModel>();

                viewModel.SetTyp(typTreninku);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTypTreninkuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Ceny

        public async Task<UserControl> ShowCenyWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();
                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<CenyViewModel>();
                await viewModel.LoadAsync();

                var view = new CenyViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddCenaWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditCenaViewModel>();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditCenaWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditCenaWindow(Cena cena, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditCenaViewModel>();

                viewModel.SetCena(cena);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditCenaWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Discipliny

        public async Task<UserControl> ShowDisciplinyWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<SportovniDisciplinyViewModel>();
                await viewModel.LoadDisciplinyAsync();

                var view = new SportovniDisciplinyViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddDisciplinaWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditSportovniDisciplinaViewModel>();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditSportovniDisciplinaWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditDisciplinaWindow(SportovniDisciplinaDTO sportovniDisciplina, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditSportovniDisciplinaViewModel>();

                viewModel.SetDisciplina(sportovniDisciplina);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditSportovniDisciplinaWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Sponzori

        public async Task<UserControl> ShowSponzoriWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<SponzoriViewModel>();
                await viewModel.LoadSponzoriAsync();

                var view = new SponzoriViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddSponzorWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditSponzorViewModel>();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditSponzorWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditSponzorWindow(SponzorDTO sponzor, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                //var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>() as OracleUnitOfWork;
                //await uow.InitializeAsync();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditSponzorViewModel>();

                viewModel.SetSponzor(sponzor);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditSponzorWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Clenove Klubu

        public async Task<UserControl> ShowClenoveKlubuWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<ClenoveKlubuViewModel>();
                await viewModel.LoadClenoveAsync();
                await viewModel.LoadTymyAsync();

                var view = new ClenoveKlubuViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowClenoveKlubuForTreninkWindow(int id)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<ClenoveKlubuViewModel>();
                viewModel.SetId(id);
                await viewModel.LoadClenoveProTrenink();
                await viewModel.LoadTymyAsync();

                var view = new ClenoveKlubuViews
                {
                    DataContext = viewModel
                };
                SetCurrentView(view);
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public async Task ShowClenoveKlubuZTymuWindow(int idTymu)
        {
            Debug.WriteLine($"[ShowClenoveKlubuZTymuWindow] tym id: {idTymu}");
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<ClenoveKlubuViewModel>();
                viewModel.SetId(idTymu);
                await viewModel.LoadClenoveZTymu();
                await viewModel.LoadTymyAsync();

                var view = new ClenoveKlubuViews
                {
                    DataContext = viewModel
                };
                SetCurrentView(view);
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
        }

        public async Task ShowAddClenKlubuWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditClenKlubuViewModel>();
                await viewModel.LoadOsobyAsync();
                await viewModel.LoadTymyAsync();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditClenKlubuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditClenKlubuWindow(ClenKlubuDTO clenKlubu, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditClenKlubuViewModel>();
                await viewModel.LoadOsobyAsync();
                await viewModel.LoadTymyAsync();

                viewModel.SetClen(clenKlubu);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditClenKlubuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowAddClenKlubuDoTymuWindow(int tymId, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddClenaKlubuDoTymuViewModel>();
                await viewModel.LoadClenoveKlubu();

                viewModel.SetId(tymId);

                var window = scope.ServiceProvider.GetRequiredService<AddClenaKlubuDoTymuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Treninky Clenu Klubu

        public async Task ShowTreninkyClenaKlubuWindow(ClenKlubuDTO clenKlubu)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<TreninkyClenaKlubuViewModel>();
                await viewModel.LoadAsync(clenKlubu);

                var window = scope.ServiceProvider.GetRequiredService<TreninkyClenaKlubuWindow>();
                window.DataContext = viewModel;

                window.Closed += (s, e) => scope.Dispose();
                window.Show();
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
            }
        }

        public async Task ShowAddTreninkClenaKlubuWindow(int clenKlubuId, int treninkId)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditTreninkClenaKlubuViewModel>();
                viewModel.SetId(clenKlubuId, treninkId);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditTreninkClenaKlubuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowAddTreninkProClenaKlubuWindow(int treninkId)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddTreninkProClenaKlubuViewModel>();
                await viewModel.LoadClenoveKlubu();
                viewModel.SetId(treninkId);

                var window = scope.ServiceProvider.GetRequiredService<AddTreninkProClenaKlubuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Vysledky Zapasu

        public async Task<UserControl> ShowVysledkyZapasuWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<VysledkyZapasuViewModel>();

                var view = new VysledkyZapasuViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
            }
            return null;
        }

        public async Task ShowVysledekZapasuWindow(ZapasDTO zapas)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<VysledkyZapasuViewModel>();

                if (await viewModel.LoadVysledekAsync(zapas))
                {
                    var window = scope.ServiceProvider.GetRequiredService<VysledkyZapasuWindow>();
                    window.DataContext = viewModel;

                    window.Closed += (s, e) => scope.Dispose();
                    window.Show();
                }
                else
                {
                    scope.Dispose();
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
            }
        }

        public async Task ShowAddVysledekZapasuWindow(ZapasDTO zapas)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekZapasuViewModel>();
                viewModel.SetZapas(zapas);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekZapasuWindow>();
                window.DataContext = viewModel;

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditVysledekZapasuWindow(VysledekZapasu vysledekZapasu, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekZapasuViewModel>();
                viewModel.SetVysledek(vysledekZapasu);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditVysledekZapasuWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        #region Uzivatele

        public async Task<UserControl> ShowUzivateleWindow()
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<UzivateleViewModel>();
                await viewModel.Load();

                var view = new UzivateleViews
                {
                    DataContext = viewModel
                };
                return view;
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.StackTrace);
            }
            return null;
        }

        public async Task ShowAddUzivateleWindow(Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditUzivateleViewModel>();
                await viewModel.LoadOsoby();

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditUzivateleWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        public async Task ShowEditUzivateleWindow(Uzivatel uzivatel, Func<Task> onClosed)
        {
            try
            {
                var scope = App.ServiceProvider.CreateScope();

                var viewModel = scope.ServiceProvider.GetRequiredService<AddOrEditUzivateleViewModel>();
                await viewModel.LoadOsoby();
                viewModel.SetUzivatel(uzivatel);

                var window = scope.ServiceProvider.GetRequiredService<AddOrEditUzivateleWindow>();
                window.DataContext = viewModel;

                window.Closed += async (s, e) =>
                {
                    scope.Dispose();
                    if (onClosed != null)
                    {
                        await onClosed();
                    }
                };

                window.Show();
            }
            catch (OracleException ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowMessage(ex.Message);
                Clipboard.SetText(ex.Message);
            }
        }

        #endregion

        private void SetCurrentView(object view)
        {
            var scope = App.ServiceProvider.CreateScope();

            var viewModel = App.ServiceProvider.GetRequiredService<MainViewModel>();
            viewModel.CurrentView = view;

            scope.Dispose();
        }
    }
}
