using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class SponzoriRepository
    {
        private readonly IUnitOfWork _uow;

        public SponzoriRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Sponzor>> GetAllSponzori()
        {
            var sponzori = new List<Sponzor>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM SPONZORI";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                sponzori.Add(new Sponzor(
                    reader.GetInt32(reader.GetOrdinal("SPONZOR_ID")),
                    reader.GetString(reader.GetOrdinal("NAZEV"))
                ));
            }

            return sponzori;
        }

        public async Task AddSponzor(Sponzor sponzor)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_SPONZOR";

            command.Parameters.Add("p_nazev", sponzor.Nazev);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task UpdateSponzor(Sponzor sponzor)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_SPONZOR";

            command.Parameters.Add("p_sponzor_id", sponzor.SponzorId);
            command.Parameters.Add("p_nazev", sponzor.Nazev);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task DeleteSponzor(int sponzorId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_SPONZOR";

            command.Parameters.Add("p_sponzor_id", sponzorId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
