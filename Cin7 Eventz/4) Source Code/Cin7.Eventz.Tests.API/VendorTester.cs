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
    public class VendorTester
    {
        [TestMethod]
        public async Task TestGetAll()
        {
            Response<List<Vendor>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<List<Vendor>>>("vendor");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Count > 0);
        }

        [TestMethod]
        public async Task TestGet()
        {
            Response<Vendor> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).GetAsync<Response<Vendor>>("vendor/2");
            Assert.IsTrue(Response.Success);
            Assert.IsTrue(Response.Data.Id == 2);
        }

        [TestMethod]
        public async Task TestPost()
        {
            Response<List<Vendor>> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PostAsync<object, Response<List<Vendor>>>("vendor",
                new
                {
                    Name = "XYZ"
                }, ContentType.JSON);

            Assert.IsTrue(Response.Success);
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Data.Count > 0);
            Assert.IsTrue(Response.Data.Any(Vendor => Vendor.Name == "XYZ"));
        }

        [TestMethod]
        public async Task TestInsert()
        {
            Response<Vendor> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<Vendor>>("vendor/0",
            new
            {
                TypeId = 1,
                Name = "Perera & Sons",
                Email = "pereraandsonssrilanka@123.com",
                ContactNumber = "555-331-6543",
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
            Response<Vendor> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).PutAsync<object, Response<Vendor>>("vendor/1",
            new
            {
                Id = 1,
                TypeId = 1,
                Name = "Caravan Fresh",
                Email = "caravanfreshsrilanka@123.com",
                ContactNumber = "555-321-6543",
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
            Response<string> Response = await new RequestHandler("http://localhost:88/Cin7.Eventz.API/", ContentType.JSON).DeleteAsync<Response<string>>("vendor/4");
            Assert.IsNotNull(Response.Data);
            Assert.IsTrue(Response.Success);
        }
    }
}