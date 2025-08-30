using System;

namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 01/10/2024
    /// Description : Represents EventType with details
    /// </summary>
    public partial class EventType
    {
        #region " Properties "

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DateCreated { get; set; }
        public int UserCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int? UserModified { get; set; }
        public bool IsDelete { get; set; } = false;

        #endregion
    }
}