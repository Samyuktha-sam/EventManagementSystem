using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class ResourceExpectedResult
    {
        #region " Feilds "

        public static List<Resource> Resources = new List<Resource>()
        {
            new Resource()
            {
                Id = 1,
                ModuleId = 1,
                Name = "Add user",
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:20.057"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Resource()
            {
                Id = 2,
                ModuleId = 2,
                Name = "Add event",
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:20.057"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Resource()
            {
                Id = 3,
                ModuleId = 2,
                Name = "Delete event",
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:20.057"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Resource()
            {
                Id = 4,
                ModuleId = 1,
                Name = "View Events",
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:20.057"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Resource()
            {
                Id = 5,
                ModuleId = 1,
                Name = "Get users",
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:20.057"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            }
        };

        #endregion
    }
}