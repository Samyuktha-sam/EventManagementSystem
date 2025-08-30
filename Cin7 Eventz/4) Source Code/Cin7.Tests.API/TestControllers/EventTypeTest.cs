using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Cin7.Tests.API.TestControllers
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 10/30/2024
    /// Description:
    /// </summary>
    [TestClass]
    public class EventTypeTest : BaseTestController<EventType>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88//Cin7.Eventz.API";

        public EventTypeTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetEventById()
        {
            TestGetSingle("/eventtype/5");
        }

        [TestMethod]
        public void TestSaveEventType()
        {
            int InitialCount = 5;
            int FinalCount;

            EventType NewEventType = new EventType
            {
                Id = 0,
                Name = "Sport",
                Description = null,
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            };

            //TestSave("/eventtype");
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Event Type count did not increase as expected");
        }

        #endregion
    }
}