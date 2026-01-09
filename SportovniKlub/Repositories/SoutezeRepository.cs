using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class SoutezeRepository
    {
        private readonly IUnitOfWork _uow;

        public SoutezeRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Soutez>> GetAllSouteze()
        {
            var souteze = new List<Soutez>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM SOUTEZE";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                souteze.Add(new Soutez(
                    reader.GetInt32(reader.GetOrdinal("SOUTEZ_ID")),
                    reader.GetString(reader.GetOrdinal("NAZEV")),
                    reader.GetInt32(reader.GetOrdinal("CENA_ID")),
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"))
                ));
            }

            return souteze;
        }

        public async Task Add(Soutez soutez)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_SOUTEZ";

            command.Parameters.Add("p_nazev", soutez.Nazev);
            command.Parameters.Add("p_cena_id", soutez.CenaId);
            command.Parameters.Add("p_disciplina_id", soutez.SportovniDisciplinaId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Update(Soutez soutez)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_SOUTEZ";

            command.Parameters.Add("p_soutez_id", soutez.Id);
            command.Parameters.Add("p_nazev", soutez.Nazev);
            command.Parameters.Add("p_cena_id", soutez.CenaId);
            command.Parameters.Add("p_disciplina_id", soutez.SportovniDisciplinaId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Delete(int soutezId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_SOUTEZ";

            command.Parameters.Add("p_soutez_id", soutezId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
