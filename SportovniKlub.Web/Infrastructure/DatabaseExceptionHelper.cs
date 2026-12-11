using System.Net.Sockets;
using Oracle.ManagedDataAccess.Client;

namespace SportovniKlub.Web.Infrastructure
{
    public static class DatabaseExceptionHelper
    {
        private static readonly HashSet<int> ConnectionErrorNumbers = new()
        {
            1017,  // invalid username/password
            1034,  // ORACLE not available
            1089,  // immediate shutdown in progress
            3113,  // end-of-file on communication channel
            3114,  // not connected to ORACLE
            3135,  // connection lost contact
            12154, // TNS:could not resolve the connect identifier
            12170, // TNS:Connect timeout occurred
            12505, // TNS:listener does not currently know of SID
            12514, // TNS:listener does not currently know of service
            12541, // TNS:no listener
            12543, // TNS:destination host unreachable
            12545, // Connect failed because target host or object does not exist
            12571, // TNS:packet writer failure
            28547  // connection to server failed
        };

        public static bool IsConnectionError(Exception ex)
        {
            var current = ex;
            while (current != null)
            {
                if (current is TimeoutException or SocketException)
                {
                    return true;
                }
                if (current is OracleException oraEx && ConnectionErrorNumbers.Contains(oraEx.Number))
                {
                    return true;
                }
                current = current.InnerException;
            }
            return false;
        }

        public static string GetUserFriendlyMessage(Exception ex)
        {
            if (ex is InvalidOperationException && ex.Message.Contains("konfigurace databáze", StringComparison.OrdinalIgnoreCase))
            {
                return ex.Message;
            }

            if (IsConnectionError(ex))
            {
                return "Databáze není dostupná. Zkontrolujte prosím připojení k univerzitní síti (VPN) a nastavení připojení k Oracle serveru.";
            }

            if (ex is OracleException oraEx)
            {
                if (oraEx.Number >= 20000 && oraEx.Number <= 20999)
                {
                    return oraEx.Message.Split('\n')[0];
                }
                return $"Chyba databáze (ORA-{oraEx.Number:D5}). Zkontrolujte prosím zadané údaje.";
            }

            return $"Došlo k neočekávané chybě: {ex.Message}";
        }
    }
}
