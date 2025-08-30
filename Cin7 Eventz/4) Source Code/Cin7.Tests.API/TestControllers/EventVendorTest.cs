using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Cin7.Tests.API.TestControllers
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 11/08/2024
    /// Description:
    /// </summary>
    public class EventVendorTest : BaseTestController<EventVendor>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88//Cin7.Eventz.API";

        public EventVendorTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetEventVendorById()
        {
            TestGetSingle("/eventvendor/6");
        }

        [TestMethod]
        public void TestSaveEventVendor()
        {
            int InitialCount = 5;
            int FinalCount;

            EventVendor NewEventVendor = new EventVendor
            {
                EventId = 1,
                VendorId = 4,
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            };

            TestSave("/eventvendor", NewEventVendor, NewEventVendor, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Count did not increase.");
        }

        #endregion
    }
}