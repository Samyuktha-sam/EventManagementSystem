//Author : Tharinda kaushalya
//Date : 14/10/2024
//Description : Handles API requests for managing EventVendors, including getting, creating, updating, and deleting EventVendor data

using Cin7.API;
using Cin7.Eventz.Business;
using System.Collections.Generic;

namespace Cin7.Eventz.API.Controllers
{
    public class EventVendorController : BaseController
    {
        public Response<List<EventVendor>> Get(int Id)
        {
            return GetResponse(() => EventVendor.Get(Id));
        }

        public Response<EventVendor> Put(EventVendor EventVendorEntity)
        {
            return GetResponse(() =>
            {
                EventVendor.Save(EventVendorEntity);
                return EventVendorEntity;
            });
        }
    }
}