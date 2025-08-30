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
    public class UserGroupTest :BaseTestController<UserGroup>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.Eventz.API";
        public UserGroupTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetUserGroupById()
        {
            TestGetSingle("/usergroup/1");
        }

        [TestMethod]
        public void TestSaveUserGroup()
        {
            int InitialCount = 3;
            int FinalCount;

            UserGroup NewUserGroup = new UserGroup()
            {
                Id = 0,
                TypeId = 9,
                Name = "On Boading",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            };

            TestSave("/usergroup", NewUserGroup, NewUserGroup, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Count did not increase as expected");
        }

        #endregion
    }
}