using Cin7.Eventz.Carriers;
using System;
using System.Web.Mvc;

namespace Cin7.Eventz.BaseApi
{

    public abstract class BaseController : Controller
    {
        protected Response<TResponse> Execute<TRequest, TResponse>(Request<TRequest> Request, Func<TRequest,TResponse> Function)
        {
            try
            {
                var Result = Function(Request.Payload);
                return new Response<TResponse>(Result, "Request Success", true);  
            }
            catch (Exception Ex) 
            {
                return new Response<TResponse>( Ex.Message, false);
            }
        }
    }
}
