using System;
using System.Data;
using SportovniKlub.Interfaces;

namespace SportovniKlub
{
    class OracleDatabase : IDatabase
    {
        public IDbConnection GetConnection()
        {
            throw new NotImplementedException();
        }
    }
}
