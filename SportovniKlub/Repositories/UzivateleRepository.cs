using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class UzivateleRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public UzivateleRepository(IUnitOfWork unitOfWork) 
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<char?> GetTypOsobyFromUzivatelId(int uzivatelId)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();

            command.CommandText = @"
            SELECT o.TYPOSOBY
            FROM UZIVATELE u
            JOIN OSOBY o ON u.OSOBA_ID = o.OSOBA_ID
            WHERE u.UZIVATEL_ID = :id";

            command.Parameters.Add(new OracleParameter("id", uzivatelId));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            if (await reader.ReadAsync().ConfigureAwait(false))
            {
                return reader.GetString(0)[0];
            }

            return null; 
        }

        public async Task CreateUzivatele(string login, string hash, string salt)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_unitOfWork.Transaction;

            command.CommandText = @"
        INSERT INTO UZIVATELE
            (PRIHLASOVACI_JMENO, HASHOVANE_HESLO, SALT_HESLO, ROLE)
        VALUES
            (:login, :hash, :salt, 'NEOVERENY')";

            command.Parameters.Add(new OracleParameter("login", login));
            command.Parameters.Add(new OracleParameter("hash", hash));
            command.Parameters.Add(new OracleParameter("salt", salt));

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task CreateUzivatele(string login, string hash, string salt, string role, int osobaId)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_unitOfWork.Transaction;

            command.CommandText = @"
        INSERT INTO UZIVATELE
            (PRIHLASOVACI_JMENO, HASHOVANE_HESLO, SALT_HESLO, ROLE, OSOBA_ID)
        VALUES
            (:login, :hash, :salt, :role, :osobaId)";

            command.Parameters.Add(new OracleParameter("login", login));
            command.Parameters.Add(new OracleParameter("hash", hash));
            command.Parameters.Add(new OracleParameter("salt", salt));
            command.Parameters.Add("role", OracleDbType.Varchar2).Value = role;
            command.Parameters.Add(new OracleParameter("osobaId", osobaId));

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task<List<Uzivatel>> GetAll()
        {
            List<Uzivatel> list = new List<Uzivatel>();

            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM UZIVATELE";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                int id = reader.GetInt32(reader.GetOrdinal("UZIVATEL_ID"));
                string prihlasovaciJmeno = reader.GetString(reader.GetOrdinal("PRIHLASOVACI_JMENO"));
                string hashovaneHeslo = reader.GetString(reader.GetOrdinal("HASHOVANE_HESLO"));
                string saltHeslo = reader.GetString(reader.GetOrdinal("SALT_HESLO"));

                string roleStr = reader.GetString(reader.GetOrdinal("ROLE"));
                Enum.TryParse(roleStr, out Role role);

                int? osobaId = reader.IsDBNull(reader.GetOrdinal("OSOBA_ID"))
                    ? (int?)null
                    : reader.GetInt32(reader.GetOrdinal("OSOBA_ID"));

                list.Add(new Uzivatel(
                    id,
                    prihlasovaciJmeno,
                    hashovaneHeslo,
                    saltHeslo,
                    role,
                    osobaId
                ));
            }

            return list;
        }

        public async Task<string> GetLogin(int id)
        {
            string login = "";

            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();

            command.CommandText = "SELECT PRIHLASOVACI_JMENO FROM UZIVATELE WHERE UZIVATEL_ID = :id";

            command.Parameters.Add(new OracleParameter("id", id));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                login = reader.GetString(reader.GetOrdinal("PRIHLASOVACI_JMENO"));
            }

            return login;
        }

        public async Task<string> GetHeslo(int id) 
        {
            string heslo = "";

            using var command = (OracleCommand) _unitOfWork.Connection.CreateCommand();
            command.CommandText = "SELECT HASHOVANE_HESLO FROM UZIVATELE WHERE UZIVATEL_ID = :id";

            command.Parameters.Add(new OracleParameter("id", id));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                heslo = reader.GetString(reader.GetOrdinal("HASHOVANE_HESLO"));
            }

            return heslo;
        }

        public async Task<int> GetIdByLogin(string login)
        {
            int id = -1;

            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.CommandText = "SELECT UZIVATEL_ID FROM UZIVATELE WHERE PRIHLASOVACI_JMENO = :login";

            command.Parameters.Add(new OracleParameter("login", login));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                id = reader.GetInt32(reader.GetOrdinal("UZIVATEL_ID"));
            }

            return id;
        }

        public async Task<PasswordDataDTO> GetPasswordDataByLogin(string login)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.CommandText = @"
            SELECT HASHOVANE_HESLO, SALT_HESLO
            FROM UZIVATELE
            WHERE PRIHLASOVACI_JMENO = :login";

            command.Parameters.Add(new OracleParameter("login", login));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            if (await reader.ReadAsync().ConfigureAwait(false))
            {
                return new PasswordDataDTO
                {
                    Hash = reader.GetString(reader.GetOrdinal("HASHOVANE_HESLO")),
                    Salt = reader.GetString(reader.GetOrdinal("SALT_HESLO"))
                };
            }

            return null;
        }

        public async Task AddUzivatele(Uzivatel uzivatel)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_unitOfWork.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "ADD_UZIVATEL";

            command.Parameters.Add("p_login", OracleDbType.Varchar2).Value = uzivatel.PrihlasovaciJmeno;
            command.Parameters.Add("p_hash", OracleDbType.Varchar2).Value = uzivatel.HashovaneHeslo;
            command.Parameters.Add("p_salt", OracleDbType.Varchar2).Value = uzivatel.SaltHeslo;
            command.Parameters.Add("p_role", OracleDbType.Varchar2).Value = uzivatel.Role.ToString();

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task UpdateUzivatele(Uzivatel uzivatel)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_unitOfWork.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_UZIVATEL";

            command.Parameters.Add("p_id", OracleDbType.Int32).Value = uzivatel.Id;
            command.Parameters.Add("p_login", OracleDbType.Varchar2).Value = uzivatel.PrihlasovaciJmeno;
            command.Parameters.Add("p_hash", OracleDbType.Varchar2).Value = uzivatel.HashovaneHeslo;
            command.Parameters.Add("p_salt", OracleDbType.Varchar2).Value = uzivatel.SaltHeslo;
            command.Parameters.Add("p_role", OracleDbType.Varchar2).Value = uzivatel.Role.ToString();
            command.Parameters.Add("p_osoba_id", OracleDbType.Int32).Value = (object?)uzivatel.OsobaId ?? DBNull.Value;


            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task DeleteUzivatele(int id)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_unitOfWork.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_UZIVATEL";

            command.Parameters.Add("p_id", OracleDbType.Int32).Value = id;

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }


        public async Task<Uzivatel> GetUzivatelByLogin(string login)
        {
            using var command = (OracleCommand)_unitOfWork.Connection.CreateCommand();
            command.CommandText = @"
            SELECT UZIVATEL_ID, PRIHLASOVACI_JMENO, HASHOVANE_HESLO, SALT_HESLO, ROLE, OSOBA_ID
            FROM UZIVATELE
            WHERE PRIHLASOVACI_JMENO = :login";

            command.Parameters.Add(new OracleParameter("login", login));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            if (await reader.ReadAsync().ConfigureAwait(false))
            {
                return new Uzivatel
                (
                    reader.GetInt32(reader.GetOrdinal("UZIVATEL_ID")),
                    reader.GetString(reader.GetOrdinal("PRIHLASOVACI_JMENO")),
                    reader.GetString(reader.GetOrdinal("HASHOVANE_HESLO")),
                    reader.GetString(reader.GetOrdinal("SALT_HESLO")),
                    Enum.TryParse(reader.GetString(reader.GetOrdinal("ROLE")), out Role r) ? r : Role.NEOVERENY,
                    reader.IsDBNull(reader.GetOrdinal("OSOBA_ID")) ? null : reader.GetInt32(reader.GetOrdinal("OSOBA_ID"))
                );
            }

            return null;
        }

    }
}
