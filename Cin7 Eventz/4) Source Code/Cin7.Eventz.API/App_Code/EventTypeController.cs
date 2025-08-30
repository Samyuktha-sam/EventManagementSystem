using Cin7.API;
using Cin7.Eventz.Business;
using System.Collections.Generic;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 13/10/2024
    /// Description : Handles API requests for managing event types, including getting, creating, updating, and deleting event type data
    /// </summary>
    public class EventTypeController : BaseController
    {
        public Response<EventType> Get(int Id)
        {
            return GetResponse(() => EventType.Get(Id));
        }

        [Route("eventtype/name")]
        [HttpGet]
        public Response<List<EventType>> GetAllName()
        {
            return GetResponse(() => EventType.GetAllName());
        }

        public Response<EventType> Put(int Id, [FromBody] EventType EventTypeEntity)
        {
            return GetResponse(() =>
            {
                EventType.Save(Id, EventTypeEntity);
                return EventTypeEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => EventType.Delete(Id));
        }
    }
}