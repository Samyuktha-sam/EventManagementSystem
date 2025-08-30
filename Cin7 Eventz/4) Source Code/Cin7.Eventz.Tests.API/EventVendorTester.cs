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
    public class EventVendorTester
    {
        [TestMethod]
        public async Task TestGetByEventId()
        {
            Response<List<EventVendor>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<List<EventVendor>>>("eventvendor/6");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Count > 0);
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<EventVendor> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<EventVendor>>("eventvendor/0",
            new
            {
                EventId = 2,
                VendorId = 3,
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = DateTime.Now,
                UserModified = 1,
                IsDelete = false
            }, ContentType.JSON);
            Assert.IsTrue(Response.Success);
        }

        [TestMethod]
        public async Task TestUpdateByEventId()
        {
            Response<EventVendor> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<EventVendor>>("eventvendor/3",
            new
            {
                EventId = 2,
                VendorId = 3,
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