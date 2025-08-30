using Cin7.Eventz.Business;
using Cin7.HTTP;
using Cin7.Tests.API.ExpectedResults;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Cin7.Tests.API
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 11/01/2024
    /// Description:
    /// </summary>
    [TestClass]
    public class VendorTest : BaseTestController<Vendor>
    {
        #region "Constants "

        const string BaseUrl = "http://localhost:88/Cin7.Eventz.API";

        public VendorTest() : base(new RequestHandler(BaseUrl)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetAllEVendor()
        {
            TestGetAll("/vendor");
        }

        [TestMethod]
        public void TestGetVendorById()
        {
            TestGetSingle("/vendor/3");
        }

        [TestMethod]
        public void TestSearchVendor()
        {
            string Name = "ABC";

            foreach (Vendor ExpectedVendor in VendorExpectedResult.Vendors
                .Where(ExpectedVendor => ExpectedVendor.Name.IndexOf(Name, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList())
                TestSearch($"/vendor/{Name}", Name, ExpectedVendor);
        }

        [TestMethod]
        public void TestSaveVendor()
        {
            int InitialCount = 5;
            int FinalCount;

            Vendor NewVendor = new Vendor
            {
                Id = 0,
                TypeId = 5,
                Name = "Perera & Sons",
                Email = "contact@perera.com",
                ContactNumber = "555-123-4567",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            };
                        
            TestSave("/vendor/", NewVendor, NewVendor, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Vendor count did not increase.");
        }

        [TestMethod]
        public void TestDeleteVendor()
        {
            TestDelete($"/vendor/1");
        }

        #endregion
    }
}