// Author : Samyuktha Vimalanathan
// Developed Date : 06th October 2024
// Refactored Date : 13th October 2024
// Description : This class handles UserGroupModule by providing methods to get, save, and delete. It works with a database to manage user group module details

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using Cin7.Data;
using System;
using System.Linq;

namespace Cin7.Eventz.Business
{
    public partial class UserGroupModule : AbstractService<UserGroupModule>
    {
        #region " Supportive "

        static List<UserGroupModule> Fill(IDataReader Reader)
        {
            List<UserGroupModule> UserGroupModules = new List<UserGroupModule>();

            using (Reader)
                while (Reader.Read())
                    UserGroupModules.Add(new UserGroupModule
                    {
                        UserGroupId = Convert.ToInt32(Reader["UserGroupId"]),
                        ModuleId = Convert.ToInt32(Reader["ModuleId"]),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Reader.IsDBNull(Reader.GetOrdinal("DateModified")) ? (DateTime?)null : Reader.GetDateTime(Reader.GetOrdinal("DateModified")),
                        UserModified = Reader.IsDBNull(Reader.GetOrdinal("UserModified")) ? 0 : Reader.GetInt32(Reader.GetOrdinal("UserModified"))
                    });

            return UserGroupModules;
        }

        #endregion

        #region " CRUDs "

        public static List<UserGroupModule> Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.UserGroupModuleGetByModuleId, Fill, new SqlParameter("@ModuleId", Id));
        }
        public static void Save(UserGroupModule UserGroupModuleEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.UserGroupModuleSave, new SqlParameter[]
                {
                    new SqlParameter("@UserGroupId", UserGroupModuleEntity.UserGroupId),
                    new SqlParameter("@ModuleId", UserGroupModuleEntity.ModuleId),
                    new SqlParameter("@DateCreated", UserGroupModuleEntity.DateCreated),
                    new SqlParameter("@UserCreated", UserGroupModuleEntity.UserCreated),
                    new SqlParameter("@DateModified", (object)UserGroupModuleEntity.DateModified ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)UserGroupModuleEntity.UserModified ?? DBNull.Value),
                });
        }

        #endregion
    }
}