using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.DTOs
{

    public class FeedBackForm 
    {
        public string? Fullname { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Message { get; set; }
        
       // public FeddBackType? Type { get; set; }

    }
}
