using Cin7.API;
using Cin7.Eventz.Business;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 14/10/2024
    /// Description : Handles API requests for managing modules, including getting, creating, updating, and deleting module data
    /// </summary>
    public class ModuleController : BaseController
    {
        public Response<Module> Get(int Id)
        {
            return GetResponse(() => Module.Get(Id));
        }

        public Response<Module> Put(int Id, [FromBody] Module ModuleEntity)
        {
            return GetResponse(() =>
            {
                Module.Save(Id, ModuleEntity);
                return ModuleEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => Module.Delete(Id));
        }
    }
}