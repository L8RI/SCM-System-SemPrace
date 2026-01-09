using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class ZapasyRepository
    {
        private readonly IUnitOfWork _uow;

        public ZapasyRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Zapas>> GetAllZapasy()
        {
            var zapasy = new List<Zapas>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM ZAPASY";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                zapasy.Add(new Zapas(
                    reader.GetInt32(reader.GetOrdinal("ZAPAS_ID")),
                    reader.GetString(reader.GetOrdinal("SOUPER")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.GetInt32(reader.GetOrdinal("TYM_ID")),
                    reader.GetInt32(reader.GetOrdinal("SOUTEZ_ID"))
                ));
            }

            return zapasy;
        }

        public async Task<List<Zapas>> GetZapasyTymu(int tymId)
        {
            var zapasy = new List<Zapas>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "GETZAPASYTYMU";

            command.Parameters.Add("p_tym_id", OracleDbType.Int32).Value = tymId;
            command.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                zapasy.Add(new Zapas(
                    reader.GetInt32(reader.GetOrdinal("ZAPAS_ID")),
                    reader.GetString(reader.GetOrdinal("SOUPER")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.GetInt32(reader.GetOrdinal("TYM_ID")),
                    reader.GetInt32(reader.GetOrdinal("SOUTEZ_ID"))
                ));
            }

            return zapasy;
        }

        public async Task<List<Zapas>> GetSoutezniZapasy(int tymId)
        {
            var zapasy = new List<Zapas>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "GETSOUTEZNIZAPASY";

            command.Parameters.Add("p_tym_id", OracleDbType.Int32).Value = tymId;
            command.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                zapasy.Add(new Zapas(
                    reader.GetInt32(reader.GetOrdinal("ZAPAS_ID")),
                    reader.GetString(reader.GetOrdinal("SOUPER")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.GetInt32(reader.GetOrdinal("TYM_ID")),
                    reader.GetInt32(reader.GetOrdinal("SOUTEZ_ID"))
                ));
            }

            return zapasy;
        }

        public async Task Add(Zapas zapas)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_ZAPAS";

            command.Parameters.Add("p_souper", zapas.Souper);
            command.Parameters.Add("p_datum", zapas.Datum);
            command.Parameters.Add("p_tym_id", zapas.TymId);
            command.Parameters.Add("p_soutez_id", zapas.SoutezId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Update(Zapas zapas)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_ZAPAS";

            command.Parameters.Add("p_id", zapas.ZapasId);
            command.Parameters.Add("p_souper", zapas.Souper);
            command.Parameters.Add("p_datum", zapas.Datum);
            command.Parameters.Add("p_tym_id", zapas.TymId);
            command.Parameters.Add("p_soutez_id", zapas.SoutezId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Delete(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_ZAPAS";

            command.Parameters.Add("p_id", id);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
