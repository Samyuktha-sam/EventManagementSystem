//Author : Tharinda Kaushalya
//Date : 14/10/2024
//Description : Handles API requests for managing UserTypes, including getting, creating, and deleting UserType data

using System.Web.Http;
using Cin7.Eventz.Business;
using Cin7.API;

namespace Cin7.Eventz.API.Controllers
{
    public class UserTypeController : BaseController
    {
        public Response<UserType> Get(int Id)
        {
            return GetResponse(() => UserType.Get(Id));
        }

        public Response<UserType> Put(int Id, [FromBody]UserType UserTypeEntity)
        {
            return GetResponse(() =>
            {
                UserType.Save(Id, UserTypeEntity);
                return UserTypeEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => UserType.Delete(Id));
        }
    }
}