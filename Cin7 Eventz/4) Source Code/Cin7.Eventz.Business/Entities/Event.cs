using System;
using System.Collections.Generic;

namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 01/10/2024
    /// Description : Represents Event with details
    /// </summary>
    public partial class Event
    {
        #region " Properties "

        public int Id { get; set; }
        public int TypeId { get; set; }
        public string EventTypeName { get; set; }
        public List<string> VendorName { get; set; } = new List<string>();
        public List<int> VendorId { get; set; } = new List<int>();
        public string Venue { get; set; }
        public string Name { get; set; }
        public string Agenda { get; set; } = null;
        public string Description { get; set; } = null;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public bool IsPublic { get; set; }
        public string Status { get; set; }
        public DateTime DateCreated { get; set; }
        public int UserCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int? UserModified { get; set; }
        public bool IsDelete { get; set; } = false;

        #endregion
    }
} 