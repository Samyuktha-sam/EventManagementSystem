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
    public class EventTester
    {
        [TestMethod]
        public async Task TestGetAll()
        {
            Response<List<Event>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<List<Event>>>("event");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Count>0);
        }

        [TestMethod]
        public async Task TestGet()
        {
            Response<Event> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<Event>>("event/11");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Id == 11);
        }

        [TestMethod]
        public async Task TestPost()
        {
            Response<List<Event>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PostAsync<object, Response<List<Event>>>("event", 
                new
                {
                    Name = "Business Leadership Seminar"
                }, ContentType.JSON);

            Assert.IsTrue(Response.Success);
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Data.Count > 0);
            Assert.IsTrue(Response.Data.Any(Event => Event.Name == "Business Leadership Seminar"));
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<Event> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<Event>>("event/0",
            new
            {
                TypeId = 5,
                Venue = "Hilton",
                Name = "Annual Conference",
                Agenda = "Discussion on company growth",
                Description = "Yearly meeting to discuss plans",
                StartDateTime = Convert.ToDateTime("2024-12-15 10:00:00.000"),
                EndDateTime = Convert.ToDateTime("2024-12-15 12:00:00.000"),
                IsPublic = true,
                Status = "Scheduled",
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
            Response<Event> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<Event>>("event/9",
            new
            {
                Id = 9,
                TypeId = 5,
                Venue = "Galadari",
                Name = "Year End Party",
                Agenda = "Gathering",
                Description = "",
                StartDateTime = Convert.ToDateTime("2024-12-14 10:00:00.000"),
                EndDateTime = Convert.ToDateTime("2024-12-14 12:00:00.000"),
                IsPublic = true,
                Status = "Scheduled",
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
            Response<string> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).DeleteAsync<Response<string>>("event/9");
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Success);
        }
    }
}