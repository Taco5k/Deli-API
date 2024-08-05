using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.DTOs
{

    public class DeliveryGuyForm 
    {
        [Required]
        public string? FullName { get; set; }
        [Required]
        public string? PhoneNumber { get; set; }
        public string? Image { get; set; }
    }
}
