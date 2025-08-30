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
    public class EventImageTester
    {
        [TestMethod]
        public async Task TestGetAll()
        {
            Response<List<EventImage>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<List<EventImage>>>("eventimage");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Count > 0);
        }

        [TestMethod]
        public async Task TestGetByEventId()
        {
            Response<List<EventImage>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<List<EventImage>>>("eventimage/9");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Count > 0);
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<EventImage> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<EventImage>>("eventimage/0",
            new
            {
                EventId = 12,
                Name = "event_image_6.jpg",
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
            Response<EventImage> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<EventImage>>("eventimage/9",
            new
            {
                Id = 5,
                EventId = 13,
                Name = "event_image_6.jpg",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = DateTime.Now,
                UserModified = 1,
                IsDelete = false
            }, ContentType.JSON);
            Assert.IsTrue(Response.Success);
        }
    }
}