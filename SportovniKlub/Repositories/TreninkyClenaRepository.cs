using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class TreninkyClenaRepository
    {
        private readonly IUnitOfWork _uow;

        public TreninkyClenaRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<TreninkClenaKlubu>> GetTreninkyForClenAsync(int clenKlubuId)
        {
            var treninkyClena = new List<TreninkClenaKlubu>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "GetTreninkyForClenKlubu";

            command.Parameters.Add("p_clen_id", OracleDbType.Int32).Value = clenKlubuId;
            command.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                treninkyClena.Add(new TreninkClenaKlubu(
                    reader.GetInt32(reader.GetOrdinal("TRENINK_ID")),
                    reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    reader.GetInt32(reader.GetOrdinal("BODY"))
                ));
            }

            return treninkyClena;
        }

        public async Task<List<TreninkClenaKlubuDTO>> GetTreninkyForClenKlubuViewAsync(int clenKlubuId)
        {
            var treninky = new List<TreninkClenaKlubuDTO>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.Text;
            command.CommandText = @"
                SELECT BODY, TRENER_JMENO, TRENER_PRIJMENI, DATUM_TRENINKU, TYP_TRENINKU
                FROM V_TRENINKY_CLENU_INFO
                WHERE CLEN_KLUBU_ID = :clenId
                ORDER BY DATUM_TRENINKU";

            command.Parameters.Add("clenId", OracleDbType.Int32).Value = clenKlubuId;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                treninky.Add(new TreninkClenaKlubuDTO{
                    Body = reader.GetInt32(reader.GetOrdinal("BODY")),
                    TrenerJmeno = reader.GetString(reader.GetOrdinal("TRENER_JMENO")),
                    TrenerPrijmeni = reader.GetString(reader.GetOrdinal("TRENER_PRIJMENI")),
                    DatumTreninku = reader.GetDateTime(reader.GetOrdinal("DATUM_TRENINKU")),
                    TypTreninku = reader.GetString(reader.GetOrdinal("TYP_TRENINKU"))
                });
            }

            return treninky;
        }

        public async Task AddTreninkClenaAsync(TreninkClenaKlubu treninkClena)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_TRENINK_CLENU";

            command.Parameters.Add("p_trenink_id", treninkClena.TreninkId);
            command.Parameters.Add("p_clen_id", treninkClena.ClenKlubuId);
            command.Parameters.Add("p_body", treninkClena.Body);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task UpdateTreninkClenaAsync(TreninkClenaKlubu treninkClena)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_TRENINK_CLENU";

            command.Parameters.Add("p_trenink_id", treninkClena.TreninkId);
            command.Parameters.Add("p_clen_id", treninkClena.ClenKlubuId);
            command.Parameters.Add("p_body", treninkClena.Body);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task DeleteTreninkClenaAsync(int treninkId, int clenKlubuId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_TRENINK_CLENU";

            command.Parameters.Add("p_trenink_id", treninkId);
            command.Parameters.Add("p_clen_id", clenKlubuId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
