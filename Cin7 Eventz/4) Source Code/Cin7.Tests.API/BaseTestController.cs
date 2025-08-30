// Author: Samyuktha Vimalanathan
// Developed Date: 27th October 2024
// Refactored Date: 30th October 2024
// Description: A BaseTestController class to handle HTTP requests for testing API endpoints, providing synchronous and asynchronous methods

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cin7.HTTP;
using Cin7.API;

namespace Cin7.Tests.API
{
    public abstract class BaseTestController<T> where T : class
    {
        #region " Variables "

        readonly RequestHandler HttpRequestInstance;

        #endregion

        #region " Helper Methods "

        void AssertResponse<TResponse>(Response<TResponse> Response, TResponse ExpectedResult)
        {
            Assert.IsTrue(Response.Success, $"Request failed : {Response.Message}");
            Assert.AreEqual(ExpectedResult, Response.Data);
        }

        void AssertSuccess(Response<bool> Response)
        {
            Assert.IsTrue(Response.Success, $"Operation failed : {Response.Message}");
        }

        #endregion

        #region " Test Methods "

        public void TestGetAll(string RequestPath)
        {
            Response<T[]> Response = HttpRequestInstance.Get<T[]>(RequestPath);
            Assert.IsTrue(Response.Success, $"Request failed : {Response.Message}");
            Assert.IsNotNull(Response.Data);
        }

        public void TestGetSingle(string RequestPath, T ExpectedResult= null)
        {
            Response<T> Response = HttpRequestInstance.Get<T>(RequestPath);
            AssertResponse(Response, ExpectedResult);
        }

        public void TestSearch(string RequestPath, string SearchTerm, T ExpectedResult)
        {
            string SearchPath = "{RequestPath}";
            Response<T> Response = HttpRequestInstance.Get<T>(SearchPath);
            AssertResponse(Response, ExpectedResult);
        }

        public void TestSave(string RequestPath, T PayloadObject, T ExpectedResult, bool IsUpdate = false)
        {
            Response<T> Response = IsUpdate ? HttpRequestInstance.Put<T, T>(RequestPath, PayloadObject, ContentType.JSON) : HttpRequestInstance.Post<T, T>(RequestPath, PayloadObject, ContentType.JSON);
            AssertResponse(Response, ExpectedResult);
        }
        
        public void TestDelete(string RequestPath)
        {
            Response<bool> Response = HttpRequestInstance.Delete<bool>(RequestPath);
            AssertSuccess(Response);
        }

        #endregion

        #region " Constructor "

        protected BaseTestController(RequestHandler HttpRequestInstance)
        {
            this.HttpRequestInstance = HttpRequestInstance;
        }

        #endregion
    }
}