using System;
using System.Data;

namespace Cin7.Data
{
    public class Database : IDatabase
    {
        #region " Variables "

        IDatabase _Database;

        #endregion

        #region " Methods : Public "

        public bool CheckConnnection()
        {
            return _Database.CheckConnnection();
        }

        public IDataReader ExecuteReader(string ProcedureName, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteReader(ProcedureName, Parameters);
        }

        public T ExecuteReader<T>(string ProcedureName, Func<IDataReader, T> FillMethod, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteReader(ProcedureName, FillMethod, Parameters);
        }

        public object ExecuteScalar(string ProcedureName, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteScalar(ProcedureName, Parameters);
        }

        public int ExecuteNonQuery(string ProcedureName, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteNonQuery(ProcedureName, Parameters);
        }

        public IDataReader ExecuteProcReader(string ProcedureName, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteProcReader(ProcedureName, Parameters);
        }

        public T ExecuteProcReader<T>(string ProcedureName, Func<IDataReader, T> FillMethod, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteProcReader(ProcedureName, FillMethod, Parameters);
        }

        public int ExecuteProcNonQuery(string ProcedureName, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteProcNonQuery(ProcedureName, Parameters);
        }

        public object ExecuteProcScalar(string ProcedureName, params IDataParameter[] Parameters)
        {
            return _Database.ExecuteProcScalar(ProcedureName, Parameters);
        }

        public void Dispose()
        {
            _Database?.Dispose();
            _Database = null;
        }

        #endregion

        #region " Constructor "

        public Database(DatabaseServers Server, string ConnectionString, int CommandTimeout = 60)
        {
            switch (Server)
            {
                case DatabaseServers.MSSQL:
                    _Database = new MSSQL(ConnectionString, CommandTimeout);
                    break;
            }
        }
        #endregion
    }
}