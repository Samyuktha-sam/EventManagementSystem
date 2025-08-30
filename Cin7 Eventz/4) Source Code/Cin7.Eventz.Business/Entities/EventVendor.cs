using System;

namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 01/10/2024
    /// Description : Represents the association between an event and a vendor with details.
    /// </summary>
    public partial class EventVendor
    {
        #region " Properties "

        public int EventId { get; set; }
        public int VendorId { get; set; }
        public DateTime DateCreated { get; set; }
        public int UserCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int? UserModified { get; set; }
        public bool IsDelete { get; set; } = false;

        #endregion
    }
}