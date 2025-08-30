//Author            : Tharinda Kaushalya
//Created Date      : 06/10/2024
//Refactored Date   : 12/10/2024
//Description       : This class handles Users by providing methods to get, search, save, and delete. It works with a database to manage User details.

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System;
using Cin7.Data;
using System.Linq;
using Cin7.Eventz.Business.Dtos;

namespace Cin7.Eventz.Business
{
    public partial class User : AbstractService<User>
    {
        #region " Supportive "

        static List<User> Fill (IDataReader Reader)
        {
            List<User> Users = new List<User>();

            using (Reader)
                while (Reader.Read())
                    Users.Add(new User
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        FirstName = Reader["FirstName"].ToString(),
                        LastName = Reader["LastName"].ToString(),
                        Email = Reader["Email"].ToString(),
                        Password = Reader["Password"].ToString(),
                        GroupId = Convert.ToInt32(Reader["GroupId"]),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Convert.IsDBNull(Reader["DateModified"])
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(Reader["DateModified"]),
                        UserModified = Convert.IsDBNull(Reader["UserModified"])
                                       ? (int?)null
                                       : Convert.ToInt32(Reader["UserModified"])
                    });

            return Users;
        }

        #endregion

        #region " CRUDs "

        public static List<User> Get()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.UserGetAll, Fill);
        }

        public static User Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.UserGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static List<User> Get(User UserSearch)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.UserSearch, Fill, new SqlParameter[]
                {
                    new SqlParameter("@FirstName", UserSearch.FirstName)
                });
        }

        public static void Save(int Id, User UserEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.UserSave, new SqlParameter[]
                {
                new SqlParameter("@Id", UserEntity.Id),
                new SqlParameter("@FirstName", UserEntity.FirstName),
                new SqlParameter("@LastName", UserEntity.LastName),
                new SqlParameter("Email", UserEntity.Email),
                new SqlParameter("Password", UserEntity.Password),
                new SqlParameter("@GroupId", UserEntity.GroupId),
                new SqlParameter("@DateCreated", UserEntity.DateCreated),
                new SqlParameter("@DateModified", UserEntity.DateModified),
                new SqlParameter("@UserCreated", (object)UserEntity.UserCreated ?? DBNull.Value),
                new SqlParameter("@UserModified", (object)UserEntity.UserModified ?? DBNull.Value)
                });
        }

        public static int Create(User UserEntity)
        {
            SqlParameter Id = new SqlParameter("@Id",UserEntity.Id);
            Id.Direction = ParameterDirection.InputOutput;

            using (Database Db = GetDatabase())
               Db.ExecuteProcNonQuery(StoredProcedures.UserSave, new SqlParameter[]
                {
                Id,
                new SqlParameter("@FirstName", UserEntity.FirstName),
                new SqlParameter("@LastName", UserEntity.LastName),
                new SqlParameter("Email", UserEntity.Email),
                new SqlParameter("Password", UserEntity.Password),
                new SqlParameter("@GroupId", UserEntity.GroupId),
                new SqlParameter("@DateCreated", UserEntity.DateCreated),
                new SqlParameter("@DateModified", UserEntity.DateModified),
                new SqlParameter("@UserCreated", (object)UserEntity.UserCreated ?? DBNull.Value),
                new SqlParameter("@UserModified", (object)UserEntity.UserModified ?? DBNull.Value)
                });
            return (int)Id.Value;

        }

        public static User SignIn(SignInRequest UserEntity) 
        {
            using (Database db = GetDatabase())
            {
                User user = db.ExecuteProcReader(
                    StoredProcedures.UserGetByEmail,
                    Fill,
                    new SqlParameter("@Email", UserEntity.Email)
                ).FirstOrDefault();

                if (user == null)
                    throw new Exception("User not found.");

                if (!(UserEntity.Password == user.Password))
                    throw new Exception("Invalid credentials.");

                return user;
            }
        }

        public static void ResetPassword(string Email, string CurrentPassword, string NewPassword)
        {
            using (Database db = GetDatabase())
            {
                db.ExecuteProcNonQuery(StoredProcedures.UserResetPassword, new SqlParameter[]
                {
            new SqlParameter("@Email", Email),
            new SqlParameter("@CurrentPassword", CurrentPassword),
            new SqlParameter("@NewPassword", NewPassword)
                });
            }
        }


        #endregion
    }
}