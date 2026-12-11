using SportovniKlub.Configuration;

namespace SportovniKlub.Web.Infrastructure
{
    public static class DatabaseConfig
    {
        public static string BuildConnectionString(IConfiguration configuration)
        {
            return EnvConnectionStringBuilder.BuildConnectionString(key => configuration[key]);
        }
    }
}
