// Author : Samyuktha.V
// Developed Date : 13th October 2024
// Description : This API manages CRUD operations for UserEvent, including search functionality

using Cin7.API;
using Cin7.Eventz.Business;
using System.Collections.Generic;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    public class UserEventController : BaseController
    {
        public Response<List<UserEvent>> Get(int Id)
        {
            return GetResponse(() => UserEvent.Get(Id));
        }

        public Response<UserEvent> Put([FromBody] UserEvent UserEventEntity)
        {
            return GetResponse(() =>
            {
                UserEvent.Save(UserEventEntity);
                return UserEventEntity;
            });
        }
    }
}