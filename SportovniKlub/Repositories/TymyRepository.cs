using DocumentFormat.OpenXml.Office2010.Excel;
using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class TymyRepository
    {
        private readonly IUnitOfWork _uow;

        public TymyRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Tym>> ShowTymy()
        {
            var tymy = new List<Tym>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM TYMY WHERE AKTIVNI = 1";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                int tymId = reader.GetInt32(reader.GetOrdinal("TYM_ID"));
                string nazevTymu = reader.GetString(reader.GetOrdinal("NAZEV_TYMU"));
                int pocetHracu = reader.GetInt32(reader.GetOrdinal("POCET_HRACU"));
                decimal plat = reader.GetDecimal(reader.GetOrdinal("PLAT"));
                int pocetTrofeju = reader.GetInt32(reader.GetOrdinal("POCET_TROFEJU"));
                decimal vyseOdmen = reader.GetDecimal(reader.GetOrdinal("VYSE_ODMEN"));
                int sportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"));
                int? sponzorId = reader.IsDBNull(reader.GetOrdinal("SPONZOR_ID")) ? null : reader.GetInt32(reader.GetOrdinal("SPONZOR_ID"));
                int trenerId = reader.GetInt32(reader.GetOrdinal("TRENER_ID"));

                tymy.Add(new Tym(
                    tymId, nazevTymu, pocetHracu, plat, pocetTrofeju, vyseOdmen, sportovniDisciplinaId, sponzorId, trenerId
                ));
            }

            return tymy;
        }

        public async Task<List<Tym>> ShowTymTrenera(int? id)
        {
            var tymy = new List<Tym>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM TYMY WHERE TRENER_ID = :id AND AKTIVNI = 1";

            command.Parameters.Add(new OracleParameter("id", id));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                int tymId = reader.GetInt32(reader.GetOrdinal("TYM_ID"));
                string nazevTymu = reader.GetString(reader.GetOrdinal("NAZEV_TYMU"));
                int pocetHracu = reader.GetInt32(reader.GetOrdinal("POCET_HRACU"));
                decimal plat = reader.GetDecimal(reader.GetOrdinal("PLAT"));
                int pocetTrofeju = reader.GetInt32(reader.GetOrdinal("POCET_TROFEJU"));
                decimal vyseOdmen = reader.GetDecimal(reader.GetOrdinal("VYSE_ODMEN"));
                int sportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"));
                int? sponzorId = reader.IsDBNull(reader.GetOrdinal("SPONZOR_ID")) ? null : reader.GetInt32(reader.GetOrdinal("SPONZOR_ID"));
                int trenerId = reader.GetInt32(reader.GetOrdinal("TRENER_ID"));

                tymy.Add(new Tym(
                    tymId, nazevTymu, pocetHracu, plat, pocetTrofeju, vyseOdmen, sportovniDisciplinaId, sponzorId, trenerId
                ));
            }

            return tymy;
        }

        public async Task<List<Tym>> ShowTymClenaKlubu(int? id)
        {
            var tymy = new List<Tym>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM TYMY t JOIN CLENOVE_KLUBU ck ON t.TYM_ID = ck.TYM_ID WHERE ck.clen_klubu_id = :id AND t.AKTIVNI = 1";

            command.Parameters.Add(new OracleParameter("id", id));

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                int tymId = reader.GetInt32(reader.GetOrdinal("TYM_ID"));
                string nazevTymu = reader.GetString(reader.GetOrdinal("NAZEV_TYMU"));
                int pocetHracu = reader.GetInt32(reader.GetOrdinal("POCET_HRACU"));
                decimal plat = reader.GetDecimal(reader.GetOrdinal("PLAT"));
                int pocetTrofeju = reader.GetInt32(reader.GetOrdinal("POCET_TROFEJU"));
                decimal vyseOdmen = reader.GetDecimal(reader.GetOrdinal("VYSE_ODMEN"));
                int sportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"));
                int? sponzorId = reader.IsDBNull(reader.GetOrdinal("SPONZOR_ID")) ? null : reader.GetInt32(reader.GetOrdinal("SPONZOR_ID"));
                int trenerId = reader.GetInt32(reader.GetOrdinal("TRENER_ID"));

                tymy.Add(new Tym(
                    tymId, nazevTymu, pocetHracu, plat, pocetTrofeju, vyseOdmen, sportovniDisciplinaId, sponzorId, trenerId
                ));
            }

            return tymy;
        }

        public async Task AddTym(Tym tym)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_TYM";

            command.Parameters.Add("p_nazev_tymu", tym.NazevTymu);
            command.Parameters.Add("p_pocet_hracu", tym.PocetHracu);
            command.Parameters.Add("p_plat", tym.Plat);
            command.Parameters.Add("p_pocet_trofeju", tym.PocetTrofeju);
            command.Parameters.Add("p_vyse_odmen", tym.VyseOdmen);
            command.Parameters.Add("p_sportovni_disciplina_id", tym.SportovniDisciplinaId);
            command.Parameters.Add("p_sponzor_id", tym.SponzorId.HasValue ? (object)tym.SponzorId.Value : DBNull.Value);
            command.Parameters.Add("p_trener_id", tym.TrenerId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task UpdateTym(Tym tym)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_TYM";

            command.Parameters.Add("p_tym_id", tym.TymID);
            command.Parameters.Add("p_nazev_tymu", tym.NazevTymu);
            command.Parameters.Add("p_pocet_hracu", tym.PocetHracu);
            command.Parameters.Add("p_plat", tym.Plat);
            command.Parameters.Add("p_pocet_trofeju", tym.PocetTrofeju);
            command.Parameters.Add("p_vyse_odmen", tym.VyseOdmen);
            command.Parameters.Add("p_sportovni_disciplina_id", tym.SportovniDisciplinaId);
            command.Parameters.Add("p_sponzor_id", tym.SponzorId.HasValue ? (object)tym.SponzorId.Value : DBNull.Value);
            command.Parameters.Add("p_trener_id", tym.TrenerId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task DeleteTym(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_TYM";

            command.Parameters.Add("p_tym_id", id);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
