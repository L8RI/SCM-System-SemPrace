using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class VysledkyZapasuRepository
    {
        private readonly IUnitOfWork _uow;

        public VysledkyZapasuRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<VysledekZapasu>> GetAllVysledkyZapasu()
        {
            var vysledkyZapasu = new List<VysledekZapasu>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM VYSLEDKY_ZAPASU";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                int id = reader.GetInt32(reader.GetOrdinal("ZAPAS_ID"));
                Enum.TryParse(reader.GetString(reader.GetOrdinal("KONECNY_VYSLEDEK")), out KonecnyVysledek kVysledek);
                string skoreTym1 = reader.IsDBNull(reader.GetOrdinal("SKORE_TYM1")) ? "0" : reader.GetString(reader.GetOrdinal("SKORE_TYM1"));
                string skoreTym2 = reader.IsDBNull(reader.GetOrdinal("SKORE_TYM2")) ? "0" : reader.GetString(reader.GetOrdinal("SKORE_TYM2"));

                vysledkyZapasu.Add(new VysledekZapasu(id, kVysledek, skoreTym1, skoreTym2));
                Debug.WriteLine($"[VysledkyZapasuRepository] Id: {id}, Vysledek: {kVysledek}, Tym1: {skoreTym1}, Tym2: {skoreTym2}");
            }

            return vysledkyZapasu;
        }

        public async Task<VysledekZapasu> GetVysledekZapasu(int zapasId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM VYSLEDKY_ZAPASU WHERE ZAPAS_ID = :zapasId";
            command.Parameters.Add("zapasId", zapasId);

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            if (await reader.ReadAsync().ConfigureAwait(false))
            {
                int id = reader.GetInt32(reader.GetOrdinal("ZAPAS_ID"));
                Enum.TryParse(reader.GetString(reader.GetOrdinal("KONECNY_VYSLEDEK")), out KonecnyVysledek kVysledek);
                string skoreTym1 = reader.IsDBNull(reader.GetOrdinal("SKORE_TYM1")) ? "0" : reader.GetString(reader.GetOrdinal("SKORE_TYM1"));
                string skoreTym2 = reader.IsDBNull(reader.GetOrdinal("SKORE_TYM2")) ? "0" : reader.GetString(reader.GetOrdinal("SKORE_TYM2"));

                return new VysledekZapasu(id, kVysledek, skoreTym1, skoreTym2);
            }

            return null;
        }

        public async Task Add(VysledekZapasu vysledek)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "INSERT_VYSLEDEK_ZAPASU";

            command.Parameters.Add("p_zapas_id", vysledek.Id);
            command.Parameters.Add("p_konecny_vysledek", vysledek.KonecnyVysledek.ToString());
            command.Parameters.Add("p_skore_tym1", (object?)vysledek.SkoreTym1 ?? DBNull.Value);
            command.Parameters.Add("p_skore_tym2", (object?)vysledek.SkoreTym2 ?? DBNull.Value);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Update(VysledekZapasu vysledek)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "UPDATE_VYSLEDEK_ZAPASU";

            command.Parameters.Add("p_zapas_id", vysledek.Id);
            command.Parameters.Add("p_konecny_vysledek", vysledek.KonecnyVysledek.ToString());
            command.Parameters.Add("p_skore_tym1", (object?)vysledek.SkoreTym1 ?? DBNull.Value);
            command.Parameters.Add("p_skore_tym2", (object?)vysledek.SkoreTym2 ?? DBNull.Value);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Delete(int zapasId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "DELETE_VYSLEDEK_ZAPASU";

            command.Parameters.Add("p_zapas_id", zapasId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
