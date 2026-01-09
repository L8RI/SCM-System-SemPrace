using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class TreninkyRepository
    {
        private readonly IUnitOfWork _uow;

        public TreninkyRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Trenink>> ShowTreninkyAsync()
        {
            var treninky = new List<Trenink>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM TRENINKY";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                treninky.Add(new Trenink(
                    reader.GetInt32(reader.GetOrdinal("TRENINK_ID")),
                    reader.GetInt32(reader.GetOrdinal("TRENER_ID")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID")),
                    reader.GetInt32(reader.GetOrdinal("TYP_TRENINKU_ID"))
                ));
            }

            return treninky;
        }

        public async Task<List<Trenink>> ShowTreninkyAsync(int? id)
        {
            var treninky = new List<Trenink>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            //fix
            command.CommandText = "SELECT * FROM TRENINKY WHERE TRENER_ID = :id";

            command.Parameters.Add("id", id);

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                treninky.Add(new Trenink(
                    reader.GetInt32(reader.GetOrdinal("TRENINK_ID")),
                    reader.GetInt32(reader.GetOrdinal("TRENER_ID")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID")),
                    reader.GetInt32(reader.GetOrdinal("TYP_TRENINKU_ID"))
                ));
            }

            return treninky;
        }

        public async Task<List<Trenink>> GetTreninkyForTrenerAsync(int trenerId)
        {
            var treninky = new List<Trenink>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "GetTreninkyForTrener";

            command.Parameters.Add("p_trener_id", OracleDbType.Int32).Value = trenerId;
            command.Parameters.Add("p_cursor", OracleDbType.RefCursor)
                   .Direction = ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                treninky.Add(new Trenink(
                    reader.GetInt32(reader.GetOrdinal("TRENINK_ID")),
                    reader.GetInt32(reader.GetOrdinal("TRENER_ID")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID")),
                    reader.GetInt32(reader.GetOrdinal("TYP_TRENINKU_ID"))
                ));
            }

            return treninky;
        }

        public async Task<List<Trenink>> GetTreninkyForClenKlubuAsync(int clenKlubuId)
        {
            var treninky = new List<Trenink>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "GetTreninkyForClen";

            command.Parameters.Add("p_clen_id", OracleDbType.Int32).Value = clenKlubuId;
            command.Parameters.Add("p_cursor", OracleDbType.RefCursor)
                   .Direction = ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                treninky.Add(new Trenink(
                    reader.GetInt32(reader.GetOrdinal("TRENINK_ID")),
                    reader.GetInt32(reader.GetOrdinal("TRENER_ID")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID")),
                    reader.GetInt32(reader.GetOrdinal("TYP_TRENINKU_ID"))
                ));
            }

            return treninky;
        }

        public async Task AddTrenink(Trenink trenink)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_TRENINK";

            command.Parameters.Add("p_trener_id", trenink.TrenerID);
            command.Parameters.Add("p_datum", trenink.Datum);
            command.Parameters.Add("p_disciplina_id", trenink.SportDisciplinaId);
            command.Parameters.Add("p_typ_treninku_id", trenink.TypTreninkuID);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task UpdateTrenink(Trenink trenink)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_TRENINK";

            command.Parameters.Add("p_trenink_id", trenink.TreninkID);
            command.Parameters.Add("p_trener_id", trenink.TrenerID);
            command.Parameters.Add("p_datum", trenink.Datum);
            command.Parameters.Add("p_disciplina_id", trenink.SportDisciplinaId);
            command.Parameters.Add("p_typ_treninku_id", trenink.TypTreninkuID);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task DeleteTrenink(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_TRENINK";

            command.Parameters.Add("p_trenink_id", id);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
