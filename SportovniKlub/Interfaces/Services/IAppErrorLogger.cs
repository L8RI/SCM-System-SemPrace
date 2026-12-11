using System;
using System.Collections.Generic;

namespace SportovniKlub.Interfaces.Services
{
    public class ErrorLogEntry
    {
        public DateTime Timestamp { get; set; }
        public string User { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public interface IAppErrorLogger
    {
        void LogError(string? user, string operation, Exception ex);
        List<ErrorLogEntry> GetLogs();
    }
}
