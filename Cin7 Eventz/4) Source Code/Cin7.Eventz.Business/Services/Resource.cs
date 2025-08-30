using Cin7.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 06/10/2024
    /// Description : This class handles resources by providing methods to get, save, and delete. It works with a database to manage Resource details.
    ///</summary>
    public partial class Resource : AbstractService<Resource>
    {  
        #region " Supportive "

        static List<Resource> Fill(IDataReader Reader)
        {
            List<Resource> Resources = new List<Resource>();

            using (Reader)
                while (Reader.Read())
                    Resources.Add(new Resource
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"].ToString(),
                        ModuleId = Convert.ToInt32(Reader["ModuleId"]),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Reader["DateModified"] == DBNull.Value
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(Reader["DateModified"]),
                        UserModified = Reader["UserModified"] == DBNull.Value
                                       ? (int?)null
                                       : Convert.ToInt32(Reader["UserModified"])
                    });

            return Resources;
        }

        #endregion

        #region " CRUDs "

        public static Resource Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.ResourceGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static void Save(int Id, Resource ResourceEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.ResourceSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", ResourceEntity.Id),
                    new SqlParameter("@Name", ResourceEntity.Name),
                    new SqlParameter("@ModuleId", ResourceEntity.ModuleId),
                    new SqlParameter("@DateCreated", ResourceEntity.DateCreated),
                    new SqlParameter("@DateModified", ResourceEntity.DateModified),
                    new SqlParameter("@UserCreated", (object)ResourceEntity.UserCreated ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)ResourceEntity.UserModified ?? DBNull.Value)
                });
        }

        #endregion
    }
}