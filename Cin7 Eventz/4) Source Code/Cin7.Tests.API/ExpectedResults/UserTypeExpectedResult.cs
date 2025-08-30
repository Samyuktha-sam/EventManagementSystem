using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class UserTypeExpectedResult
    {
        #region " Feilds "

        public static List<UserType> UserTypes = new List<UserType>()
        {
            new UserType()
            {
                Id = 1,
                Name = "SuperAdmin",
                DateCreated = Convert.ToDateTime("2024-10-02 13:00:00.000"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserModified = 1,
                IsDelete = false
            },

            new UserType()
            {
                Id = 3,
                Name = "Organizer",
                DateCreated = Convert.ToDateTime("2024-10-14 14:05:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new UserType()
            {
                Id = 4,
                Name = "Admin",
                DateCreated = Convert.ToDateTime("2024-10-22 09:41:04.657"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new UserType()
            {
                Id = 5,
                Name = "Moderator",
                DateCreated = Convert.ToDateTime("2024-10-22 09:41:04.657"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new UserType()
            {
                Id = 6,
                Name = "Guest",
                DateCreated = Convert.ToDateTime("2024-10-22 09:41:04.657"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            }
        };

        #endregion
    }
}