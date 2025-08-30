using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;

namespace Cin7.Eventz.Tests.API
{
    [TestClass]
    public class UserGroupTester
    {
        [TestMethod]
        public async Task TestGet()
        {
            Response<UserGroup> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<UserGroup>>("usergroup/2");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Id == 2);
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<UserGroup> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<UserGroup>>("usergroup/0",
            new
            {
                Name = "Technical",
                TypeId = 1,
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
            Response<UserGroup> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<UserGroup>>("UserGroup/6",
            new
            {
                Id = 6,
                Name = "Customer Support",
                TypeId = 1,
                DateCreated = DateTime.Now,
                UserCreated = 4,
                DateModified = DateTime.Now,
                UserModified = 4,
                IsDelete = false
            }, ContentType.JSON);
            Assert.IsTrue(Response.Success);
        }

        [TestMethod]
        public async Task TestDelete()
        {
            Response<string> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).DeleteAsync<Response<string>>("usergroup/4");
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Success);
        }
    }
}