using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.Eventz.Services;
using System.Collections.Generic;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 13/10/2024
    /// Description : Handles API requests for managing events, including getting, creating, updating, and deleting event data.
    /// </summary>
    public class EventController : BaseController
    {
        public Response<List<Event>> Get()
        {
            return GetResponse(Event.Get);
        }

        [Route("event/venue")]
        [HttpGet]
        public Response<List<VenueSelect>> GetVenues()
        {
            var TestResponse = GetResponse(Event.GetVenue);
            return TestResponse;

        }

        [Route("event/date")]
        [HttpGet]
        public Response<List<Event>> GetDates()
        {
            return GetResponse(Event.GetOrderByDate);
        }

        [Route("event/name")]
        [HttpGet]
        public Response<List<Event>> GetAllName()
        {
            return GetResponse(() => Event.GetAllName());
        }

        public Response<Event> Get(int Id)
        {
            return GetResponse(() => Event.Get(Id));
        }

        public Response<List<Event>> Post([FromBody] Event EventSearch)
        {
            return GetResponse(() =>
            {
                Search SearchService = new Search();
                List<Event> Events = SearchService.EventSearch(EventSearch);
                return Events;
            });
        }

        public Response<Event> Put([FromBody] Event EventEntity)
        {
            return GetResponse(() =>
            {
                Event.Save(EventEntity);
                return EventEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => Event.Delete(Id));
        }
    }
}