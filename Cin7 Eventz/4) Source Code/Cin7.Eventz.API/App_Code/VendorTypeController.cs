//Author : Tharinda Kaushalya
//Date : 14/10/2024
//Description : Handles API requests for managing VendorTypes, including getting, creating, and deleting VendorType data

using System.Web.Http;
using Cin7.Eventz.Business;
using Cin7.API;
using System.Collections.Generic;

namespace Cin7.Eventz.API.Controllers
{
    public class VendorTypeController : BaseController
    {
        [Route("vendortype/name")]
        [HttpGet]
        public Response<List<VendorType>> GetAllName()
        {
            return GetResponse(() => VendorType.GetAllName());
        }

        public Response<VendorType> Get(int Id)
        {
            return GetResponse(() => VendorType.Get(Id));
        }

        public Response<VendorType> Put(int Id, [FromBody]VendorType VendorTypeEntity)
        {
            return GetResponse(() =>
            {
                VendorType.Save(Id, VendorTypeEntity);
                return VendorTypeEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => VendorType.Delete(Id));
        }
    }
}