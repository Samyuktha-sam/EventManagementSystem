// Author : Samyuktha.V
// Developed Date : 4th September 2024
// Final Refactored Date : 09th October 2024
// Description : This program serves as testmethods for the DataAccess class, which interacts with a SQL Server database.It specifically tests the functionality of user-related stored procedures (UserSps) to manage user data. 

using System;
using System.Data;
using System.Data.SqlClient;
using Cin7.Eventz.Data;

namespace TestDataAccess
{
    public class Program
    {
        static void Main(string[] args)
        {
            string ConnectionString = "Server=.;Database=EventManagementSystem;User Id=sa;Password=4189;";
            DataAccess _DataAccess = new DataAccess(ConnectionString);

            TestExecuteScalar(_DataAccess);
            TestExecuteNonQuery(_DataAccess);
            TestExecuteReader(_DataAccess);
        }

        #region " TestExecuteScalar "

        static void TestExecuteScalar(DataAccess dataAccess)
        {
            try
            {
                string StoredProcedure = "UserCount";
                object Result = dataAccess.ExecuteScalar(StoredProcedure);
                int UserCount = Convert.ToInt32(Result);
                Console.WriteLine($"Total number of users: {UserCount}");
            }
            catch (SqlException sqlEx)
            {
                LogError("TestExecuteScalar", sqlEx);
                Console.WriteLine("Failed to retrieve user count");
            }
            catch (Exception Ex)
            {
                LogError("TestExecuteScalar", Ex);
                Console.WriteLine("An unexpected error occurred");
            }
        }

        #endregion

        #region " TestExecuteNonQuery "

        static void TestExecuteNonQuery(DataAccess dataAccess)
        {
            try
            {
                string StoredProcedure = "UserSave";

                SqlParameter[] Parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", DBNull.Value),
                    new SqlParameter("@FirstName", "John"),
                    new SqlParameter("@LastName", "Doe"),
                    new SqlParameter("@Email", "john.doe@example.com"),
                    new SqlParameter("@Password", "password123"),
                    new SqlParameter("@GroupId", 1),
                    new SqlParameter("@UserCreated", 1),
                    new SqlParameter("@UserModified", DBNull.Value)
                };

                dataAccess.ExecuteNonQuery(StoredProcedure, Parameters);
                Console.WriteLine("User added or updated successfully.");
            }
            catch (SqlException sqlEx)
            {
                LogError("TestExecuteNonQuery", sqlEx);
                Console.WriteLine("Failed to add or update user");
            }
            catch (Exception Ex)
            {
                LogError("TestExecuteNonQuery", Ex);
                Console.WriteLine("An unexpected error occurred");
            }
        }

        #endregion

        #region " TestExecuteReader "

        static void TestExecuteReader(DataAccess dataAccess)
        {
            try
            {
                string StoredProcedure = "UserGetAll";

                using (IDataReader Reader = dataAccess.ExecuteReader(StoredProcedure))
                {
                    while (Reader.Read())
                        Console.WriteLine($"UserID: {Reader["Id"]}, Name: {Reader["FirstName"]} {Reader["LastName"]}, Email: {Reader["Email"]}, GroupId: {Reader["GroupId"]}");

                }
            }
            catch (SqlException sqlEx)
            {
                LogError("TestExecuteReader", sqlEx);
                Console.WriteLine("Failed to retrieve user data");
            }
            catch (Exception Ex)
            {
                LogError("TestExecuteReader", Ex);
                Console.WriteLine("An unexpected error occurred");
            }
        }

        #endregion

        #region " Error Handling "

        static void LogError(string MethodName, Exception Ex)
        {
            Console.WriteLine($"[{DateTime.Now}] Error in {MethodName}: {Ex.Message}");
        }

        #endregion
    }
}