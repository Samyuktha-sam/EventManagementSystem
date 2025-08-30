using Cin7.Eventz.Business;
using Cin7.HTTP;
using Cin7.Tests.API.ExpectedResults;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Cin7.Tests.API.TestControllers
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 11/08/2024
    /// Description:
    /// </summary>
    public class UserEventTest : BaseTestController<UserEvent>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.Eventz.API";
        public UserEventTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetUserEventById()
        {
            TestGetSingle("/userevent/1");
        }

        [TestMethod]
        public void TestSaveUserEvent()
        {
            int InitialCount = 5;
            int FinalCount;

            UserEvent NewUserEvent = new UserEvent()
            {
                UserId = 1,
                EventId = 9,
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            };

            TestSave("/userevent", NewUserEvent, NewUserEvent, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "count did not increase as expected");
        }

        #endregion
    }
}