using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class NotificationFilter : BaseFilter 
    {
        public Guid? UserId { get; set; }
        public UserType? UserType { get; set; }
        

    }
}
