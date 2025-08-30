using Cin7.API;
using Cin7.Eventz.Business;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 14/10/2024
    /// Description : Handles API requests for managing resources, including getting, creating, updating, and deleting resource data
    /// </summary>
    public class ResourceController : BaseController
    {
        public Response<Resource> Get(int Id)
        {
            return GetResponse(() => Resource.Get(Id));
        }

        public Response<Resource> Put(int Id, [FromBody]Resource ResourceEntity)
        {
            return GetResponse(() =>
            {
                Resource.Save(Id, ResourceEntity);
                return ResourceEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => Resource.Delete(Id));
        }
    }
}