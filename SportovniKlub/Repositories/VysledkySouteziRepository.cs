using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class VysledkySouteziRepository
    {
        private readonly IUnitOfWork _uow;

        public VysledkySouteziRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<VysledekSouteze>> GetAll()
        {
            var vysledky = new List<VysledekSouteze>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT SOUTEZ_ID, TYM_ID, MISTO FROM VYSLEDKY_SOUTEZI";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                vysledky.Add(new VysledekSouteze(
                    reader.GetInt32(reader.GetOrdinal("SOUTEZ_ID")),
                    reader.GetInt32(reader.GetOrdinal("TYM_ID")),
                    reader.GetInt32(reader.GetOrdinal("MISTO"))
                ));
            }

            return vysledky;
        }

        public async Task<List<VysledekSouteze>> GetVysledkySouteze(int soutezId)
        {
            var vysledky = new List<VysledekSouteze>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "GETVYSLEDKYSOUTEZI";

            command.Parameters.Add("p_soutez_id", OracleDbType.Int32).Value = soutezId;
            command.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                int soutez = reader.GetInt32(reader.GetOrdinal("SOUTEZ_ID"));
                int tym = reader.GetInt32(reader.GetOrdinal("TYM_ID"));
                int misto = reader.GetInt32(reader.GetOrdinal("MISTO"));

                vysledky.Add(new VysledekSouteze(soutez, tym, misto));

                Debug.WriteLine(
                    $"[VysledkySouteziRepository] SoutezId={soutez}, TymId={tym}, Misto={misto}"
                );
            }

            return vysledky;
        }

        public async Task Add(VysledekSouteze vysledek)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "INSERT_VYSLEDEK_SOUTEZE";

            command.Parameters.Add("p_soutez_id", vysledek.SoutezId);
            command.Parameters.Add("p_tym_id", vysledek.TymId);
            command.Parameters.Add("p_misto", vysledek.Misto);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Update(VysledekSouteze vysledek)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "UPDATE_VYSLEDEK_SOUTEZE";

            command.Parameters.Add("p_soutez_id", vysledek.SoutezId);
            command.Parameters.Add("p_tym_id", vysledek.TymId);
            command.Parameters.Add("p_misto", vysledek.Misto);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Delete(int soutezId, int tymId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "DELETE_VYSLEDEK_SOUTEZE";

            command.Parameters.Add("p_soutez_id", soutezId);
            command.Parameters.Add("p_tym_id", tymId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
