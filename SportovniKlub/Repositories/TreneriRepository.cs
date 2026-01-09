using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class TreneriRepository
    {
        private readonly IUnitOfWork _uow;

        public TreneriRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Trener> GetById(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = @"
                SELECT 
                    t.TRENER_ID, 
                    t.ZKUSENOST,
                    o.JMENO,
                    o.PRIJMENI,
                    o.DATUM_NAROZENI,
                    o.MAIL,
                    o.TYPOSOBY,
                    o.SPORTOVNI_DISCIPLINA_ID
                FROM TRENERI t
                JOIN OSOBY o ON o.OSOBA_ID = t.TRENER_ID
                WHERE t.TRENER_ID = :id";
            command.Parameters.Add("id", id);

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            if (await reader.ReadAsync().ConfigureAwait(false))
            {
                var osoba = new Osoba
                {
                    OsobaId = reader.GetInt32(reader.GetOrdinal("TRENER_ID")),
                    Jmeno = reader.GetString(reader.GetOrdinal("JMENO")),
                    Prijmeni = reader.GetString(reader.GetOrdinal("PRIJMENI")),
                    DatumNarozeni = reader.GetDateTime(reader.GetOrdinal("DATUM_NAROZENI")),
                    Mail = reader.GetString(reader.GetOrdinal("MAIL")),
                    TypOsoby = reader.GetString(reader.GetOrdinal("TYPOSOBY"))[0],
                    SportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"))
                };

                int zkusenost = reader.GetInt32(reader.GetOrdinal("ZKUSENOST"));

                return new Trener(osoba, zkusenost);
            }

            return null;
        }

        public async Task<List<Trener>> GetAllTreneri()
        {
            var treneri = new List<Trener>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = @"
                SELECT 
                    t.TRENER_ID,
                    t.ZKUSENOST,
                    o.JMENO,
                    o.PRIJMENI,
                    o.DATUM_NAROZENI,
                    o.MAIL,
                    o.TYPOSOBY,
                    o.SPORTOVNI_DISCIPLINA_ID
                FROM TRENERI t
                JOIN OSOBY o ON o.OSOBA_ID = t.TRENER_ID";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                var osoba = new Osoba
                {
                    OsobaId = reader.GetInt32(reader.GetOrdinal("TRENER_ID")),
                    Jmeno = reader.GetString(reader.GetOrdinal("JMENO")),
                    Prijmeni = reader.GetString(reader.GetOrdinal("PRIJMENI")),
                    DatumNarozeni = reader.GetDateTime(reader.GetOrdinal("DATUM_NAROZENI")),
                    Mail = reader.GetString(reader.GetOrdinal("MAIL")),
                    TypOsoby = reader.GetString(reader.GetOrdinal("TYPOSOBY"))[0],
                    SportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"))
                };

                int zkusenost = reader.GetInt32(reader.GetOrdinal("ZKUSENOST"));
                treneri.Add(new Trener(osoba, zkusenost));
            }

            return treneri;
        }

        public async Task AddTrener(Trener trener)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_TRENER";

            command.Parameters.Add("p_id", trener.TrenerId);
            command.Parameters.Add("p_zkusenost", trener.Zkusenost);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task UpdateTrener(Trener trener)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_TRENER";

            command.Parameters.Add("p_id", trener.Osoba.OsobaId);
            command.Parameters.Add("p_zkusenost", trener.Zkusenost);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task DeleteTrener(int trenerId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_TRENER";

            command.Parameters.Add("p_id", trenerId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
