using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 10/30/2024
    /// Description:
    /// </summary>
    public class EventExpectedResult
    {
        #region " Feilds "

        public static List<Event> Events = new List<Event>()
        {
            new Event()
            {
                Id = 6,
                TypeId = 7,
                Venue = "Conference Room B",
                Name = "IT Professionals Networking",
                Agenda = "Opening speech, Networking session, Closing",
                Description = "Networking event for IT professionals",
                StartDateTime = Convert.ToDateTime("2024-12-05 18:00:00.000"),
                EndDateTime = Convert.ToDateTime("2024-12-05 21:00:00.000"),
                IsPublic = true,
                Status = "Active",
                DateCreated = Convert.ToDateTime("2024-10-15 16:18:10.360"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Event()
            {
                Id = 9,
                TypeId = 3,
                Venue = "Tech Conference Center",
                Name = "Tech Innovations Conference",
                Agenda = "Introduction, Keynotes, Networking",
                Description = "A conference on latest tech innovations",
                StartDateTime = Convert.ToDateTime("2024-12-01 09:00:00.000"),
                EndDateTime = Convert.ToDateTime("2024-12-01 17:00:00.000"),
                IsPublic = true,
                Status = "Active",
                DateCreated = Convert.ToDateTime("2024-10-22 09:36:20.953"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Event()
            {
                Id = 11,
                TypeId = 5,
                Venue = "Leadership Auditorium",
                Name = "Business Leadership Seminar",
                Agenda = "Opening remarks, Keynote presentations, Q&A Seminar on business leadership strategies",
                Description = "A conference on latest tech innovations",
                StartDateTime = Convert.ToDateTime("2024-12-10 09:30:00.000"),
                EndDateTime = Convert.ToDateTime("2024-12-10 15:30:00.000"),
                IsPublic = true,
                Status = "Active",
                DateCreated = Convert.ToDateTime("2024-10-22 09:36:20.953"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Event()
            {
                Id = 12,
                TypeId = 6,
                Venue = "Virtual",
                Name = "Cloud Computing Webinar",
                Agenda = "Introduction, Demo, Q&A",
                Description = "A webinar about cloud technologies",
                StartDateTime = Convert.ToDateTime("2024-11-20 11:00:00.000"),
                EndDateTime = Convert.ToDateTime("2024-11-20 12:30:00.000"),
                IsPublic = true,
                Status = "Active",
                DateCreated = Convert.ToDateTime("2024-10-22 09:36:20.953"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Event()
            {
                Id = 13,
                TypeId = 7,
                Venue = "Conference Room B",
                Name = "IT Professionals Networking",
                Agenda = "Opening speech, Networking session, Closing",
                Description = "Networking event for IT professionals",
                StartDateTime = Convert.ToDateTime("2024-12-05 18:00:00.000"),
                EndDateTime = Convert.ToDateTime("2024-12-05 21:00:00.000"),
                IsPublic = true,
                Status = "Active",
                DateCreated = Convert.ToDateTime("2024-10-22 09:36:20.953"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            }
        };

        #endregion
    }
}