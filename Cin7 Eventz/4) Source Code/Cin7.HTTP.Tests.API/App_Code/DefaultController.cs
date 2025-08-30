using System.Web.Http;

namespace Cin7.HTTP.Tests.API
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date Created : 2024:11:06
    /// Date Modified : 2024:11:08
    /// Description : Default Controller for test methods
    /// </summary>
    public class DefaultController : ApiController
    {
        public IHttpActionResult Get()
        {
            return Ok("Cin7.HTTP Test API");
        }

        public IHttpActionResult Get(int Id)
        {
            return Ok($"Id : {Id}");
        }

        public IHttpActionResult Post([FromBody] object Payload)
        {
            return Ok(new { Payload });
        }

        public IHttpActionResult Put(int Id, [FromBody] object Payload)
        {
            return Ok(new { Id, Payload });
        }

        public IHttpActionResult Delete(int Id)
        {
            return Ok($"Deleted Id: {Id}");
        }
    }
}