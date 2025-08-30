using System;
using System.Web.Http;

namespace Cin7.API
{
    public class BaseController : ApiController
    {
        [HttpPatch]
        public Response<T> GetResponse<T>(Func<T> Method)
        {
            try
            {
                return new Response<T>(Method());
            }
            catch (Exception Ex)
            {
                return new Response<T>(Ex);
            }
        }
    }
}