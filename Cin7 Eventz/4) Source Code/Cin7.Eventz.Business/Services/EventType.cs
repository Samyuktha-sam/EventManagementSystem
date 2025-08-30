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
    /// Description : This class handles event types by providing methods to get, save, and delete event types. It works with a database to manage event type details.
    /// </summary>
    public partial class EventType : AbstractService<EventType>
    {
        #region " Supportive "

        static List<EventType> Fill(IDataReader Reader)
        {
            List<EventType> EventTypes = new List<EventType>();

            using (Reader)
                while (Reader.Read())
                    EventTypes.Add(new EventType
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

            return EventTypes;
        }

        static List<EventType> FillName(IDataReader Reader)
        {
            List<EventType> EventTypes = new List<EventType>();

            using (Reader)
                while (Reader.Read())
                    EventTypes.Add(new EventType
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"].ToString(),
                    });

            return EventTypes;
        }
        #endregion

        #region " CRUDs "

        public static List<EventType> GetAllName()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventTypeNamesGetAll, FillName);
        }

        public static EventType Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventTypeGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
        }

        public static void Save(int Id,EventType EventTypeEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.EventTypeSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", EventTypeEntity.Id),
                    new SqlParameter("@Name", EventTypeEntity.Name),
                    new SqlParameter("@Description", EventTypeEntity.Description),
                    new SqlParameter("@DateCreated", EventTypeEntity.DateCreated),
                    new SqlParameter("@DateModified", EventTypeEntity.DateModified),
                    new SqlParameter("@UserCreated", (object)EventTypeEntity.UserCreated ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)EventTypeEntity.UserModified ?? DBNull.Value)
                });
        }

        #endregion
    }
}