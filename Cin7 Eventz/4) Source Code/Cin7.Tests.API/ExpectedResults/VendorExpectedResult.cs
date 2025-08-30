using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 11/01/2024
    /// Description:
    /// </summary>
    public class VendorExpectedResult
    {
        #region " Feilds "

        public static List<Vendor> Vendors = new List<Vendor>()
        {
            new Vendor()
            {
                Id = 1,
                TypeId = 3,
                Name = "ABC Supply Co.",
                Email = "contact@abc.com",
                ContactNumber = "555-123-4567",
                DateCreated = Convert.ToDateTime(""),
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            },

            new Vendor()
            {
                Id = 2,
                TypeId = 1,
                Name = "XYZ",
                Email = "info@xyz.com",
                ContactNumber = "555-987-6543",
                DateCreated = Convert.ToDateTime(""),
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            },

            new Vendor()
            {
                Id = 3,
                TypeId = 4,
                Name = "Best Electronics Inc.",
                Email = "sales@bestelectronics.com",
                ContactNumber = "555-321-6543",
                DateCreated = Convert.ToDateTime(""),
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            },

            new Vendor()
            {
                Id = 4,
                TypeId = 2,
                Name = "refresh",
                Email = "help@refresh.com",
                ContactNumber = "555-456-9876",
                DateCreated = Convert.ToDateTime(""),
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            }
        };

        #endregion
    }
}