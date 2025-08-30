using System;
using System.Data;

namespace Cin7.Data
{
    public interface IDatabase : IDisposable
    {
        IDataReader ExecuteProcReader(string ProcedureName, IDataParameter[] Parameters);
        T ExecuteProcReader<T>(string ProcedureName, Func<IDataReader, T> FillMethod, IDataParameter[] Parameters);
        int ExecuteProcNonQuery(string ProcedureName, IDataParameter[] Parameters);
        object ExecuteProcScalar(string ProcedureName, IDataParameter[] Parameters);

        IDataReader ExecuteReader(string Query, IDataParameter[] Parameters);
        T ExecuteReader<T>(string Query, Func<IDataReader, T> FillMethod, IDataParameter[] Parameters);
        int ExecuteNonQuery(string Query, IDataParameter[] Parameters);
        object ExecuteScalar(string Query, IDataParameter[] Parameters);

        bool CheckConnnection();
    }
}