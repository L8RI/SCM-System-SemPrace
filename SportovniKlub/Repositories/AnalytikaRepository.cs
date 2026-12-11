using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SportovniKlub.Repositories
{
    public class AnalytikaRepository
    {
        private readonly IUnitOfWork _uow;

        public AnalytikaRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<ZebrekClenuDTO>> GetZebrekClenuAsync()
        {
            var list = new List<ZebrekClenuDTO>();
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT * FROM V_ZEBREK_CLENU";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                list.Add(new ZebrekClenuDTO
                {
                    ClenKlubuId = reader.GetInt32(reader.GetOrdinal("CLEN_KLUBU_ID")),
                    CeleJmeno = reader.GetString(reader.GetOrdinal("CELE_JMENO")),
                    NazevTymu = reader.GetString(reader.GetOrdinal("NAZEV_TYMU")),
                    Disciplina = reader.GetString(reader.GetOrdinal("DISCIPLINA")),
                    AktualniBody = reader.GetInt32(reader.GetOrdinal("AKTUALNI_BODY")),
                    PocetTreninku = reader.GetInt32(reader.GetOrdinal("POCET_TRENINKU")),
                    Poradi = reader.GetInt32(reader.GetOrdinal("PORADI"))
                });
            }

            return list;
        }

        public async Task<decimal> GetUspesnostTymuAsync(int tymId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT FN_USPESNOST_TYMU(:p_tym_id) FROM DUAL";
            command.Parameters.Add("p_tym_id", OracleDbType.Int32).Value = tymId;

            var result = await command.ExecuteScalarAsync().ConfigureAwait(false);
            return result == null || result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }

        public async Task<string> GetSouhrnAktivityClenaAsync(int clenId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = "SELECT FN_SOUHRN_AKTIVITY_CLENA(:p_clen_id) FROM DUAL";
            command.Parameters.Add("p_clen_id", OracleDbType.Int32).Value = clenId;

            var result = await command.ExecuteScalarAsync().ConfigureAwait(false);
            return result == null || result == DBNull.Value ? string.Empty : result.ToString()!;
        }

        public async Task<List<DoporucenyTreninkDTO>> GetDoporuceneTreninkyAsync(int clenId)
        {
            var list = new List<DoporucenyTreninkDTO>();
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "FN_DOPORUCENE_TRENINKY";
            command.BindByName = true;

            var retParam = new OracleParameter("RETURN_VALUE", OracleDbType.RefCursor)
            {
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(retParam);
            command.Parameters.Add("p_clen_id", OracleDbType.Int32).Value = clenId;

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                list.Add(new DoporucenyTreninkDTO
                {
                    TreninkId = reader.GetInt32(reader.GetOrdinal("TRENINK_ID")),
                    Datum = reader.GetDateTime(reader.GetOrdinal("DATUM")),
                    TypTreninku = reader.GetString(reader.GetOrdinal("TYP_TRENINKU")),
                    Disciplina = reader.GetString(reader.GetOrdinal("DISCIPLINA")),
                    Trener = reader.GetString(reader.GetOrdinal("TRENER")),
                    ZkusenostTrenera = reader.GetInt32(reader.GetOrdinal("ZKUSENOST_TRENERA"))
                });
            }

            return list;
        }

        public async Task<int> PrepocetBonusuZaObdobiAsync(DateTime datumOd, DateTime datumDo, int minTreninku)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_PREPOCET_BONUSU_ZA_OBDOBI";
            command.BindByName = true;

            command.Parameters.Add("p_datum_od", OracleDbType.Date).Value = datumOd;
            command.Parameters.Add("p_datum_do", OracleDbType.Date).Value = datumDo;
            command.Parameters.Add("p_min_treninku", OracleDbType.Int32).Value = minTreninku;
            var outParam = new OracleParameter("p_aktualizovano", OracleDbType.Int32)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outParam);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            return outParam.Value == DBNull.Value ? 0 : int.Parse(outParam.Value.ToString()!);
        }

        public async Task<string> PrestupHraceAsync(int clenId, int novyTymId)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_PRESTUP_HRACE";
            command.BindByName = true;

            command.Parameters.Add("p_clen_id", OracleDbType.Int32).Value = clenId;
            command.Parameters.Add("p_novy_tym_id", OracleDbType.Int32).Value = novyTymId;
            var outParam = new OracleParameter("p_vysledek", OracleDbType.Varchar2, 500)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outParam);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            return outParam.Value?.ToString() ?? string.Empty;
        }

        public async Task<int> HromadnaRegistraceNaTreninkAsync(int treninkId, int tymId, int vychoziBody)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_HROMADNA_REGISTRACE_NA_TRENINK";
            command.BindByName = true;

            command.Parameters.Add("p_trenink_id", OracleDbType.Int32).Value = treninkId;
            command.Parameters.Add("p_tym_id", OracleDbType.Int32).Value = tymId;
            command.Parameters.Add("p_vychozi_body", OracleDbType.Int32).Value = vychoziBody;
            var outParam = new OracleParameter("p_zapsano", OracleDbType.Int32)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outParam);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            return outParam.Value == DBNull.Value ? 0 : int.Parse(outParam.Value.ToString()!);
        }

        public async Task<int> GenerovatRozpisZapasuAsync(int soutezId, DateTime prvniDatum, int intervalDny)
        {
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.Transaction = (OracleTransaction)_uow.Transaction;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_GENEROVAT_ROZPIS_ZAPASU";
            command.BindByName = true;

            command.Parameters.Add("p_soutez_id", OracleDbType.Int32).Value = soutezId;
            command.Parameters.Add("p_prvni_datum", OracleDbType.Date).Value = prvniDatum;
            command.Parameters.Add("p_interval_dny", OracleDbType.Int32).Value = intervalDny;
            var outParam = new OracleParameter("p_vytvoreno", OracleDbType.Int32)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outParam);

            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            return outParam.Value == DBNull.Value ? 0 : int.Parse(outParam.Value.ToString()!);
        }

        public async Task<List<UserObjectDTO>> GetUserObjectsAsync()
        {
            var list = new List<UserObjectDTO>();
            using var command = (OracleCommand)_uow.Connection.CreateCommand();
            command.CommandText = @"
                SELECT OBJECT_TYPE, OBJECT_NAME, STATUS, CREATED
                FROM USER_OBJECTS
                WHERE OBJECT_TYPE IN ('TABLE','VIEW','SEQUENCE','PROCEDURE','FUNCTION','TRIGGER','INDEX','PACKAGE')
                ORDER BY OBJECT_TYPE, OBJECT_NAME";

            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                list.Add(new UserObjectDTO
                {
                    ObjectType = reader.GetString(reader.GetOrdinal("OBJECT_TYPE")),
                    ObjectName = reader.GetString(reader.GetOrdinal("OBJECT_NAME")),
                    Status = reader.GetString(reader.GetOrdinal("STATUS")),
                    Created = reader.GetDateTime(reader.GetOrdinal("CREATED"))
                });
            }

            return list;
        }
    }
}
