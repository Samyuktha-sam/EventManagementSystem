using Cin7.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Tharinda Kaushalya
    /// Date : 25/12/2024
    /// Description : This class handles event images by providing methods to get, save, delete event images. It works with a database to manage event images.
    /// </summary>
    public partial class EventImage : AbstractService<EventImage>
    {
        #region " Supportive "

        static List<EventImage> Fill(IDataReader Reader)
        {
            List<EventImage> EventImages = new List<EventImage>();

            using (Reader)
                while (Reader.Read())
                {
                    EventImages.Add(new EventImage
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        EventId = Convert.ToInt32(Reader["EventId"]),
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
                }
            return EventImages;
        }

        #endregion

        #region " CRUDs "
        public static List<EventImage> Get()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventImagesGetAll, Fill);
        }

        public static List<EventImage> Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventImagesGetByEventId, Fill, new SqlParameter("@Id", Id));
        }

        public static void Save(int Id, EventImage EventImageEntity)
        {
            using (Database Db = GetDatabase())
                Db.ExecuteProcNonQuery(StoredProcedures.EventImageSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", EventImageEntity.Id),
                    new SqlParameter("@EventId", EventImageEntity.EventId),
                    new SqlParameter("@Name", EventImageEntity.Name),
                    new SqlParameter("@DateCreated", EventImageEntity.DateCreated),
                    new SqlParameter("@DateModified", EventImageEntity.DateModified),
                    new SqlParameter("@UserCreated", (object)EventImageEntity.UserCreated ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)EventImageEntity.UserModified ?? DBNull.Value)
                });
        }

        #endregion
    }
}