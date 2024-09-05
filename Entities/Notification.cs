using Deli.Entities;

namespace Deli.Entities
{
    public class Notification : BaseEntity<Guid>
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? NotifyFor { get; set; }
        public Guid? UserId { get; set; }
        public string[]? UserIds { get; set; }

    }
}
