// Author : Samyuktha.V
// Developed Date : 28th September 2024
// Final Refactored Date : 08th October 2024
// Description : The DataAccess class provides methods to interact with a SQLServer database including executing stored procedures returing data (ExecuteReader), 
// Update/Add data without returning any result (ExecuteNonQuery), or return a single value (ExecuteScalar). It also handling closing connections.

using System.Data;
using System.Data.SqlClient;

namespace Cin7.Eventz.Data
{
    public class DataAccess : IDatabase
    {
        #region " Variables "

        readonly string _ConnectionString;

        #endregion

        #region " Constructor "

        public DataAccess(string ConnectionString)
        {
            _ConnectionString = ConnectionString;
        }

        #endregion

        #region " Methods "

        public IDataReader ExecuteReader(string StoredProcedureName, params IDataParameter[] Parameters)
        {
            SqlConnection Connection = new SqlConnection(_ConnectionString);
            SqlCommand Command = new SqlCommand(StoredProcedureName, Connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            foreach (IDataParameter Parameter in Parameters)
                Command.Parameters.Add(Parameter);

            Connection.Open();

            return Command.ExecuteReader();
        }

        public void ExecuteNonQuery(string StoredProcedureName, params IDataParameter[] Parameters)
        {
            using (SqlConnection Connection = new SqlConnection(_ConnectionString))
            using (SqlCommand Command = new SqlCommand(StoredProcedureName, Connection))
            {
                Command.CommandType = CommandType.StoredProcedure;

                foreach (IDataParameter Parameter in Parameters)
                    Command.Parameters.Add(Parameter);

                Connection.Open();

                Command.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string StoredProcedureName, params IDataParameter[] Parameters)
        {
            using (SqlConnection Connection = new SqlConnection(_ConnectionString))
            using (SqlCommand Command = new SqlCommand(StoredProcedureName, Connection))
            {
                Command.CommandType = CommandType.StoredProcedure;

                foreach (IDataParameter Parameter in Parameters)
                    Command.Parameters.Add(Parameter);

                Connection.Open();

                return Command.ExecuteScalar();
            }
        }

        #endregion
    }
}