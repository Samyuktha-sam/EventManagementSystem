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
    [TestClass]
    public class UserTypeTest : BaseTestController<UserType>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.Eventz.API";

        public UserTypeTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetUserTypeById()
        {
            TestGetSingle("/usertype/1");
        }

        [TestMethod]
        public void TestSaveUserType()
        {
            int InitialCount = 4;
            int FinalCount;

            UserType NewUserType = new UserType
            {
                Id = 0,
                Name = "User",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            };

            TestSave("/usertype", NewUserType, NewUserType, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "User Type count did not increase as expected");
        }

        #endregion
    }
}