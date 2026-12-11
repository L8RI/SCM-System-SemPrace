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
            cmd.BindByName = true;

            cmd.CommandText = @"
            UPDATE BINARNI_OBSAH
            SET
                NAZEV_SOUBORU = :nazev,
                PRIPONA_SOUBORU = :pripona,
                MIME_TYP = :mime,
                OBSAH = :obsah,
                DATUM_MODIFIKACE = SYSDATE,
                MODIFIKOVAL_UZIVATEL = :userLogin,
                OPERACE_POSLEDNI = 'UPDATE'
            WHERE BINARNI_OBSAH_ID = :id";

            cmd.Parameters.Add("nazev", OracleDbType.Varchar2).Value = obsah.NazevSouboru;
            cmd.Parameters.Add("pripona", OracleDbType.Varchar2).Value = obsah.PriponaSouboru;
            cmd.Parameters.Add("mime", OracleDbType.Varchar2).Value = obsah.MimeTyp;
            cmd.Parameters.Add("obsah", OracleDbType.Blob).Value = obsah.Obsah;
            cmd.Parameters.Add("userLogin", OracleDbType.Varchar2).Value = obsah.ModifikovalUzivatel ?? (object)DBNull.Value;
            cmd.Parameters.Add("id", OracleDbType.Int32).Value = obsah.Id;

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
                b.BINARNI_OBSAH_ID,
                b.NAZEV_SOUBORU,
                b.PRIPONA_SOUBORU,
                b.MIME_TYP,
                b.DATUM_NAHRANI,
                b.DATUM_MODIFIKACE,
                b.VYTVORIL_UZIVATEL,
                b.MODIFIKOVAL_UZIVATEL,
                u.ROLE AS AUTOR_ROLE,
                TRIM(NVL(o.JMENO, '') || ' ' || NVL(o.PRIJMENI, '')) AS AUTOR_JMENO
            FROM BINARNI_OBSAH b
            LEFT JOIN UZIVATELE u ON u.PRIHLASOVACI_JMENO = b.VYTVORIL_UZIVATEL
            LEFT JOIN OSOBY o ON o.OSOBA_ID = u.OSOBA_ID
            WHERE b.OPERACE_POSLEDNI <> 'DELETE'
            ORDER BY b.DATUM_NAHRANI DESC";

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
                    DatumNahrani = reader.GetDateTime("DATUM_NAHRANI"),
                    DatumModifikace = reader.IsDBNull(reader.GetOrdinal("DATUM_MODIFIKACE")) ? null : reader.GetDateTime("DATUM_MODIFIKACE"),
                    VytvorilUzivatel = reader.IsDBNull(reader.GetOrdinal("VYTVORIL_UZIVATEL")) ? null : reader.GetString("VYTVORIL_UZIVATEL"),
                    ModifikovalUzivatel = reader.IsDBNull(reader.GetOrdinal("MODIFIKOVAL_UZIVATEL")) ? null : reader.GetString("MODIFIKOVAL_UZIVATEL"),
                    AutorRole = reader.IsDBNull(reader.GetOrdinal("AUTOR_ROLE")) ? null : reader.GetString("AUTOR_ROLE"),
                    AutorCeleJmeno = reader.IsDBNull(reader.GetOrdinal("AUTOR_JMENO")) ? null : reader.GetString("AUTOR_JMENO")
                });
            }

            return list;
        }
    }
}
