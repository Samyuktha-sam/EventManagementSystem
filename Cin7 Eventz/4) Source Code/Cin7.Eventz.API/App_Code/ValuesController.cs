using Cin7.API;
using Cin7.Eventz.Business;
using System.Collections.Generic;
using System.Web.Http;

namespace Cin7.Eventz.API
{
    public class ValuesController : BaseController
    {
        // GET api/<controller>
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<controller>/5
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<controller>
        public Event Post([FromBody] Event value)
        {
            return Event.Get(9);
        }

        // PUT api/<controller>/5
        public Event Put(int Id, [FromBody] Event EventEntity)
        {
            return Event.Get(Id);
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
    }
}