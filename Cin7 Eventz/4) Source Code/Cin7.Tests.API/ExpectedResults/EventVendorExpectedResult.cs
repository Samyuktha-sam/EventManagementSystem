using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class EventVendorExpectedResult
    {
        #region " Feilds "

        public static List<EventVendor> EventVendors = new List<EventVendor>()
        {
            new EventVendor()
            {
                EventId = 6,
                VendorId = 3,
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:08.103"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new EventVendor()
            {
                EventId = 9,
                VendorId = 1,
                DateCreated = Convert.ToDateTime("2024-10-22 09:44:08.103"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new EventVendor()
            {
                EventId = 11,
                VendorId = 2,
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