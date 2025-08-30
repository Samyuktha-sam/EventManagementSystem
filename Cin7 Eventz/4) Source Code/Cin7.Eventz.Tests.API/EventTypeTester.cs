using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;

namespace Cin7.Eventz.Tests.API
{
    [TestClass]
    public class EventTypeTester
    {
        [TestMethod]
        public async Task TestGet()
        {
            Response<EventType> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<EventType>>("eventtype/3");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Id == 3);
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<EventType> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<EventType>>("eventtype/0",
            new
            {
                Name = "Annual Conference",
                Description = "Yearly meeting to discuss plans",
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
            Response<EventType> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<EventType>>("eventtype/7",
            new
            {
                Id = 7,
                Name = "Meetup",
                Description = "Technical meetup",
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
            Response<string> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).DeleteAsync<Response<string>>("eventtype/4");
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Success);
        }
    }
}