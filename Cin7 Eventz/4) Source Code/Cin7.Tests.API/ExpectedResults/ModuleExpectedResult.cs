using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class ModuleExpectedResult
    {
        #region " Feilds "

        public static List<Module> Modules = new List<Module>()
        {
            new Module()
            {
                Id = 1,
                Name = "User Management",
                DateCreated = Convert.ToDateTime("2024-10-21 16:51:54.960"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Module()
            {
                Id = 2,
                Name = "Event Management",
                DateCreated = Convert.ToDateTime("2024-10-21 16:51:54.960"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new Module()
            {
                Id = 3,
                Name = "Vendor Management",
                DateCreated = Convert.ToDateTime("2024-10-21 16:51:54.960"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            }
        };

        #endregion
    }
}