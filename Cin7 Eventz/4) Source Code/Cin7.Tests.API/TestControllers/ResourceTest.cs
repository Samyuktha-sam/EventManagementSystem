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
    public class ResourceTest : BaseTestController<Resource>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.Eventz.API";
        public ResourceTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetResourceById()
        {
            TestGetSingle("/resource/1");
        }

        [TestMethod]
        public void TestSaveResource()
        {
            int InitialCount = 5;
            int FinalCount;

            Resource NewResource = new Resource()
            {
                Id = 0,
                ModuleId = 1,
                Name = "Get Events",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            };

            TestSave("/resource", NewResource, NewResource, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Module count did not increase as expected");
        }

        #endregion
    }
}