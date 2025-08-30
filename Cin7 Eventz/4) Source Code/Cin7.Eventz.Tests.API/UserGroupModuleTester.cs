using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cin7.Eventz.Tests.API
{
    [TestClass]
    public class UserGroupModuleTester
    {
        [TestMethod]
        public async Task TestGet()
        {
            Response<List<UserGroupModule>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<List<UserGroupModule>>>("usergroupmodule/4");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Count > 0);
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<UserGroupModule> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<UserGroupModule>>("usergroupmodule/0",
            new
            {
                UserGroupId = 2,
                ModuleId = 2,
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
            Response<UserGroupModule> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<UserGroupModule>>("usergroupmodule/1",
            new
            {
                UserGroupId = 1,
                ModuleId = 1,
                DateCreated = DateTime.Now,
                UserCreated = 4,
                DateModified = DateTime.Now,
                UserModified = 4,
                IsDelete = false
            }, ContentType.JSON);
            Assert.IsTrue(Response.Success);
        }
    }
}