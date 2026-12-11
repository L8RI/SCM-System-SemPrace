using SportovniKlub.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SportovniKlub.Services
{
    public class FileAppErrorLogger : IAppErrorLogger
    {
        private readonly string _logFilePath;
        private readonly object _lock = new();

        public FileAppErrorLogger()
        {
            var logDir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logDir);
            _logFilePath = Path.Combine(logDir, "app-errors.log");
        }

        public void LogError(string? user, string operation, Exception ex)
        {
            var entry = new ErrorLogEntry
            {
                Timestamp = DateTime.Now,
                User = string.IsNullOrWhiteSpace(user) ? "Nepřihlášený" : user,
                Operation = operation,
                Message = ex.Message
            };

            var line = JsonSerializer.Serialize(entry);
            lock (_lock)
            {
                File.AppendAllText(_logFilePath, line + Environment.NewLine);
            }
        }

        public List<ErrorLogEntry> GetLogs()
        {
            var result = new List<ErrorLogEntry>();
            lock (_lock)
            {
                if (!File.Exists(_logFilePath))
                    return result;

                foreach (var line in File.ReadAllLines(_logFilePath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    try
                    {
                        var entry = JsonSerializer.Deserialize<ErrorLogEntry>(line);
                        if (entry != null) result.Add(entry);
                    }
                    catch
                    {
                        // Ignore malformed lines
                    }
                }
            }

            return result.OrderByDescending(e => e.Timestamp).ToList();
        }
    }
}
