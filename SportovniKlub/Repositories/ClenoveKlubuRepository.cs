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
    public class ClenoveKlubuRepository
    {
        private readonly IUnitOfWork _uow;

        public ClenoveKlubuRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<ClenKlubu>> GetClenoveZTymu(int tymId)
        {
            Debug.WriteLine("[ClenoveKlubuRepository] GetClenoveZTymu() Executed");
            var clenove = new List<ClenKlubu>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "GetClenoveKlubuZTymu";

            command.Parameters.Add("p_tym_id", OracleDbType.Int32).Value = tymId;

            command.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var clen = new ClenKlubu
                {
                    ClenKlubuId = reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    DatumRegistrace = reader.GetDateTime(reader.GetOrdinal("DATUM_REGISTRACE")),
                    TymId = reader.IsDBNull(reader.GetOrdinal("TYM_ID"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("TYM_ID")),
                    Body = reader.GetInt32(reader.GetOrdinal("BODY")),
                    OsobaId = reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    Jmeno = reader.GetString(reader.GetOrdinal("JMENO")),
                    Prijmeni = reader.GetString(reader.GetOrdinal("PRIJMENI")),
                    DatumNarozeni = reader.GetDateTime(reader.GetOrdinal("DATUM_NAROZENI")),
                    Mail = reader.GetString(reader.GetOrdinal("MAIL")),
                    SportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"))
                };

                clenove.Add(clen);
            }

            return clenove;
        }

        public async Task<List<ClenKlubu>> GetClenoveProTrenink(int treninkId)
        {
            Debug.WriteLine("[ClenoveKlubuRepository] GetClenoveProTrenink() Executed");
            var clenove = new List<ClenKlubu>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "GetClenoveProTrenink";

            command.Parameters.Add("p_trenink_id", OracleDbType.Int32).Value = treninkId;

            command.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var clen = new ClenKlubu
                {
                    ClenKlubuId = reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    DatumRegistrace = reader.GetDateTime(reader.GetOrdinal("DATUM_REGISTRACE")),
                    TymId = reader.IsDBNull(reader.GetOrdinal("TYM_ID"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("TYM_ID")),
                    Body = reader.GetInt32(reader.GetOrdinal("BODY")),
                    OsobaId = reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    Jmeno = reader.GetString(reader.GetOrdinal("JMENO")),
                    Prijmeni = reader.GetString(reader.GetOrdinal("PRIJMENI")),
                    DatumNarozeni = reader.GetDateTime(reader.GetOrdinal("DATUM_NAROZENI")),
                    Mail = reader.GetString(reader.GetOrdinal("MAIL")),
                    SportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"))
                };

                clenove.Add(clen);
            }

            return clenove;
        }

        public async Task<List<ClenKlubu>> GetAllClenove()
        {
            var clenove = new List<ClenKlubu>();

            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = @"
                SELECT 
                    c.CLEN_KLUBU_ID,
                    c.DATUM_REGISTRACE,
                    c.TYM_ID,
                    c.BODY,
                    o.JMENO,
                    o.PRIJMENI,
                    o.DATUM_NAROZENI,
                    o.MAIL,
                    o.SPORTOVNI_DISCIPLINA_ID
                FROM CLENOVE_KLUBU c
                JOIN OSOBY o ON o.OSOBA_ID = c.CLEN_KLUBU_ID";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var clen = new ClenKlubu
                {
                    ClenKlubuId = reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    DatumRegistrace = reader.GetDateTime(reader.GetOrdinal("DATUM_REGISTRACE")),
                    TymId = reader.IsDBNull(reader.GetOrdinal("TYM_ID"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("TYM_ID")),
                    Body = reader.GetInt32(reader.GetOrdinal("BODY")),
                    OsobaId = reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    Jmeno = reader.GetString(reader.GetOrdinal("JMENO")),
                    Prijmeni = reader.GetString(reader.GetOrdinal("PRIJMENI")),
                    DatumNarozeni = reader.GetDateTime(reader.GetOrdinal("DATUM_NAROZENI")),
                    Mail = reader.GetString(reader.GetOrdinal("MAIL")),
                    SportovniDisciplinaId = reader.GetInt32(reader.GetOrdinal("SPORTOVNI_DISCIPLINA_ID"))
                };

                clenove.Add(clen);
            }

            return clenove;
        }

        public async Task AddClen(ClenKlubu clen)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;

            command.CommandText = "ADD_CLEN";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("p_osoba_id", OracleDbType.Int32).Value = clen.OsobaId;
            command.Parameters.Add("p_datum_registrace", OracleDbType.Date).Value = clen.DatumRegistrace;
            command.Parameters.Add("p_tym_id", OracleDbType.Int32).Value = clen.TymId;
            command.Parameters.Add("p_body", OracleDbType.Int32).Value = clen.Body;

            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateClen(ClenKlubu clen)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;

            command.CommandText = "UPDATE_CLEN";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("p_osoba_id", OracleDbType.Int32).Value = clen.OsobaId;
            command.Parameters.Add("p_datum_registrace", OracleDbType.Date).Value = clen.DatumRegistrace;
            command.Parameters.Add("p_tym_id", OracleDbType.Int32).Value = clen.TymId;
            command.Parameters.Add("p_body", OracleDbType.Int32).Value = clen.Body;

            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteClen(int id)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;

            command.CommandText = "DELETE_CLEN";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("p_osoba_id", OracleDbType.Int32).Value = id;

            await command.ExecuteNonQueryAsync();
        }

    }
}
