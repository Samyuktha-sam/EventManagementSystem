using System;
using System.Data;
using System.Data.SqlClient;

namespace Cin7.Data
{
    public class MSSQL : IDatabase
    {
        #region " Variables "

        SqlConnection _Connection;
        int _CommandTimeout;

        #endregion

        #region " Methods : Supportive "

        SqlCommand GetCommand(string Query, CommandType Type, IDataParameter[] Parameters)
        {
            SqlCommand Command = new SqlCommand(Query, _Connection)
            {
                CommandType = Type
            };

            foreach (IDataParameter Parameter in Parameters)
                Command.Parameters.Add(Parameter);

            return Command;
        }

        #endregion

        #region " Methods : Public "

        public bool CheckConnnection() 
        {
            _Connection.Open();
            _Connection.Close();

            return true;
        }

        public int ExecuteProcNonQuery(string ProcedureName, IDataParameter[] Parameters)
        {
            using(SqlCommand Command = GetCommand(ProcedureName, CommandType.StoredProcedure, Parameters))
            {
                _Connection.Open();
                int Rows = Command.ExecuteNonQuery();
                _Connection.Close();

                return Rows;
            }
        }

        public IDataReader ExecuteProcReader(string ProcedureName, IDataParameter[] Parameters)
        {
            _Connection.Open();
            return GetCommand(ProcedureName, CommandType.StoredProcedure, Parameters).ExecuteReader(CommandBehavior.CloseConnection);

        }

        public T ExecuteProcReader<T>(string ProcedureName, Func<IDataReader, T> FillMethod, IDataParameter[] Parameters)
        {
            using (IDataReader Reader = ExecuteProcReader(ProcedureName, Parameters))
            {
                return FillMethod(Reader);
            }
        }

        public object ExecuteProcScalar(string ProcedureName, IDataParameter[] Parameters)
        {
            using(SqlCommand Command = GetCommand(ProcedureName, CommandType.StoredProcedure, Parameters))
            {
                _Connection.Open();
                object Result = Command.ExecuteScalar();
                _Connection.Close();

                return Result;
            }
        }

        public IDataReader ExecuteReader(string Query, IDataParameter[] Parameters)
        {
            _Connection.Open();
            return GetCommand(Query, CommandType.Text, Parameters).ExecuteReader();

        }

        public T ExecuteReader<T>(string Query, Func<IDataReader, T> FillMethod, IDataParameter[] Parameters)
        {
            using (IDataReader Reader = ExecuteReader(Query, Parameters))
                return FillMethod(Reader);
        }

        public int ExecuteNonQuery(string Query, IDataParameter[] Parameters)
        {
            using (SqlCommand Command = GetCommand(Query, CommandType.Text, Parameters))
            {

                try
                {
                    _Connection.Open();
                    return Convert.ToInt32(Command.ExecuteNonQuery());
                }
                finally
                {
                    _Connection.Close();
                }
            }
        }

        public object ExecuteScalar(string Query, IDataParameter[] Parameters)
        {
            using (SqlCommand Command = GetCommand(Query, CommandType.Text, Parameters))
            {
                _Connection.Open();

                try
                {
                    return Command.ExecuteScalar();
                }
                finally
                {
                    _Connection.Close();
                }
            }
        }

        public void Dispose()
        {
            _Connection?.Close();
            _Connection?.Dispose();
        }

        #endregion

        #region " Constructor "

        public MSSQL(string ConnectionString, int CommandTimeout)
        {
            _Connection = new SqlConnection(ConnectionString);
            _CommandTimeout = CommandTimeout;
        }

        #endregion
    }
}