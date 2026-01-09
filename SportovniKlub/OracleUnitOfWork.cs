using Oracle.ManagedDataAccess.Client;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub
{
    internal class OracleUnitOfWork : IUnitOfWork
    {
        private string _connectionString;
        private readonly ISessionService _sessionService;

        public OracleConnection Connection { get; private set; }
        IDbConnection IUnitOfWork.Connection => Connection;

        public OracleTransaction Transaction { get; private set;  }
        IDbTransaction IUnitOfWork.Transaction => Transaction;

        private static int _openCount = 0;

        public OracleUnitOfWork(string connectionString, ISessionService sessionService)
        {
            _connectionString = connectionString;
            _sessionService = sessionService;
       }

        public async Task InitializeAsync()
        {
            Connection = new OracleConnection(_connectionString);

            Debug.WriteLine($"[UOW] Opening connection...");

            await Connection.OpenAsync().ConfigureAwait(false);

            SetClientIdentifier();

            _openCount++;
            Debug.WriteLine($"[UOW] Connection opened. Total open: {_openCount}");
        }

        public void BeginTransaction()
        {
            if (Transaction == null)
            {
                Transaction = Connection.BeginTransaction();
            }
        }

        public void Commit()
        {
            if (Transaction == null) return;

            Transaction?.Commit();
            Transaction?.Dispose();
            Transaction = null;
        }

        public void Rollback()
        {
            if (Transaction == null) return;

            Transaction?.Rollback();
            Transaction?.Dispose();
            Transaction = null;
        }

        public async Task<TResult> ExecuteQuery<TResult>(Func<Task<TResult>> func)
        {
            await InitializeAsync();
            try
            {
                return await func().ConfigureAwait(false);
            }
            catch
            {
                throw;
            }
            finally
            {
                Dispose();
            }
        }

        public async Task Execute(Func<Task> action)
        {
            await InitializeAsync();
            BeginTransaction();
            try
            {
                await action();
                Commit();
            } catch
            {
                Rollback();
                throw;
            }
            finally
            {
                Dispose();
            }
        }

        public void Dispose()
        {
            Transaction?.Dispose();
            Transaction = null;
            if (Connection != null)
            {
                Connection?.Dispose();
                Connection = null;
                _openCount--;
            }
            Debug.WriteLine($"[UOW] Connection closed. Total open: {_openCount}");
        }

        private void SetClientIdentifier()
        {
            if (_sessionService.CurrentUser == null)
                return;

            using var cmd = Connection.CreateCommand();
            cmd.CommandText = "BEGIN DBMS_SESSION.SET_IDENTIFIER(:user); END;";
            cmd.Parameters.Add("user", _sessionService.CurrentUser.PrihlasovaciJmeno);
            cmd.ExecuteNonQuery();

            Debug.WriteLine($"[UOW] CLIENT_IDENTIFIER set to {_sessionService.CurrentUser.PrihlasovaciJmeno}");
        }
    }
}
