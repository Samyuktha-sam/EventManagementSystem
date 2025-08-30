// Author : Samyuktha.V
// Developed Date : 28th September 2024
// Final Refactored Date : 9th October 2024
// Description : The IDatabase interface defines methods for executing stored procedures in a database

using System.Data;

namespace Cin7.Eventz.Data
{
    public interface IDatabase
    {
        IDataReader ExecuteReader(string StoredProcedureName, params IDataParameter[] Parameters);
        void ExecuteNonQuery(string StoredProcedureName, params IDataParameter[] Parameters);
        object ExecuteScalar(string StoredProcedureName, params IDataParameter[] Parameters);
    }
}