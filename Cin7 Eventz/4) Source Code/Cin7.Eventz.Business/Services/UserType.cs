//Author            : Tharinda Kushalya
//Date              : 06/10/2024
//Refactored Date   : 12/10/2024
//Description       : This class handles usertypes by providing methods to get, save, and delete. It works with a database to manage UserType details.

using Cin7.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Cin7.Eventz.Business
{
    public partial class UserType : AbstractService<UserType>
    {
        #region " Supportive "

        static List<UserType> Fill(IDataReader Reader)
        {
            List<UserType> UserTypes = new List<UserType>();

            using (Reader)
                while (Reader.Read())
                    UserTypes.Add(new UserType
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"]?.ToString(),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Convert.IsDBNull(Reader["DateModified"])
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(Reader["DateModified"]),
                        UserModified = Convert.IsDBNull(Reader["UserModified"])
                                       ? (int?)null
                                       : Convert.ToInt32(Reader["UserModified"])
                    });

            return UserTypes;
        }

        #endregion

        #region " CRUDs "

        public static UserType Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.UserTypeGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static void Save(int Id, UserType UserTypeEntity)
        {
            using (Database Db = GetDatabase())
            {
                Db.ExecuteProcNonQuery(StoredProcedures.UserTypeSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", UserTypeEntity.Id),
                    new SqlParameter("@Name", UserTypeEntity.Name),
                    new SqlParameter("@DateCreated", UserTypeEntity.DateCreated),
                    new SqlParameter("@UserCreated", UserTypeEntity.UserCreated),
                    new SqlParameter("@DateModified", (object)UserTypeEntity.DateModified ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)UserTypeEntity.UserModified ?? DBNull.Value)
                });
            }
        }

        #endregion 
    }
}