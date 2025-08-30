using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class UserGroupExpectedResult
    {
        #region " Feilds "

        public static List<UserGroup> UserGroups = new List<UserGroup>()
        {
            new UserGroup()
            {
                Id = 1,
                TypeId = 1,
                Name = "",
                DateCreated = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserModified = 1,
                IsDelete = false
            },

            new UserGroup()
            {
                Id = 3,
                TypeId = 1,
                Name = "",
                DateCreated = Convert.ToDateTime("2024-10-10 14:13:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new UserGroup()
            {
                Id = 4,
                TypeId = 1,
                Name = "",
                DateCreated = Convert.ToDateTime("2024-10-14 13:05:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            }
        };

        #endregion
    }
}