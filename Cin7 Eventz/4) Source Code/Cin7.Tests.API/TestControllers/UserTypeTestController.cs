using Cin7.Eventz.Business;
using Cin7.HTTP;
using Cin7.Tests.API.ExpectedResults;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cin7.Tests.API
{
    [TestClass]
    public class UserControllerTest : BaseTestController<Event>
    {
        private const string BaseUrl = "https://Cin7.Eventz.API";

        public UserControllerTest() : base(new HttpRequest(BaseUrl)) { }

        [TestMethod]
        public async Task TestGetAllUsersAsync()
        {
            string RequestPath = "/api/users";
            await TestGetAllAsync(RequestPath);
        }

        [TestMethod]
        public void TestGetAllUsers()
        {
            string RequestPath = "/api/users";
            TestGetAll(RequestPath);
        }

        [TestMethod]
        public async Task TestGetUserByIdAsync()
        {
            int Id = 3;
            string RequestPath = $"/api/users/{Id}";

            User ExpectedUser = UserExpectedResult.ExpectedGetSingleAsync(Id);
            await TestGetSingleAsync(RequestPath, ExpectedUser);
        }

        [TestMethod]
        public void TestGetUserById()
        {
            int Id = 5;
            string RequestPath = $"api/users/{Id}";

            User ExpectedUser = UserExpectedResult.ExpectedGetSingle(Id);
            TestGetSingle(RequestPath, ExpectedUser);
        }

        [TestMethod]
        public async Task TestSearchUserAsync()
        {
            string Name = "s";
            string RequestPath = $"/api/users/search?name={Name}";

            List<User> ExpectedUsers = UserExpectedResult.ExpectedSearchAsync(Name);
            foreach (User ExpectedUser in ExpectedUsers)
            {
                await TestSearchAsync(RequestPath, Name, ExpectedUser);
            }
        }

        [TestMethod]
        public void TestSearchUser()
        {
            string Name = "s";
            string RequestPath = $"/api/users/search?name={Name}";

            List<User> ExpectedUsers = EventExpectedResult.ExpectedSearch(Name);
            foreach (User ExpectedUser in ExpectedUsers)
            {
                TestSearch(RequestPath, Name, ExpectedUser);
            }
        }

        [TestMethod]
        public async Task TestSaveUserAsync()
        {
            string RequestPath = "/api/users/save";
            User NewUser = new User
            {
                Id = 0,
                FirstName = "Kapila",
                LastName = "Prabashawara"
            };

            Event ExpectedEvent = EventExpectedResult.ExpectedSaveAsync(NewEvent);
            await TestSaveAsync(RequestPath, NewEvent, ExpectedEvent, IsUpdate: false);
        }

        [TestMethod]
        public void TestSaveEvent()
        {
            string RequestPath = "/api/users/Save";
            User NewUser = new User
            {
                Id = 0,
                FirstName = "Kapila",
                LastName = "Prabashawara"
            };

            User ExpectedEvent = UserExpectedResult.ExpectedSave(NewUser);
            TestSave(RequestPath, NewUser, ExpectedUser, IsUpdate: false);

            User ExpectedUser = UserExpectedResult.ExpectedSave(NewUser);
        }

        [TestMethod]
        public async Task TestDeleteEventAsync()
        {
            int Id = 1;
            string RequestPath = $"/api/users/delete/{Id}";

            await TestDeleteAsync(RequestPath);
        }

        [TestMethod]
        public void TestDeleteUser()
        {
            int Id = 1;
            string RequestPath = $"/api/users/delete/{Id}";

            TestDelete(RequestPath);
        }
    }
}