using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Cin7.Tests.API
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 10/30/2024
    /// Description:
    /// </summary>
    [TestClass]
    public class EventTest : BaseTestController<Event>
    {
        #region " Constants "

        private string ConnectionString = Config.GetConnectionString("EventManagementSystem");


        const string BaseURL = "http://localhost:88/Cin7.Eventz.API";
        public EventTest() : base(new RequestHandler(BaseURL)) { }

        #endregion



        #region " Test Methods "

        [TestMethod]
        public void TestGetAllEvents()
        {
            TestGetAll("/event");
        }

        [TestMethod]
        public void TestGetEventById()
        {
            TestGetSingle("/event/5");
        }

        /*[TestMethod]
        public void TestSearchEvent()
        {
            string Name = "Net";

            foreach (Event ExpectedEvent in EventExpectedResult.Events
                .Where(ExpectedEvent => ExpectedEvent.Name.IndexOf(Name, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList())
                TestSearch("/event");
        }

        [TestMethod]
        public void TestSaveEvent()
        {
            int InitialCount = 5;
            int FinalCount;

            Event NewEvent = new Event
            {
                Id = 0,
                TypeId = 5,
                Venue = "Hilton",
                Name = "Annual Gettogether",
                Agenda = null,
                Description = null,
                StartDateTime = Convert.ToDateTime("2024-12-05 18:00:00.000"),
                EndDateTime = DateTime.Now.AddHours(2),
                IsPublic = true,
                Status = "Scheduled",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            };

            TestSave("/event");
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Event count did not increase.");
        }*/

        [TestMethod]
        public void TestDeleteEvent()
        {
            TestDelete("/event/1");
        }

        #endregion
    }
}