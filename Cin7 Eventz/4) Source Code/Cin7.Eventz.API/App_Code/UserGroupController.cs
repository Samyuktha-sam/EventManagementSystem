// Author : Samyuktha.V
// Developed Date : 13th October 2024
// Refactored Date : 17th October 2024
// Description : This API manages CRUD operations for UserGroup, including search functionality

using Cin7.API;
using Cin7.Eventz.Business;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    public class UserGroupController : BaseController
    {
        public Response<UserGroup> Get(int Id)
        {
            return GetResponse(() => UserGroup.Get(Id));
        }

        public Response<UserGroup> Put(int Id, [FromBody] UserGroup UserGroupEntity)
        {
            return GetResponse(() =>
            {
                UserGroup.Save(Id, UserGroupEntity);
                return UserGroupEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => UserGroup.Delete(Id));
        }
    }
}