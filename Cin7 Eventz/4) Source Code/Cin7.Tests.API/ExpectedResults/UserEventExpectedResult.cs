using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class UserEventExpectedResult
    {
        #region " Feilds "

        public static List<UserEvent> UserEvents = new List<UserEvent>()
        {
            new UserEvent()
            {
                UserId = 1,
                EventId = 6,
                DateCreated = Convert.ToDateTime("2024-10-22 09:39:03.820"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new UserEvent()
            {
                UserId = 4,
                EventId = 6,
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:08.103"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            }
        };

        #endregion
    }
}