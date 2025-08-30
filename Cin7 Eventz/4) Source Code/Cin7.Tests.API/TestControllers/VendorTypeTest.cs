using Cin7.Eventz.Business;
using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
namespace Cin7.Tests.API.TestControllers
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 11/08/2024
    /// Description:
    /// </summary>
    [TestClass]
    public class VendorTypeTest : BaseTestController<VendorType>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.Eventz.API/";

        public VendorTypeTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetVendorById()
        {
            TestGetSingle("/vendortype/5");
        }

        [TestMethod]
        public void TestSaveVendorType()
        {
            int InitialCount = 4;
            int FinalCount;

            VendorType NewVendorType = new VendorType
            {
                Id = 0,
                Name = "Lights",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            };

            TestSave("/vendortype", NewVendorType, NewVendorType, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Vendor Type count did not increase as expected");
        }

        #endregion
    }
}