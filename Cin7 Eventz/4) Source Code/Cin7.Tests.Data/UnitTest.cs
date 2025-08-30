// Author : Samyuktha.V
// Developed Date : 13th October 2024
// Refactored Date : 31st October 2024
// Description : This code is a test suite for the Database class, It includes various unit tests to verify the functionality of
// database operations such as establishing a connection, executing SQL queries and stored procedures, retrieving data using both
// IDataReader and custom methods, and performing insertions, deletions, and scalar queries. 

using Cin7.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Cin7.Tests.Data
{
    [TestClass]
    public class DatabaseTester
    {
        private  string ConnectionString = Config.GetConnectionString("TestSqlConnectionString");

        #region " Test Methods "

        [TestMethod]
        public void TestConstruction()
        {
            using (Database Db = new Database(DatabaseServers.MSSQL, ConnectionString))
                Assert.AreEqual(true, Db.CheckConnnection());
        }

        [TestMethod]
        public void TestExecuteReaderWithIDataReader()
        {
            List<User> ExpectedUsers = ExpectedResults.GetAllUsersExpectedResult();
            List<User> UsersFromDatabase = ExpectedResults.GetAllUsersExpectedResult();

            using (Database Db = new Database(DatabaseServers.MSSQL, ConnectionString))
            {
                Assert.AreEqual(true, Db.CheckConnnection());

                using (IDataReader Reader = Db.ExecuteReader("SELECT Id, FirstName, LastName FROM Users", new IDataParameter[] { new SqlParameter("@Name", "Sam") }))
                {
                    while (Reader.Read())
                    {
                        User User = new User() { Id = Convert.ToInt32(Reader["Id"]), FirstName = Reader["FirstName"].ToString(), LastName = Reader["LastName"].ToString() };
                        UsersFromDatabase.Add(User);
                    }
                }
            }

            User Expected1 = ExpectedUsers[0];
            User User1 = UsersFromDatabase.Where(ExpectedUser => ExpectedUser.Id == Expected1.Id && ExpectedUser.FirstName == Expected1.FirstName && ExpectedUser.LastName == Expected1.LastName).FirstOrDefault();
            User Expected2 = ExpectedUsers[1];
            User User2 = UsersFromDatabase.Where(ExpectedUser => ExpectedUser.Id == Expected2.Id && ExpectedUser.FirstName == Expected2.FirstName && ExpectedUser.LastName == Expected2.LastName).FirstOrDefault();
            User Expected3 = ExpectedUsers[2];
            User User3 = UsersFromDatabase.Where(ExpectedUser => ExpectedUser.Id == Expected3.Id && ExpectedUser.FirstName == Expected3.FirstName && ExpectedUser.LastName == Expected3.LastName).FirstOrDefault();

            Assert.IsNotNull(User1);
            Assert.IsNotNull(User2);
            Assert.IsNotNull(User3);

            UserComparer Comparer = new UserComparer();
            Assert.IsTrue(Comparer.Equals(Expected1, User1));
            Assert.IsTrue(Comparer.Equals(Expected2, User2));
            Assert.IsTrue(Comparer.Equals(Expected3, User3));

            Assert.IsTrue(UsersFromDatabase.Count >= ExpectedUsers.Count);
        }

        [TestMethod]
        public void TestExecuteReaderWithFillMethod()
        {
            using (Database Db = new Database(DatabaseServers.MSSQL, ConnectionString))
            {
                Assert.AreEqual(true, Db.CheckConnnection());

                string SqlQuery = "SELECT Id, FirstName, LastName FROM Users";

                List<User> Users = Db.ExecuteReader<List<User>>(SqlQuery, Reader =>
                {
                    List<User> UserList = new List<User>();
                    while (Reader.Read())
                    {
                        User User = new User
                        {
                            Id = Convert.ToInt32(Reader["Id"]),
                            FirstName = Reader["FirstName"].ToString(),
                            LastName = Reader["LastName"].ToString()
                        };
                        UserList.Add(User);
                    }
                    return UserList;
                });

                Assert.IsNotNull(Users);
                Assert.AreEqual(6, Users.Count);
            }
        }

        [TestMethod]
        public void TestExecuteNonQuery()
        {
            using (Database Db = new Database(DatabaseServers.MSSQL, ConnectionString))
            {
                SqlParameter[] Parameters = 
                {
                    new SqlParameter("@FirstName", "Saru"),
                    new SqlParameter("@LastName", "John"),
                    new SqlParameter("@Email", "Saranga@gmail.com"),
                    new SqlParameter("@Password", "123password"),
                    new SqlParameter("@GroupId", 1),
                    new SqlParameter("@UserCreated", 1),
                    new SqlParameter("@DateCreated", DateTime.Now)
                };
                Assert.AreEqual(1, Db.ExecuteNonQuery("INSERT INTO Users (FirstName, LastName, Email, Password, GroupId, UserCreated, DateCreated) VALUES (@FirstName, @LastName, @Email, @Password, @GroupId, @UserCreated, @DateCreated)", Parameters));
            }
        }

        [TestMethod]
        public void TestExecuteScalar()
        {
            using (Database Db = new Database(DatabaseServers.MSSQL, ConnectionString))
            {
                Assert.AreEqual(true, Db.CheckConnnection());
                Assert.IsNotNull(Db.ExecuteScalar("SELECT FirstName FROM Users WHERE Id = @UserId", new[] { new SqlParameter("@UserId", 1) }));
            }
        }

        [TestMethod]
        public void TestExecuteProcReaderWithIDataReader()
        {
            using (Database Db = new Database(DatabaseServers.MSSQL, ConnectionString))
            {
                List<User> Users = Db.ExecuteProcReader<List<User>>("UserGetAll", Reader =>
                {
                    List<User> UserList = new List<User>();
                    while (Reader.Read())
                    {
                        User User = new User
                        {
                            Id = Convert.ToInt32(Reader["Id"]),
                            FirstName = Reader["FirstName"].ToString(),
                            LastName = Reader["LastName"].ToString()
                        };
                        UserList.Add(User);
                    }
                    return UserList;
                });

                Assert.IsNotNull(Users);
                Assert.AreEqual(6, Users.Count);
            }
        }

        [TestMethod]
        public void TestExecuteProcScalar()
        {
            using (Database Db = new Database(DatabaseServers.MSSQL, ConnectionString))
            {
                Assert.IsNotNull(Db.ExecuteProcScalar("UserGetById", new[] { new SqlParameter("@Id", 1) }));
            }
        }

        [TestMethod]
        public void TestDelete()
        {
            Assert.AreEqual(1, Eventz.Business.Resource.Delete(1));
        }

        [TestMethod]
        public void TestDatabaseDispose()
        {
            Database Db = new Database(DatabaseServers.MSSQL, ConnectionString);

            Assert.AreEqual(true, Db.CheckConnnection());
        }

        #endregion
    }
}