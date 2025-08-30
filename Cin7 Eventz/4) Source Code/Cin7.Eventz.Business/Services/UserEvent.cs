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
    /// Description : This class manages association between a User and an Event, providing methods to get, save, and delete entries. It works with a database to handle UserEvent details.
    /// </summary>
    public partial class UserEvent : AbstractService<UserEvent>
    {
        #region " Supportive "

        static List<UserEvent> Fill(IDataReader Reader)
        {
            List<UserEvent> UserEvents = new List<UserEvent>();

            using (Reader)
                while (Reader.Read())
                    UserEvents.Add(new UserEvent
                    {
                        UserId = Convert.ToInt32(Reader["UserId"]),
                        EventId = Convert.ToInt32(Reader["EventId"]),
                        DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                        UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                        DateModified = Reader["DateModified"] == DBNull.Value
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(Reader["DateModified"]),
                        UserModified = Reader["UserModified"] == DBNull.Value
                                       ? (int?)null
                                       : Convert.ToInt32(Reader["UserModified"])
                    });

            return UserEvents;
        }

        #endregion

        #region " CRUDs "

        public static List<UserEvent> Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.UserEventGetByEventId, Fill, new SqlParameter("@EventId", Id));
        }

        public static void Save(UserEvent UserEventEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.UserEventSave, new SqlParameter[]
                {
                    new SqlParameter("@UserId", UserEventEntity.UserId),
                    new SqlParameter("@EventId", UserEventEntity.EventId),
                    new SqlParameter("@DateCreated", UserEventEntity.DateCreated),
                    new SqlParameter("@DateModified", UserEventEntity.DateModified),
                    new SqlParameter("@UserCreated", (object)UserEventEntity.UserCreated ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)UserEventEntity.UserModified ?? DBNull.Value)
                });
        }

        #endregion
    }
}