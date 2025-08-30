using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cin7.Eventz.Tests.API
{
    [TestClass]
    public class UserTester
    {
        [TestMethod]
        public async Task TestGetAll()
        {
            Response<List<User>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<List<User>>>("user");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Count > 0);
        }

        [TestMethod]
        public async Task TestGet()
        {
            Response<User> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<User>>("user/3");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Id == 3);
        }

        [TestMethod]
        public async Task TestPost()
        {
            Response<List<User>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PostAsync<object, Response<List<User>>>("user",
                new
                {
                    FirstName = "Tharinda"
                }, ContentType.JSON);

            Assert.IsTrue(Response.Success);
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Data.Count > 0);
            Assert.IsTrue(Response.Data.Any(User => User.FirstName == "Tharinda"));
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<User> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<User>>("user/0",
            new
            {
                FirstName = "Tharushi",
                LastName = "Silva",
                Email = "tharushi.silva@cin7.com",
                Password = "123445654",
                GroupId = 1,
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = DateTime.Now,
                UserModified = 1,
                IsDelete = false
            }, ContentType.JSON);
            Assert.IsTrue(Response.Success);
            Assert.IsNotNull(Response.Data);
        }

        [TestMethod]
        public async Task TestUpdate()
        {
            Response<User> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<User>>("user/5",
            new
            {
                Id = 5,
                FirstName = "Amanda",
                LastName = "Silva",
                Email = "amanda.silva@cin7.com",
                Password = "",
                GroupId= 1,
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = DateTime.Now,
                UserModified = 1,
                IsDelete = false
            }, ContentType.JSON);
            Assert.IsTrue(Response.Success);
        }

        [TestMethod]
        public async Task TestDelete()
        {
            Response<string> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).DeleteAsync<Response<string>>("user/4");
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Success);
        }
    }
}