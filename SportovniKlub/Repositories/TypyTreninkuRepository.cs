using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class TypyTreninkuRepository
    {
        private readonly IUnitOfWork _uow;

        public TypyTreninkuRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<TypTreninku>> GetAll()
        {
            var treninky = new List<TypTreninku>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT TYP_TRENINKU_ID, NAZEV FROM TYPY_TRENINKU";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync())
            {
                treninky.Add(new TypTreninku(
                    reader.GetInt32(reader.GetOrdinal("TYP_TRENINKU_ID")),
                    reader.GetString(reader.GetOrdinal("NAZEV"))
                ));
            }

            return treninky;
        }

        public async Task Add(TypTreninku typ)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "INSERT_TYP_TRENINKU";

            command.Parameters.Add("p_nazev", typ.Nazev);

            await command.ExecuteNonQueryAsync();
        }

        public async Task Update(TypTreninku typ)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "UPDATE_TYP_TRENINKU";

            command.Parameters.Add("p_id", typ.Id);
            command.Parameters.Add("p_nazev", typ.Nazev);

            await command.ExecuteNonQueryAsync();
        }

        public async Task Delete(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "DELETE_TYP_TRENINKU";

            command.Parameters.Add("p_id", id);

            await command.ExecuteNonQueryAsync();
        }
    }
}
