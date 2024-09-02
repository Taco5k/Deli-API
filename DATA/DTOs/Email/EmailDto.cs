using Deli.DATA.DTOs.User;

namespace Deli.DATA.DTOs
{

    public class EmailDto
    {
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public Guid? SenderId { get; set; }
        public UserDto? Sender { get; set; }
    }
}
