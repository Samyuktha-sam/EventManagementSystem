using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class UserGroupModuleExpectedResult
    {
        #region " Feilds "

        public static List<UserGroupModule> UserGroupModules = new List<UserGroupModule>()
        {
            new UserGroupModule()
            {
                UserGroupId = 1,
                ModuleId = 1,
                DateCreated = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserModified = 1,
                IsDelete = false
            },

            new UserGroupModule()
            {
                UserGroupId = 1,
                ModuleId = 2,
                DateCreated = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserModified = 1,
                IsDelete = false
            },

            new UserGroupModule()
            {
                UserGroupId = 1,
                ModuleId = 3,
                DateCreated = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserModified = 1,
                IsDelete = false
            }
        };

        #endregion
    }
}