using System;

namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 01/10/2024
    /// Description : Represents Vendor with details
    /// </summary>
    public partial class Vendor
    {
        #region " Properties "

        public int Id { get; set; }
        public int TypeId { get; set; }
        public string VendorTypeName { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string Details { get; set; }
        public DateTime? DateCreated { get; set; }
        public int UserCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int? UserModified { get; set; }
        public bool IsDelete { get; set; } = false;

        #endregion
    }
}