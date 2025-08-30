// Author : Samyuktha Vimalanathan
// Developed Date : 06th October 2024
// Refactored Date : 14th October 2024
// Description : This class handles UserGroup by providing methods to get, save, and delete. It works with a database to manage user group details

using Cin7.Data;
using System;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Cin7.Eventz.Business
{
    public partial class UserGroup : AbstractService<UserGroup>
    {
        #region " Supportive "

        static List<UserGroup> Fill(IDataReader Reader)
        {
            List<UserGroup> UserGroups = new List<UserGroup>();

            using (Reader)
                while (Reader.Read())
                    UserGroups.Add(new UserGroup
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"].ToString(),
                        TypeId = Convert.ToInt32(Reader["TypeId"]),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Reader.IsDBNull(Reader.GetOrdinal("DateModified")) ? (DateTime?)null : Reader.GetDateTime(Reader.GetOrdinal("DateModified")),
                        UserModified = Reader.IsDBNull(Reader.GetOrdinal("UserModified")) ? 0 : Reader.GetInt32(Reader.GetOrdinal("UserModified")),
                    });
            return UserGroups;
        }

        #endregion

        #region " CRUDs "

        public static UserGroup Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.UserGroupGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static void Save(int Id, UserGroup UserGroupEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.UserGroupSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", UserGroupEntity.Id),
                    new SqlParameter("@Name", UserGroupEntity.Name),
                    new SqlParameter("@TypeId", UserGroupEntity.TypeId),
                    new SqlParameter("@DateCreated", UserGroupEntity.DateCreated),
                    new SqlParameter("@UserCreated", UserGroupEntity.UserCreated),
                    new SqlParameter("@DateModified", (object)UserGroupEntity.DateModified ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)UserGroupEntity.UserModified ?? DBNull.Value),
                });
        }

        #endregion
    }
}