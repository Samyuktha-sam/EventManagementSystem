using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;

namespace Cin7.Eventz.Tests.API
{
    [TestClass]
    public class UserTypeTester
    {
        [TestMethod]
        public async Task TestGet()
        {
            Response<UserType> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<UserType>>("usertype/3");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Id == 3);
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<UserType> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<UserType>>("usertype/0",
            new
            {
                Name = "Editor",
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
            Response<UserType> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<UserType>>("Usertype/3",
            new
            {
                Id = 3,
                Name = "Co-ordinator",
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
            Response<string> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).DeleteAsync<Response<string>>("usertype/6");
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Success);
        }
    }
}