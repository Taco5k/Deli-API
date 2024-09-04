using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class NotificationDto : BaseDto<Guid>
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? NotifyFor { get; set; }
        public Guid? UserId { get; set; }
        public string[]? UserIds { get; set; }

    }
}
