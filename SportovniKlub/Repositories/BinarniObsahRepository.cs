using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class BinarniObsahRepository
    {
        private readonly IUnitOfWork _uow;

        public BinarniObsahRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task AddAsync(BinarniObsah obsah)
        {
            using var cmd = (OracleCommand)_uow.Connection.CreateCommand();
            cmd.Transaction = (OracleTransaction)_uow.Transaction;
            cmd.BindByName = true;

            cmd.CommandText = @"
            INSERT INTO BINARNI_OBSAH
            (
                NAZEV_SOUBORU,
                PRIPONA_SOUBORU,
                MIME_TYP,
                OBSAH,
                VYTVORIL_UZIVATEL,
                OPERACE_POSLEDNI
            )
            VALUES
            (
                :nazev,
                :pripona,
                :mime,
                :obsah,
                :vytvorilUzivatel,
                'INSERT'
            )";

            cmd.Parameters.Add("nazev", OracleDbType.Varchar2).Value = obsah.NazevSouboru;
            cmd.Parameters.Add("pripona", OracleDbType.Varchar2).Value = obsah.PriponaSouboru;
            cmd.Parameters.Add("mime", OracleDbType.Varchar2).Value = obsah.MimeTyp;
            cmd.Parameters.Add("obsah", OracleDbType.Blob).Value = obsah.Obsah;
            cmd.Parameters.Add("vytvorilUzivatel", OracleDbType.Varchar2)
                          .Value = obsah.VytvorilUzivatel;

            await cmd.ExecuteNonQueryAsync();
        }


        public async Task UpdateAsync(BinarniObsah obsah)
        {
            using var cmd = (OracleCommand)_uow.Connection.CreateCommand();
            cmd.Transaction = (OracleTransaction)_uow.Transaction;

            cmd.CommandText = @"
            UPDATE BINARNI_OBSAH
            SET
                NAZEV_SOUBORU = :nazev,
                MIME_TYP = :mime,
                OBSAH = :obsah,
                DATUM_MODIFIKACE = SYSDATE,
                MODIFIKOVAL_UZIVATEL = :user,
                OPERACE_POSLEDNI = 'UPDATE'
            WHERE BINARNI_OBSAH_ID = :id";

            cmd.Parameters.Add("nazev", obsah.NazevSouboru);
            cmd.Parameters.Add("mime", obsah.MimeTyp);
            cmd.Parameters.Add("obsah", OracleDbType.Blob).Value = obsah.Obsah;
            cmd.Parameters.Add("user", obsah.ModifikovalUzivatel);
            cmd.Parameters.Add("id", obsah.Id);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id, string uzivatel)
        {
            using var cmd = (OracleCommand)_uow.Connection.CreateCommand();
            cmd.Transaction = (OracleTransaction)_uow.Transaction;

            cmd.CommandText = @"
            UPDATE BINARNI_OBSAH
            SET
                OPERACE_POSLEDNI = 'DELETE',
                MODIFIKOVAL_UZIVATEL = :p_user,
                DATUM_MODIFIKACE = SYSDATE
            WHERE BINARNI_OBSAH_ID = :id";

            cmd.Parameters.Add("p_user", uzivatel);
            cmd.Parameters.Add("id", id);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<BinarniObsah> GetByIdAsync(int id)
        {
            using var cmd = (OracleCommand)_uow.Connection.CreateCommand();
            cmd.CommandText = @"SELECT *
            FROM BINARNI_OBSAH
            WHERE BINARNI_OBSAH_ID = :id";

            cmd.Parameters.Add("id", id);

            using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);

            if (await reader.ReadAsync().ConfigureAwait(false))
            {
                return new BinarniObsah
                {
                    Id = reader.GetInt32("BINARNI_OBSAH_ID"),
                    NazevSouboru = reader.GetString("NAZEV_SOUBORU"),
                    PriponaSouboru = reader.GetString("PRIPONA_SOUBORU"),
                    MimeTyp = reader.GetString("MIME_TYP"),
                    Obsah = (byte[])reader["OBSAH"]
                };
            }

            return null;
        }

        public async Task<List<BinarniObsah>> GetAllAsync()
        {
            using var cmd = (OracleCommand)_uow.Connection.CreateCommand();

            cmd.CommandText = @"
            SELECT
                BINARNI_OBSAH_ID,
                NAZEV_SOUBORU,
                PRIPONA_SOUBORU,
                MIME_TYP,
                DATUM_NAHRANI
            FROM BINARNI_OBSAH
            WHERE OPERACE_POSLEDNI <> 'DELETE'
            ORDER BY DATUM_NAHRANI DESC";

            using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);

            var list = new List<BinarniObsah>();

            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                list.Add(new BinarniObsah
                {
                    Id = reader.GetInt32("BINARNI_OBSAH_ID"),
                    NazevSouboru = reader.GetString("NAZEV_SOUBORU"),
                    PriponaSouboru = reader.GetString("PRIPONA_SOUBORU"),
                    MimeTyp = reader.GetString("MIME_TYP"),
                    DatumNahrani = reader.GetDateTime("DATUM_NAHRANI")
                });
            }

            return list;
        }
    }
}
