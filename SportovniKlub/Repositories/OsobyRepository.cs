using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class OsobyRepository
    {
        private readonly IUnitOfWork _uow;

        public OsobyRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Osoba>> GetAll()
        {
            var osoby = new List<Osoba>();
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM OSOBY WHERE AKTIVNI = 1";
            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                osoby.Add(new Osoba(
                    reader.GetInt32(reader.GetOrdinal("OSOBA_ID")),
                    reader.GetString(reader.GetOrdinal("JMENO")),
                    reader.GetString(reader.GetOrdinal("PRIJMENI")),
                    reader.GetDateTime(reader.GetOrdinal("DATUM_NAROZENI")),
                    reader.GetString(reader.GetOrdinal("MAIL")),
                    reader.GetString(reader.GetOrdinal("TYPOSOBY"))[0],
                    reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"))
                ));
            }
            return osoby;
        }

        public async Task Add(Osoba osoba)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "INSERT_OSOBA";

            command.Parameters.Add("p_jmeno", osoba.Jmeno);
            command.Parameters.Add("p_prijmeni", osoba.Prijmeni);
            command.Parameters.Add("p_datum_narozeni", osoba.DatumNarozeni);
            command.Parameters.Add("p_mail", osoba.Mail);
            command.Parameters.Add("p_typosoby", osoba.TypOsoby);
            command.Parameters.Add("p_sportovni_disciplina", osoba.SportovniDisciplinaId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Update(Osoba osoba)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "UPDATE_OSOBA";

            command.Parameters.Add("p_osoba_id", osoba.OsobaId);
            command.Parameters.Add("p_jmeno", osoba.Jmeno);
            command.Parameters.Add("p_prijmeni", osoba.Prijmeni);
            command.Parameters.Add("p_datum_narozeni", osoba.DatumNarozeni);
            command.Parameters.Add("p_mail", osoba.Mail);
            command.Parameters.Add("p_typosoby", osoba.TypOsoby);
            command.Parameters.Add("p_sportovni_disciplina", osoba.SportovniDisciplinaId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task Delete(int osobaId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "DELETE_OSOBA";

            command.Parameters.Add("p_osoba_id", osobaId);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
