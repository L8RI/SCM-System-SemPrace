using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class SportovniDisciplinyRepository
    {
        private readonly IUnitOfWork _uow;

        public SportovniDisciplinyRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SportovniDisciplina> GetByIdAsync(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT SPORTOVNI_DISCIPLINA_ID, NAZEV FROM SPORTOVNI_DISCIPLINY WHERE SPORTOVNI_DISCIPLINA_ID = :id";
            command.Parameters.Add("id", id);

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            if (await reader.ReadAsync().ConfigureAwait(false))
            {
                return new SportovniDisciplina(
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID")),
                    reader.GetString(reader.GetOrdinal("NAZEV"))
                );
            }

            return null;
        }

        public async Task<List<SportovniDisciplina>> GetAllDisciplineAsync()
        {
            var disciplines = new List<SportovniDisciplina>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT SPORTOVNI_DISCIPLINA_ID, NAZEV FROM SPORTOVNI_DISCIPLINY";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                disciplines.Add(new SportovniDisciplina(
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID")),
                    reader.GetString(reader.GetOrdinal("NAZEV"))
                ));
            }

            return disciplines;
        }

        public async Task AddAsync(SportovniDisciplina disciplina)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_SPORTOVNI_DISCIPLINA";

            command.Parameters.Add("p_nazev", disciplina.Nazev);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task UpdateAsync(SportovniDisciplina disciplina)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_SPORTOVNI_DISCIPLINA";

            command.Parameters.Add("p_id", disciplina.SportovniDisciplinaId);
            command.Parameters.Add("p_nazev", disciplina.Nazev);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task DeleteAsync(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_SPORTOVNI_DISCIPLINA";

            command.Parameters.Add("p_id", id);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
