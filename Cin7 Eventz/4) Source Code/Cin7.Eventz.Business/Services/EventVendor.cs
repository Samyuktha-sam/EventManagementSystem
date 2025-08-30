//Author            : Tharinda Kushalya
//Date              : 06/10/2024
//Refactored Date   : 12/10/2024
//Description       : This class manages association between an event and vendor, providing methods to get, save, and delete entries. It works with a database to handle EventVendor details.

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System;
using Cin7.Data;

namespace Cin7.Eventz.Business
{
    public partial class EventVendor : AbstractService<EventVendor>
    {
        #region " Supportive "

        static List<EventVendor> Fill(IDataReader Reader)
        {
            List<EventVendor> EventVendors = new List<EventVendor>();

            using (Reader)
                while (Reader.Read())
                    EventVendors.Add(new EventVendor
                    {
                        EventId = Convert.ToInt32(Reader["EventId"]),
                        VendorId = Convert.ToInt32(Reader["VendorId"]),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Reader["DateModified"] == DBNull.Value
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(Reader["DateModified"]),
                        UserModified = Reader["UserModified"] == DBNull.Value
                                       ? (int?)null
                                       : Convert.ToInt32(Reader["UserModified"])
                    });

            return EventVendors;
        }

        #endregion

        #region " CRUDs "

        public static List<EventVendor> Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventVendorGetByEventId, Fill, new SqlParameter("@EventId", Id));
        }

        public static void Save(EventVendor EventVendorEntity)
        {
            using (Database Db = GetDatabase())
            {
                Db.ExecuteProcNonQuery(StoredProcedures.EventVendorSave, new SqlParameter[]
                {
                    new SqlParameter("@EventId", EventVendorEntity.EventId),
                    new SqlParameter("@VendorId", EventVendorEntity.VendorId),
                    new SqlParameter("@UserCreated", (object)EventVendorEntity.UserCreated ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)EventVendorEntity.UserModified ?? DBNull.Value)
                });
            }
        }

        #endregion
    }
}