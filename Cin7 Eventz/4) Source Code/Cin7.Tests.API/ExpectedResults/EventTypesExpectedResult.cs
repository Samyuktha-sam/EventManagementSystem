using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class EventTypesExpectedResult
    {
        #region " Feilds "

        public static List<EventType> EventTypes = new List<EventType>()
        {
            new EventType()
            {
                Id = 3,
                Name = "Conference",
                Description = "Annual tech conference",
                DateCreated = Convert.ToDateTime("2024-10-15 16:09:52.150"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new EventType()
            {
                Id = 4,
                Name = "Workshop",
                Description = "Hands-on software development workshop",
                DateCreated = Convert.ToDateTime("2024-10-15 16:09:52.150"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new EventType()
            {
                Id = 5,
                Name = "Seminar",
                Description = "Business and leadership seminar",
                DateCreated = Convert.ToDateTime(""),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new EventType()
            {
                Id = 6,
                Name = "Webinar",
                Description = "Online session on cloud technologies",
                DateCreated = Convert.ToDateTime("2024-10-15 16:09:52.150"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            }
        };

        #endregion
    }
}