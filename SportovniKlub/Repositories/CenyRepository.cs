using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class CenyRepository
    {
        private readonly IUnitOfWork _uow;

        public CenyRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Cena>> GetAllCeny()
        {
            var ceny = new List<Cena>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM CENY";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                var cena = new Cena(
                    reader.GetInt32(reader.GetOrdinal("CENA_ID")),
                    reader.GetDecimal(reader.GetOrdinal("CASTKA")),
                    reader.GetInt32(reader.GetOrdinal("TROFEJ_FLAG")) == 1
                );

                ceny.Add(cena);
            }

            return ceny;
        }

        public async Task Add(Cena cena)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;

            command.CommandText = "ADD_CENA";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.Add(new OracleParameter("p_castka", cena.Castka));
            command.Parameters.Add(new OracleParameter("p_trofej_flag", cena.TrofejFlag ? 1 : 2));

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Update(Cena cena)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;

            command.CommandText = "UPDATE_CENA";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.Add(new OracleParameter("p_id", cena.Id));
            command.Parameters.Add(new OracleParameter("p_castka", cena.Castka));
            command.Parameters.Add(new OracleParameter("p_trofej_flag", cena.TrofejFlag ? 1 : 2));

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Delete(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;

            command.CommandText = "DELETE_CENA";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.Add(new OracleParameter("p_id", id));

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
