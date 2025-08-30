using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Cin7.HTTP.Tests.Unit
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date Created : 2024-11-04
    /// Date Modified : 2024-11-08
    /// Description : Tests the functionality of the RequestHandler for HTTP operations like GET, POST, PUT, and DELETE using unit tests.
    /// </summary>
    [TestClass]
    public class RequestHandlerTester
    {
        #region " Constants "

        const string BaseURL = "http://localhost:88/Cin7.HTTP.Tests.API/";
        readonly KeyValuePair<string, string>[] Headers = { new KeyValuePair<string, string>("Authorization", "Token") };
        readonly ContentType ContentType = ContentType.JSON;

        RequestHandler _HttpRequest;

        #endregion

        #region " Methods : Test "

        [TestMethod]
        public void TestConstruction()
        {
            _HttpRequest = new RequestHandler(BaseURL, ContentType, Headers);
        }

        [TestMethod]
        public void TestGet()
        {
            Assert.IsTrue(new RequestHandler(BaseURL, ContentType, Headers).Get<string>("default").Contains("Cin7.HTTP Test API"));
        }

        [TestMethod]
        public void TestPost()
        {
            string ActualResponse = new RequestHandler(BaseURL, ContentType.JSON, Headers).Post<object, string>("default/1", new { Id = 1, Name = "New Year", Venue = "Main Building" }, ContentType.JSON);

            Assert.IsTrue(ActualResponse.Contains("\"Id\":1") &&
                          ActualResponse.Contains("\"Name\":\"New Year\"") &&
                          ActualResponse.Contains("\"Venue\":\"Main Building\""));
        }

        [TestMethod]
        public void TestPut()
        {
            string ActualResponse = new RequestHandler(BaseURL, ContentType.JSON, Headers).Put<object, string>("default/2", new { Id = 2, Name = "Diwali", Venue = "Orion City" }, ContentType.JSON);

            Assert.IsTrue(ActualResponse.Contains("\"Id\":2") &&
                          ActualResponse.Contains("\"Name\":\"Diwali\"") &&
                          ActualResponse.Contains("\"Venue\":\"Orion City\""));
        }

        [TestMethod]
        public void TestDelete()
        {
            Assert.IsTrue(new RequestHandler(BaseURL, ContentType, Headers).Delete<string>($"default/{1}").Contains($"Deleted Id: {1}"));
        }

        #endregion

        #region " Dispose : Test "

        [TestCleanup]
        public void Dispose()
        {
            _HttpRequest?.Dispose();
        }

        #endregion
    }
}