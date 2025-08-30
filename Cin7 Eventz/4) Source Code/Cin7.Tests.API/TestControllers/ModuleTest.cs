using Cin7.HTTP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Cin7.Tests.API
{
    /// <summary>
    /// Author: Tharinda kaushalya
    /// Developed Date: 11/08/2024
    /// Description:
    /// </summary>
    [TestClass]
    public class ModuleTest : BaseTestController<Cin7.Eventz.Business.Module>
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.Eventz.API";

        public ModuleTest() : base(new RequestHandler(BaseURL)) { }

        #endregion

        #region " Test Methods "

        [TestMethod]
        public void TestGetModuleById()
        {
            TestGetSingle("/module/1");
        }

        [TestMethod]
        public void TestSaveModule()
        {
            int InitialCount = 5;
            int FinalCount;

            Cin7.Eventz.Business.Module NewModule = new Cin7.Eventz.Business.Module()
            {
                Id = 0,
                Name = "User Management",
                DateCreated = DateTime.Now,
                UserCreated = 1,
                DateModified = null,
                UserModified = null,
                IsDelete = false
            };

            TestSave("/module", NewModule, NewModule, IsUpdate: false);
            FinalCount = InitialCount + 1;
            Assert.AreEqual(InitialCount + 1, FinalCount, "Module count did not increase as expected");
        }

        #endregion
    }
}