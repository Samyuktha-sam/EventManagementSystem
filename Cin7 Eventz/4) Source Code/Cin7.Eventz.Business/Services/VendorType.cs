//Author            : Tharinda Kushalya
//Date              : 06/10/2024
//Refactored Date   : 12/10/2024
//Description : This class handles VendorTypes by providing methods to get, save, and delete. It works with a database to manage VendorType details.

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using Cin7.Data;
using System;
using System.Linq;

namespace Cin7.Eventz.Business
{
    public partial class VendorType : AbstractService<VendorType>
    {
        #region " Supportive "

        static List<VendorType> Fill(IDataReader Reader)
        {
            List<VendorType> VendorTypes = new List<VendorType>();

            using (Reader)
                while (Reader.Read())
                    VendorTypes.Add(new VendorType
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

            return VendorTypes;
        }

        static List<VendorType> FillName(IDataReader Reader)
        {
            List<VendorType> VendorTypes = new List<VendorType>();

            using (Reader)
                while (Reader.Read())
                    VendorTypes.Add(new VendorType
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"]?.ToString()
                    });

            return VendorTypes;
        }

        #endregion

        #region " CRUDs "

        public static List<VendorType> GetAllName()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.VendorTypeNamesGetAll, FillName);
        }

        public static VendorType Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.VendorTypeGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static void Save(int Id, VendorType VendorTypeEntity)
        {
            using (Database Db = GetDatabase())
            {
                Db.ExecuteProcNonQuery(StoredProcedures.VendorTypeSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", VendorTypeEntity.Id),
                    new SqlParameter("@Name", VendorTypeEntity.Name),
                    new SqlParameter("@DateCreated", VendorTypeEntity.DateCreated),
                    new SqlParameter("@UserCreated", VendorTypeEntity.UserCreated),
                    new SqlParameter("@DateModified", (object)VendorTypeEntity.DateModified ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)VendorTypeEntity.UserModified ?? DBNull.Value)
                });
            }
        }

        #endregion 
    }
}