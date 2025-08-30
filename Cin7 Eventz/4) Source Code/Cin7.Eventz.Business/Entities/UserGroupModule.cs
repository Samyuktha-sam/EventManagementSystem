using System;

namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 01/10/2024
    /// Description : Represents the association between a UserGroup and a Module with details
    /// </summary>
    public partial class UserGroupModule
    {
        #region " Properties "

        public int UserGroupId { get; set; }
        public int ModuleId { get; set; }
        public DateTime DateCreated { get; set; }
        public int UserCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int? UserModified { get; set; }
        public bool IsDelete { get; set; } = false;

        #endregion
    }
}