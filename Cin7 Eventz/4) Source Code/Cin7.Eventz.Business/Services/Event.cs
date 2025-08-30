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
    /// Description : This class handles events by providing methods to get, save, search and delete events. It works with a database to manage event details.
    /// </summary>
    public partial class Event : AbstractService<Event>
    {
        #region " Supportive "

        static List<Event> Fill(IDataReader Reader)
        {
            List<Event> Events = new List<Event>();

            using (Reader)
            {
                var eventDictionary = new Dictionary<int, Event>();

                while (Reader.Read())
                {
                    int eventId = Convert.ToInt32(Reader["Id"]);

                    if (!eventDictionary.ContainsKey(eventId))
                    {
                        var newEvent = new Event
                        {
                            Id = eventId,
                            Name = Reader["Name"].ToString(),
                            TypeId = Convert.ToInt32(Reader["TypeId"]),
                            EventTypeName = Reader["EventTypeName"].ToString(),
                            Venue = Reader["Venue"].ToString(),
                            Agenda = Reader["Agenda"]?.ToString(),
                            Description = Reader["Description"]?.ToString(),
                            StartDateTime = Convert.ToDateTime(Reader["StartDateTime"]),
                            EndDateTime = Convert.ToDateTime(Reader["EndDateTime"]),
                            IsPublic = Convert.ToBoolean(Reader["IsPublic"]),
                            Status = Reader["Status"].ToString(),
                            DateCreated = Convert.ToDateTime(Reader["DateCreated"]),
                            UserCreated = Convert.ToInt32(Reader["UserCreated"]),
                            DateModified = Reader["DateModified"] == DBNull.Value
                                           ? (DateTime?)null
                                           : Convert.ToDateTime(Reader["DateModified"]),
                            UserModified = Reader["UserModified"] == DBNull.Value
                                           ? (int?)null
                                           : Convert.ToInt32(Reader["UserModified"]),
                            VendorName = new List<string>(),
                            VendorId = new List<int>()

                        };
                        eventDictionary.Add(eventId, newEvent);
                    }

                    if (Reader["VendorId"] != DBNull.Value && Reader["VendorName"] != DBNull.Value)
                    {
                        int vendorId = Convert.ToInt32(Reader["VendorId"]);
                        string vendorName = Reader["VendorName"].ToString();

                        if (!eventDictionary[eventId].VendorId.Contains(vendorId))
                        {
                            eventDictionary[eventId].VendorId.Add(vendorId);
                            eventDictionary[eventId].VendorName.Add(vendorName);
                        }
                    }
                }

                Events = eventDictionary.Values.ToList();
            }

            return Events;
        }

            static List<VenueSelect> FillVenue(IDataReader Reader)
        {

            List<VenueSelect> EventVenues = new List<VenueSelect>();

            using (Reader)
                while (Reader.Read())
                {
                    EventVenues.Add(new VenueSelect
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Venue = Reader["Venue"].ToString(),
                    });
                }
            return EventVenues;
        }

        static List<Event> FillOrderByDate(IDataReader Reader)
        {
            List<Event> Events = new List<Event>();

            using (Reader)
                while (Reader.Read())
                {
                    Events.Add(new Event
                    {
                        Name = Reader["Name"].ToString(),
                        StartDateTime = Convert.ToDateTime(Reader["StartDateTime"])
                    });
                }
            return Events;
        }

        static List<Event> FillName(IDataReader Reader)
        {
            List<Event> EventNames = new List<Event>();

            using (Reader)
                while (Reader.Read())
                    EventNames.Add(new Event
                    {
                        Id = Convert.ToInt32(Reader["Id"]),
                        Name = Reader["Name"]?.ToString()
                    });

            return EventNames;
        }

        #endregion

        #region " CRUDs "

        public static List<Event> Get()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventGetAll, Fill);
        }

        public static List<VenueSelect> GetVenue()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventVenueGetAll, FillVenue);
        }

        public static List<Event> GetOrderByDate()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventsOrderByDate, FillOrderByDate);
        }

        public static List<Event> GetAllName()
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventNamesGetAll, FillName);
        }


        public static Event Get(int Id)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventGetById, Fill, new SqlParameter("@Id", Id)).FirstOrDefault();
            
        }

        public static List<Event> Get(Event EventSearch)
        {
            using (Database Db = GetDatabase())
                return Db.ExecuteProcReader(StoredProcedures.EventSearch, Fill, new SqlParameter[]
                {
                    new SqlParameter("@Name", EventSearch.Name)
                });
        }

        public static void Save(Event EventEntity)
        {
            using (Database Db = GetDatabase())
            {
                object NewId = Db.ExecuteProcScalar(StoredProcedures.EventSave, new SqlParameter[]
                {
                    new SqlParameter("@Id", EventEntity.Id),
                    new SqlParameter("@Name", EventEntity.Name),
                    new SqlParameter("@TypeId", EventEntity.TypeId),
                    new SqlParameter("@Venue", EventEntity.Venue),
                    new SqlParameter("@Agenda", (object)EventEntity.Agenda ?? DBNull.Value),
                    new SqlParameter("@Description", (object)EventEntity.Description ?? DBNull.Value),
                    new SqlParameter("@StartDateTime", EventEntity.StartDateTime),
                    new SqlParameter("@EndDateTime", EventEntity.EndDateTime),
                    new SqlParameter("@IsPublic", EventEntity.IsPublic),
                    new SqlParameter("@Status", EventEntity.Status),                    
                    new SqlParameter("@UserCreated", (object)EventEntity.UserCreated ?? DBNull.Value),
                    new SqlParameter("@UserModified", (object)EventEntity.UserModified ?? DBNull.Value)
                });

                if (EventEntity.VendorId.Count > 0)
                {
                    EventEntity.VendorId.ForEach(Vendor =>
                    {
                        EventVendor NewEventVendor = new EventVendor();
                        NewEventVendor.VendorId = Vendor;
                        NewEventVendor.EventId = Convert.ToInt32(NewId) > 0 ? Convert.ToInt32(NewId) : EventEntity.Id;
                        NewEventVendor.UserCreated = EventEntity.UserCreated;

                        EventVendor.Save(NewEventVendor);
                    });
                }
            }
        }

        #endregion
    }
}