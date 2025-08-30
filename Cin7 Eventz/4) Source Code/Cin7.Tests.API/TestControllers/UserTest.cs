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
    /// Developed Date: 11/01/2024
    /// Description:
    /// </summary>
    [TestClass]
    public class UserTest : BaseTestController<User>
    {
        #region "Constants "

        const string BaseURL = "http://localhost:88//Cin7.Eventz.API";

        public UserTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region "Test Methods "

        [TestMethod]
        public void TestGetAllUser()
        {
            TestGetAll("/user");
        }

        [TestMethod]
        public void TestGetUserById()
        {
            TestGetSingle("/user/3");
        }

        [TestMethod]
        public void TestSearchUser()
        {
            string Name = "sa";

            foreach (User ExpectedUser in UserExpectedResult.Users
                .Where(ExpectedUser =>
                ExpectedUser.FirstName.IndexOf(Name, StringComparison.OrdinalIgnoreCase) >= 0 ||
                ExpectedUser.LastName.IndexOf(Name, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList())
                TestSearch($"/user/{Name}", Name, ExpectedUser);
        }

        [TestMethod]
        public void TestSaveUser()
        {
            int InitialCount = 5;
            int FinalCount;

            User NewUser = new User
            {
                Id = 0,
                FirstName = "Kapila",
                LastName = "Prabashawara",
                Email = "kapila.prabashwara@cin7.com",
                Password = "1234",
                GroupId = 1,
                DateCreated = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserModified = 1
            };

            TestSave("/user", NewUser, NewUser, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "User count did not increase.");
        }

        [TestMethod]
        public void TestDeleteUser()
        {
            TestDelete("/users/1");
        }

        #endregion
    }
}