using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class HistorieZmenRepository
    {
        private readonly IUnitOfWork _uow;

        public HistorieZmenRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<HistorieZmen>> GetAll()
        {
            var historie = new List<HistorieZmen>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = @"
                SELECT
                    HISTORIE_ZMEN_ID,
                    TABULKA,
                    OPERACE,
                    DATUM,
                    UZIVATEL,
                    STARE_HODNOTY,
                    NOVE_HODNOTY
                FROM HISTORIE_ZMEN
                ORDER BY DATUM DESC";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                historie.Add(new HistorieZmen(
                    reader.GetInt32(reader.GetOrdinal("HISTORIE_ZMEN_ID")),
                    reader.GetString(reader.GetOrdinal("TABULKA")),
                    reader.GetString(reader.GetOrdinal("OPERACE")),

                    reader.IsDBNull(reader.GetOrdinal("DATUM"))
                        ? (DateTime?)null
                        : reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    reader.IsDBNull(reader.GetOrdinal("UZIVATEL"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("UZIVATEL")),
                    reader.IsDBNull(reader.GetOrdinal("STARE_HODNOTY"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("STARE_HODNOTY")),
                    reader.IsDBNull(reader.GetOrdinal("NOVE_HODNOTY"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("NOVE_HODNOTY"))
                ));
            }

            return historie;
        }

        public async Task Add(HistorieZmen zaznam)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;

            command.CommandText = @"
                INSERT INTO HISTORIE_ZMEN
                (TABULKA, OPERACE, DATUM, UZIVATEL, STARE_HODNOTY, NOVE_HODNOTY)
                VALUES
                (:tabulka, :operace, :datum, :uzivatel, :stareHodnoty, :noveHodnoty)";

            command.Parameters.Add(new OracleParameter("tabulka", zaznam.Tabulka));
            command.Parameters.Add(new OracleParameter("operace", zaznam.Operace));
            command.Parameters.Add(new OracleParameter("datum", (object?)zaznam.Datum ?? DBNull.Value));
            command.Parameters.Add(new OracleParameter("uzivatel", (object?)zaznam.Uzivatel ?? DBNull.Value));
            command.Parameters.Add(new OracleParameter("stareHodnoty", (object?)zaznam.StareHodnoty ?? DBNull.Value));
            command.Parameters.Add(new OracleParameter("noveHodnoty", (object?)zaznam.NoveHodnoty ?? DBNull.Value));

            await command.ExecuteNonQueryAsync();
        }
    }
}
