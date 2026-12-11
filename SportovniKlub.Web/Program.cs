using SportovniKlub;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Mappers;
using SportovniKlub.Repositories;
using SportovniKlub.Services;
using SportovniKlub.Web.Infrastructure;
using SportovniKlub.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ISessionService, WebSessionService>();
builder.Services.AddScoped<IMessageService, WebMessageService>();
builder.Services.AddSingleton<IAppErrorLogger, FileAppErrorLogger>();

builder.Services.AddScoped<IUnitOfWork>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var sessionService = provider.GetRequiredService<ISessionService>();
    var connectionString = DatabaseConfig.BuildConnectionString(config);
    return new OracleUnitOfWork(connectionString, sessionService);
});

#region Repositories
builder.Services.AddScoped<TreninkyRepository>();
builder.Services.AddScoped<TymyRepository>();
builder.Services.AddScoped<SportovniDisciplinyRepository>();
builder.Services.AddScoped<SponzoriRepository>();
builder.Services.AddScoped<TreneriRepository>();
builder.Services.AddScoped<OsobyRepository>();
builder.Services.AddScoped<TypyTreninkuRepository>();
builder.Services.AddScoped<CenyRepository>();
builder.Services.AddScoped<SoutezeRepository>();
builder.Services.AddScoped<ZapasyRepository>();
builder.Services.AddScoped<VysledkyZapasuRepository>();
builder.Services.AddScoped<ClenoveKlubuRepository>();
builder.Services.AddScoped<TreninkyClenaRepository>();
builder.Services.AddScoped<UzivateleRepository>();
builder.Services.AddScoped<VysledkySouteziRepository>();
builder.Services.AddScoped<BinarniObsahRepository>();
builder.Services.AddScoped<HistorieZmenRepository>();
builder.Services.AddScoped<AnalytikaRepository>();
#endregion

#region Mappers
builder.Services.AddScoped<ITreninkyMapper, TreninkyMapper>();
builder.Services.AddScoped<ITymyMapper, TymyMapper>();
builder.Services.AddScoped<IOsobyMapper, OsobyMapper>();
builder.Services.AddScoped<ITreneriMapper, TreneriMapper>();
builder.Services.AddScoped<ISportovniDisciplinyMapper, SportovniDisciplinyMapper>();
builder.Services.AddScoped<ISponzoriMapper, SponzoriMapper>();
builder.Services.AddScoped<ISoutezeMapper, SoutezeMapper>();
builder.Services.AddScoped<IZapasyMapper, ZapasyMapper>();
builder.Services.AddScoped<IClenoveKlubuMapper, ClenoveKlubuMapper>();
#endregion

#region Services
builder.Services.AddScoped<ITreninkyService, TreninkyService>();
builder.Services.AddScoped<ITreneriService, TreneriService>();
builder.Services.AddScoped<ITymyService, TymyService>();
builder.Services.AddScoped<ISportovniDisciplinaService, DisciplinyService>();
builder.Services.AddScoped<IOsobyService, OsobyService>();
builder.Services.AddScoped<ITypyTreninkuService, TypyTreninkuService>();
builder.Services.AddScoped<ISponzoriService, SponzoriService>();
builder.Services.AddScoped<ICenyService, CenyService>();
builder.Services.AddScoped<ISoutezeService, SoutezeService>();
builder.Services.AddScoped<IZapasyService, ZapasyService>();
builder.Services.AddScoped<IVysledkyZapasuService, VysledkyZapasuService>();
builder.Services.AddScoped<IClenoveKlubuService, ClenoveKlubuService>();
builder.Services.AddScoped<ITreninkyClenaService, TreninkyClenaService>();
builder.Services.AddScoped<IUzivateleService, UzivateleService>();
builder.Services.AddScoped<IVysledkySouteziService, VysledkySouteziService>();
builder.Services.AddScoped<IBinarniObsahService, BinarniObsahService>();
builder.Services.AddScoped<IHistorieZmenService, HistorieZmenService>();
builder.Services.AddScoped<IAnalytikaService, AnalytikaService>();
#endregion

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
