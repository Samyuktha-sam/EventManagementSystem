using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class VendorTypeExpectedResult
    {
        #region " Fields "

        public static List<VendorType> VendorTypes = new List<VendorType>() 
        {
            new VendorType
            {
                Id = 1,
                Name = "Food",
                DateCreated = Convert.ToDateTime("2024-10-15 10:00:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new VendorType
            {
                Id = 2,
                Name = "Sounds",
                DateCreated = Convert.ToDateTime("2024-10-15 10:00:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new VendorType
            {
                Id = 4,
                Name = "Refreshments",
                DateCreated = Convert.ToDateTime("2024-10-16 09:00:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            },

            new VendorType
            {
                Id = 5,
                Name = "Lights",
                DateCreated = Convert.ToDateTime("2024-10-22 09:39:36.860"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-22 09:39:36.860"),
                UserModified = 1,
                IsDelete = false
            }
        };

        #endregion
    }
}