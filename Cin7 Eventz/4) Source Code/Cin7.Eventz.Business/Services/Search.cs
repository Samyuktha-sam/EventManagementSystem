using Cin7.Eventz.Business;
using System.Collections.Generic;

namespace Cin7.Eventz.Services
{
    public class Search
    {
        public List<Event> EventSearch(Event EventSearch)
        {
            return Event.Get(EventSearch);
        }

        public List<User> UserSearch(User UserSearch)
        {
            return User.Get(UserSearch);
        }

        public List<Vendor> VendorSearch(Vendor VendorSearch)
        {
            return Vendor.Get(VendorSearch);
        }
    }
}