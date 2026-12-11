using System;
using System.Collections.Generic;
using System.IO;

namespace SportovniKlub.Configuration
{
    public static class EnvConnectionStringBuilder
    {
        public static string BuildConnectionString(Func<string, string?>? configLookup = null)
        {
            var envVars = LoadDotEnv();

            string? GetValue(string key)
            {
                var fromConfig = configLookup?.Invoke(key);
                if (!string.IsNullOrWhiteSpace(fromConfig))
                    return fromConfig;

                var fromEnv = Environment.GetEnvironmentVariable(key);
                if (!string.IsNullOrWhiteSpace(fromEnv))
                    return fromEnv;

                return envVars.TryGetValue(key, out var fromFile) && !string.IsNullOrWhiteSpace(fromFile)
                    ? fromFile
                    : null;
            }

            var directConnectionString = GetValue("ORACLE_CONNECTION_STRING");
            if (!string.IsNullOrWhiteSpace(directConnectionString))
            {
                return directConnectionString;
            }

            var user = GetValue("DB_USER");
            var password = GetValue("DB_PASSWORD");
            var host = GetValue("DB_HOST");
            var port = GetValue("DB_PORT") ?? "1521";
            var serviceName = GetValue("DB_SERVICE") ?? GetValue("DB_SERVICE_NAME");
            var sid = GetValue("DB_SID");

            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(host) ||
                (string.IsNullOrWhiteSpace(serviceName) && string.IsNullOrWhiteSpace(sid)))
            {
                throw new InvalidOperationException(
                    "Chybí konfigurace databáze v proměnných prostředí nebo souboru .env (DB_USER, DB_PASSWORD, DB_HOST, DB_PORT, DB_SERVICE).");
            }

            var connectData = !string.IsNullOrWhiteSpace(sid)
                ? $"(SID={sid})"
                : $"(SERVICE_NAME={serviceName})";

            return $"User Id={user};Password={password};" +
                   $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={host})(PORT={port}))(CONNECT_DATA={connectData}));" +
                   $"Connection Timeout=10;";
        }

        private static Dictionary<string, string> LoadDotEnv()
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var envPath = FindDotEnvFile();
            if (envPath == null)
                return result;

            foreach (var rawLine in File.ReadAllLines(envPath))
            {
                var line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                    continue;

                var idx = line.IndexOf('=');
                if (idx <= 0)
                    continue;

                var key = line[..idx].Trim();
                var value = line[(idx + 1)..].Trim();

                if ((value.StartsWith('"') && value.EndsWith('"')) ||
                    (value.StartsWith('\'') && value.EndsWith('\'')))
                {
                    if (value.Length >= 2)
                        value = value[1..^1];
                }

                result[key] = value;
            }

            return result;
        }

        private static string? FindDotEnvFile()
        {
            foreach (var startDir in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                var dir = new DirectoryInfo(startDir);
                for (var i = 0; i < 6 && dir != null; i++)
                {
                    var candidate = Path.Combine(dir.FullName, ".env");
                    if (File.Exists(candidate))
                        return candidate;

                    dir = dir.Parent;
                }
            }

            return null;
        }
    }
}
