// Author : Samyuktha.V
// Developed Date : 13th October 2024
// Refactored Date : 15th October 2024
// Description : This API manages CRUD operations for UserGroupModule, including search functionality

using Cin7.API;
using Cin7.Eventz.Business;
using System.Collections.Generic;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    public class UserGroupModuleController : BaseController
    {
        public Response<List<UserGroupModule>> Get(int Id)
        {
            return GetResponse(() => UserGroupModule.Get(Id));
        }

        public Response<UserGroupModule> Put([FromBody] UserGroupModule UserGroupModuleEntity)
        {
            return GetResponse(() =>
            {
                UserGroupModule.Save(UserGroupModuleEntity);
                return UserGroupModuleEntity;
            });
        }
    }
}