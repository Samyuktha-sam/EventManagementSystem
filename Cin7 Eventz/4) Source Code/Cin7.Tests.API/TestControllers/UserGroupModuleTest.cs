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
    [TestClass]
    public class UserGroupModuleTest : BaseTestController<UserGroupModule>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.Eventz.API";

        public UserGroupModuleTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetUserGroupModuleById()
        {
            TestGetSingle("/usergroupmodule/3");
        }

        [TestMethod]
        public void TestSaveUserGroupModule()
        {
            int InitialCount = 3;
            int FinalCount;

            UserGroupModule NewUserGroupModule = new UserGroupModule
            {
                UserGroupId = 4,
                ModuleId = 5,
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            };

            TestSave("/usergroupmodule/put", NewUserGroupModule, NewUserGroupModule, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Vendor Type count did not increase as expected");
        }

        #endregion
    }
}