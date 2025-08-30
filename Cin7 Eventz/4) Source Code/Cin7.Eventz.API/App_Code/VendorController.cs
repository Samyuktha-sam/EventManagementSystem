// Author : Samyuktha.V
// Developed Date : 13th October 2024
// Refactored Date : 15th October 2024
// Description : This API manages CRUD operations for Vendor, including search functionality

using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.Eventz.Services;
using System.Collections.Generic;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    public class VendorController : BaseController
    {
        public Response<List<Vendor>> GetAll()
        {
            return GetResponse(() => Vendor.Get());
        }

        [Route("vendor/name")]
        [HttpGet]
        public Response<List<Vendor>> GetVendorName()
        {
            return GetResponse(() => Vendor.GetVendorName());
        }

        public Response<Vendor> Get(int Id)
        {
            return GetResponse(() => Vendor.Get(Id));
        }

        public Response<List<Vendor>> Post([FromBody] Vendor VendorSearch)
        {
            return GetResponse(() =>
            {
                Search SearchService = new Search();
                List<Vendor> Vendors = SearchService.VendorSearch(VendorSearch);
                return Vendors;
            });
        }

        public Response<Vendor> Put([FromBody] Vendor VendorEntity)
        {
            return GetResponse(() =>
            {
                Vendor.Save(VendorEntity);
                return VendorEntity;
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => Vendor.Delete(Id));
        }
    }
}