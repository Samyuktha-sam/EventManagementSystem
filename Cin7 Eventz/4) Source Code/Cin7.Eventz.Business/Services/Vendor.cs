//Author            : Tharinda Kushalya
//Date              : 06/10/2024
//Refactored Date   : 12/10/2024
//Description : This class handles Vendors by providing methods to get, search, save, and delete. It works with a database to manage Vendor details.

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System;
using Cin7.Data;
using System.Linq;

namespace Cin7.Eventz.Business
{
    public partial class Vendor : AbstractService<Vendor>
    {
        #region " Supportive "

        static List<Vendor> Fill(IDataReader Reader)
        {
            List<Vendor> Vendors = new List<Vendor>();

            using (Reader)
                while (Reader.Read())
                    Vendors.Add(new Vendor
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        TypeId = Convert.ToInt32(Reader["TypeId"]),
                        VendorTypeName = Reader["VendorTypeName"].ToString(),
                        Name = Reader["Name"].ToString(),
                        Email = Reader["Email"].ToString(),
                        Details = Reader["Details"].ToString(),
                        ContactNumber = Reader["ContactNumber"].ToString(),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Convert.IsDBNull(Reader["DateModified"])
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(Reader["DateModified"]),
                        UserModified = Convert.IsDBNull(Reader["UserModified"])
                                       ? (int?)null
                                       : Convert.ToInt32(Reader["UserModified"])
                    });

            return Vendors;
        }

        static List<Vendor> FillVendorName(IDataReader Reader)
        {
            List<Vendor> Vendors = new List<Vendor>();

            using (Reader)
                while (Reader.Read())
                    Vendors.Add(new Vendor
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"].ToString(),
                    });

            return Vendors;
        }

        #endregion

        #region " CRUDs "

        public static List<Vendor> Get()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.VendorGetAll, Fill);
        }

        public static List<Vendor> GetVendorName()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.VendorNamesGetAll, FillVendorName);
        }

        public static Vendor Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.VendorGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static List<Vendor> Get(Vendor VendorSearch)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.VendorSearch, Fill, new SqlParameter[]
                {
                    new SqlParameter("@Name", VendorSearch.Name)
                });
        }

        public static void Save(Vendor VendorEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.VendorSave, new SqlParameter[]
                {
                new SqlParameter("@Id", VendorEntity.Id),
                new SqlParameter("@TypeId", VendorEntity.TypeId),
                new SqlParameter("@Name", VendorEntity.Name),
                new SqlParameter("@Email", VendorEntity.Email),
                new SqlParameter("@ContactNumber", VendorEntity.ContactNumber),
                new SqlParameter("@Details", VendorEntity.Details),
                new SqlParameter("@UserCreated", (object)VendorEntity.UserCreated ?? DBNull.Value),
                });
        }

        #endregion
    }
}