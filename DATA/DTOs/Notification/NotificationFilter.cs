namespace Deli.DATA.DTOs
{

    public class NotificationFilter : BaseFilter 
    {
        public Guid? UserId { get; set; }
        public Guid? NotificationId { get; set; }

    }
}
