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
    /// Description : This class handles modules by providing methods to get, save, and delete modules. It works with a database to manage module details.
    /// </summary>
    public partial class Module : AbstractService<Module>
    {
        #region " Supportive "

        static List<Module> Fill(IDataReader Reader)
        {
            List<Module> Modules = new List<Module>();

            using (Reader)
                while (Reader.Read())
                    Modules.Add(new Module
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"].ToString(),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Reader["DateModified"] == DBNull.Value
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(Reader["DateModified"]),
                        UserModified = Reader["UserModified"] == DBNull.Value
                                       ? (int?)null
                                       : Convert.ToInt32(Reader["UserModified"])
                    });

            return Modules;
        }

        #endregion

        #region " CRUDs "

        public static Module Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.ModuleGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static void Save(int Id, Module ModuleEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.ModuleSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", ModuleEntity.Id),
                    new SqlParameter("@Name", ModuleEntity.Name),
                    new SqlParameter("@DateCreated", ModuleEntity.DateCreated),
                    new SqlParameter("@DateModified",ModuleEntity.DateModified),
                    new SqlParameter("@UserCreated", (object)ModuleEntity.UserCreated ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)ModuleEntity.UserModified ?? DBNull.Value)
                });
        }

        #endregion
    }
}