using System;

namespace Cin7.Eventz.Business.Entities
{
    public partial class EventImage
    {
        public int Id { get; set; }
        public int EventId {  get; set; }
        public string Name { get; set; }
        public DateTime DateCreated { get; set; }
        public int UserCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int? UserModified { get; set; }
        public bool IsDelete { get; set; } = false;
    }
}