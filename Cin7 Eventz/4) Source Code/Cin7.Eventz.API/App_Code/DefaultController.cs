using System.Web.Http;

namespace Cin7.Eventz.API
{
    public class DefaultController : ApiController
    {
        public string Get()
        {
            return "Cin7 Eventz API";
        }
    }
}