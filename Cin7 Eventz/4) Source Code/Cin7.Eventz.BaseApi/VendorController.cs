using Cin7.Eventz.Carriers;
using Cin7.Eventz.Business;
using System.Collections.Generic;
using Cin7.Eventz.Data;

namespace Cin7.Eventz.BaseApi
{
    public class VendorController : BaseController
    {
        private readonly IDatabase _Database;
        public VendorController(IDatabase Database)
        {
            _Database= Database;
        }

        public Response<List<Vendor>> GetVendorById(Request<int> id)
        {
            return Execute<int, List<Vendor>>(id, Vendor.GetById);
        }

        public Response<List<Vendor>> GetAllVendors()
        {
            return Execute<object, List<Vendor>>(new Request<object>(null), Vendor.GetAllVendors);
        }


        public Response<List<Vendor>> SearchVendor(Request<VendorSearch> searchRequest)
        {
            return Execute<VendorSearch, List<Vendor>>(searchRequest, Vendor.SearchVendor);
        }

        public Response<string> SaveVendor(Request<Vendor> vendorRequest)
        {
            return Execute<Vendor, string>(vendorRequest, (vendor) =>
            {
                Vendor.Save(_Database, vendor);
                return "Vendor saved";
            });
        }

        public Response<string> DeleteVendor(Request<int> idRequest)
        {
            return Execute<int, string>(idRequest, (id) =>
            {
                Vendor.Delete(_Database, id);
                return "Vendor deleted";
            });
        }
    }
}